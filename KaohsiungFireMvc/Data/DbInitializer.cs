using KaohsiungFireMvc.Models;

namespace KaohsiungFireMvc.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.DispatchCases.Any())
        {
            return;
        }

        var now = DateTime.UtcNow;

        var cases = new List<DispatchCase>
        {
            new DispatchCase
            {
                City = "高雄市",
                CaseId = "KH-20261218-001",
                DispatchTime = "2026/12/18 01:15",
                Category = "火警",
                District = "左營區",
                Location = "左營區博愛二路 120 號",
                Units = "左營分隊、中華分隊、特搜大隊",
                Status = "已出動",
                LastUpdated = now
            },
            new DispatchCase
            {
                City = "高雄市",
                CaseId = "KH-20261218-002",
                DispatchTime = "2026/12/18 01:40",
                Category = "救護",
                District = "前鎮區",
                Location = "前鎮區中華五路 789 號",
                Units = "前鎮分隊救護車",
                Status = "處理中",
                LastUpdated = now
            },
            new DispatchCase
            {
                City = "高雄市",
                CaseId = "KH-20261218-003",
                DispatchTime = "2026/12/18 02:05",
                Category = "救助",
                District = "苓雅區",
                Location = "苓雅區三多四路 21 號",
                Units = "苓雅分隊、成功分隊",
                Status = "已出動",
                LastUpdated = now
            },
            new DispatchCase
            {
                City = "高雄市",
                CaseId = "KH-20261218-004",
                DispatchTime = "2026/12/18 02:18",
                Category = "火警",
                District = "左營區",
                Location = "左營區自由三路 88 號",
                Units = "新莊分隊、左營分隊",
                Status = "已結案",
                LastUpdated = now
            }
        };

        context.DispatchCases.AddRange(cases);
        context.SaveChanges();
    }
}