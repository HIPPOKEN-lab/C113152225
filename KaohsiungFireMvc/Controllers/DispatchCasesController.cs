using KaohsiungFireMvc.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KaohsiungFireMvc.Controllers
{
    public class DispatchCasesController : Controller
    {
        private readonly AppDbContext _context;

        public DispatchCasesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: DispatchCases
        public async Task<IActionResult> Index(string? district, string? category, string? keyword)
        {
            var query = _context.DispatchCases.AsQueryable();

            if (!string.IsNullOrWhiteSpace(district))
            {
                query = query.Where(x => x.District.Contains(district.Trim()));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(x => x.Category.Contains(category.Trim()));
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                query = query.Where(x =>
                    x.Location.Contains(kw) ||
                    x.CaseId.Contains(kw) ||
                    x.District.Contains(kw));
            }

            var results = await query
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            // 保留目前查詢條件方便在表單顯示
            ViewBag.District = district;
            ViewBag.Category = category;
            ViewBag.Keyword = keyword;

            return View(results);
        }
    }
}