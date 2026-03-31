using System.ComponentModel.DataAnnotations;

namespace DashboardData.Models;

public class SensorData
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "The name must be between 3 and 50 characters.")]
    public string Name { get; set; }

    public string Type { get; set; } = "Temperature";

    [Range(-50.0, 150.0)]
    public double Value { get; set; }

    public DateTime LastUpdate { get; set; } = DateTime.Now;

    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid location.")]
    public int LocationId { get; set; }

    public Location Location { get; set; }

    public ICollection<Tag> Tags { get; set; } = new List<Tag>();

    public ICollection<SensorValueHistory> Values { get; set; } = new List<SensorValueHistory>();
}