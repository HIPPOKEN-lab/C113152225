using KaohsiungFireMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace KaohsiungFireMvc.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<DispatchCase> DispatchCases => Set<DispatchCase>();
}
