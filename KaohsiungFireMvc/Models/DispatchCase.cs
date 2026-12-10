using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace KaohsiungFireMvc.Models;

[Index(nameof(City), nameof(CaseId), IsUnique = true)]
public class DispatchCase
{
    public int Id { get; set; }

    [MaxLength(20)]
    public string City { get; set; } = string.Empty;

    [MaxLength(50)]
    public string CaseId { get; set; } = string.Empty;

    [MaxLength(50)]
    public string DispatchTime { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    [MaxLength(50)]
    public string District { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Location { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Units { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Status { get; set; } = string.Empty;

    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}