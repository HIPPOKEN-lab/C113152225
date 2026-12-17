using KaohsiungFireMvc.Data;
using KaohsiungFireMvc.Models;
using KaohsiungFireMvc.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KaohsiungFireMvc.Controllers;

public class DispatchCasesController : Controller
{
    private readonly AppDbContext _context;
    private readonly FireDispatchSyncService _syncService;

    public DispatchCasesController(AppDbContext context, FireDispatchSyncService syncService)
    {
        _context = context;
        _syncService = syncService;
    }

    public async Task<IActionResult> Index(string? district, string? category, string? keyword)
    {
        var query = _context.DispatchCases.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(district))
        {
            var d = district.Trim();
            query = query.Where(x => x.District.Contains(d));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var c = category.Trim();
            query = query.Where(x => x.Category.Contains(c));
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var k = keyword.Trim();
            query = query.Where(x =>
                x.CaseId.Contains(k) ||
                x.Location.Contains(k) ||
                x.Units.Contains(k) ||
                x.Status.Contains(k));
        }

        var list = await query
            .OrderByDescending(x => x.DispatchTime)
            .ThenByDescending(x => x.Id)
            .ToListAsync();

        return View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SyncNow(string? district, string? category, string? keyword)
    {
        try
        {
            var (inserted, updated) = await _syncService.SyncAsync();
            TempData["SyncMessage"] = $"同步完成：新增 {inserted} 筆、更新 {updated} 筆。";
        }
        catch (Exception ex)
        {
            TempData["SyncMessage"] = $"同步失敗：{ex.Message}";
        }

        return RedirectToAction(nameof(Index), new { district, category, keyword });
    }
}