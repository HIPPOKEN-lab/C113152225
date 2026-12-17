using System.Net;
using System.Text.RegularExpressions;
using KaohsiungFireMvc.Data;
using KaohsiungFireMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace KaohsiungFireMvc.Services;

public class FireDispatchSyncService
{
    private const string SourceUrl = "https://119dts.fdkc.gov.tw/DTS/caselist/html";
    private readonly HttpClient _httpClient;
    private readonly AppDbContext _dbContext;

    public FireDispatchSyncService(HttpClient httpClient, AppDbContext dbContext)
    {
        _httpClient = httpClient;
        _dbContext = dbContext;
    }

    public async Task<(int Inserted, int Updated)> SyncAsync(CancellationToken cancellationToken = default)
    {
        var html = await _httpClient.GetStringAsync(SourceUrl, cancellationToken);
        var rows = ParseTableRows(html);

        var inserted = 0;
        var updated = 0;
        var now = DateTime.UtcNow;

        foreach (var cols in rows)
        {
            // 預期欄位順序：序號、受理時間、案類、案別、發生地點、派遣分隊、執行狀況
            if (cols.Count < 7)
            {
                continue;
            }

            var dispatchTime = cols[1].Trim();
            var categoryMain = cols[2].Trim();
            var categorySub = cols[3].Trim();
            var location = cols[4].Trim();
            var units = cols[5].Trim();
            var status = cols[6].Trim();

            var category = string.IsNullOrWhiteSpace(categorySub)
                ? categoryMain
                : $"{categoryMain}（{categorySub}）";

            var district = ExtractDistrict(location);
            var city = "高雄市";
            var caseId = $"{dispatchTime}|{categoryMain}|{location}";

            var existing = await _dbContext.DispatchCases
                .FirstOrDefaultAsync(x => x.City == city && x.CaseId == caseId, cancellationToken);

            if (existing is null)
            {
                _dbContext.DispatchCases.Add(new DispatchCase
                {
                    City = city,
                    CaseId = caseId,
                    DispatchTime = dispatchTime,
                    Category = category,
                    District = district,
                    Location = location,
                    Units = units,
                    Status = status,
                    LastUpdated = now
                });
                inserted++;
            }
            else
            {
                existing.DispatchTime = dispatchTime;
                existing.Category = category;
                existing.District = district;
                existing.Location = location;
                existing.Units = units;
                existing.Status = status;
                existing.LastUpdated = now;
                updated++;
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return (inserted, updated);
    }

    private static List<List<string>> ParseTableRows(string html)
    {
        var result = new List<List<string>>();

        var tableMatch = Regex.Match(
            html,
            @"<table[^>]*id=[""']dataTable[""'][^>]*>([\s\S]*?)</table>",
            RegexOptions.IgnoreCase);

        var tableHtml = tableMatch.Success ? tableMatch.Groups[1].Value : html;

        var trMatches = Regex.Matches(
            tableHtml,
            @"<tr[^>]*>([\s\S]*?)</tr>",
            RegexOptions.IgnoreCase);

        foreach (Match trMatch in trMatches)
        {
            var rowHtml = trMatch.Groups[1].Value;
            var tdMatches = Regex.Matches(
                rowHtml,
                @"<td[^>]*>([\s\S]*?)</td>",
                RegexOptions.IgnoreCase);

            if (tdMatches.Count == 0)
            {
                continue;
            }

            var cells = new List<string>();
            foreach (Match tdMatch in tdMatches)
            {
                var text = Regex.Replace(tdMatch.Groups[1].Value, @"<[^>]+>", " ");
                text = WebUtility.HtmlDecode(text);
                text = Regex.Replace(text, @"\s+", " ").Trim();
                cells.Add(text);
            }

            result.Add(cells);
        }

        return result;
    }

    private static string ExtractDistrict(string location)
    {
        var match = Regex.Match(location, @"([^\s,]+區)");
        return match.Success ? match.Groups[1].Value : string.Empty;
    }
}