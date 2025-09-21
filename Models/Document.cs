using System;
using System.ComponentModel.DataAnnotations;

namespace GestaoObraCivilBlazor.Models
{
    /// <summary>
    /// Represents a document or drawing stored for a project (planta, PDF, etc.).
    /// </summary>
    public class Document
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public Project? Project { get; set; }

        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Type { get; set; } = string.Empty; // PDF, DWG, Image

        public int Version { get; set; } = 1;

        [MaxLength(500)]
        public string BlobUrl { get; set; } = string.Empty;

        public string? UploadedById { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}