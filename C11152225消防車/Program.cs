using HtmlAgilityPack;
using System.Text.Json;
using System.Xml;

// 1. 定義標準化的出勤案件模型
public record DispatchCase(
    string CaseId,        // 案號或唯一識別碼
    string DispatchTime,  // 受理/出勤時間
    string Category,      // 案件類型（如：火警、緊急救護、其他）
    string District,      // 行政區
    string Location,      // 去識別化地點
    string Units,         // 出勤分隊（如：鼎金分隊、十全分隊）
    string Status         // 目前狀態（如：已派遣、已到達、已返隊）
);

// 2. 擷取服務範例（以解析 HTML 表格為例）
public class FireDispatchScraper(HttpClient httpClient)
{
    public async Task<List<DispatchCase>> FetchLatestCasesAsync(string targetUrl)
    {
        // 模擬一般瀏覽器 Header，避免被基本 WAF 阻擋
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

        var html = await httpClient.GetStringAsync(targetUrl);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var cases = new List<DispatchCase>();
        // 假設網頁資料位於 id="dispatch-table" 的 tbody 中
        var rows = doc.DocumentNode.SelectNodes("//table[@id='dispatch-table']//tbody/tr");

        if (rows == null) return cases;

        foreach (var row in rows)
        {
            var cols = row.SelectNodes("td");
            if (cols?.Count >= 6)
            {
                cases.Add(new DispatchCase(
                    CaseId: cols[0].InnerText.Trim(),
                    DispatchTime: cols[1].InnerText.Trim(),
                    Category: cols[2].InnerText.Trim(),
                    District: cols[3].InnerText.Trim(),
                    Location: cols[4].InnerText.Trim(),
                    Units: cols[5].InnerText.Trim(),
                    Status: cols.Count > 6 ? cols[6].InnerText.Trim() : "執行中"
                ));
            }
        }
        return cases;
    }
}
