using System.ComponentModel.DataAnnotations;

namespace GestaoObraCivilBlazor.Models
{
    /// <summary>
    /// Represents a photo associated with a daily log entry.
    /// </summary>
    public class DailyPhoto
    {
        public int Id { get; set; }
        public int DailyLogId { get; set; }
        public DailyLog? DailyLog { get; set; }

        [MaxLength(500)]
        public string BlobUrl { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Caption { get; set; }

        public double? GeoLat { get; set; }
        public double? GeoLng { get; set; }
    }
}