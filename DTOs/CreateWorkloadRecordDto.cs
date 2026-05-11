using System.ComponentModel.DataAnnotations;

namespace AiDataInsights.API.DTOs
{
    public class CreateWorkloadRecordDto
    {
        [Required]
        public DateTime RecordDate { get; set; }

        [Required]
        public string Department { get; set; } = string.Empty;

        [Required]
        public string JobType { get; set; } = string.Empty;

        public int Volume { get; set; }
        public decimal ProcessingTimeMinutes { get; set; }
        public int ErrorCount { get; set; }
    }
}
