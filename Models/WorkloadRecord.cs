using System.ComponentModel.DataAnnotations;

namespace AiDataInsights.API.Models
{
    public class WorkloadRecord
    {
        public int Id { get; set; }

        [Required]
        public DateTime RecordDate { get; set; }

        [Required]
        [MaxLength(100)]
        public string Department { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string JobType { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int Volume { get; set; }

        [Range(0, double.MaxValue)]
        public decimal ProcessingTimeMinutes { get; set; }

        [Range(0, int.MaxValue)]
        public int ErrorCount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
