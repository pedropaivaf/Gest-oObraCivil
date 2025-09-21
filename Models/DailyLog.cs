using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GestaoObraCivilBlazor.Models
{
    /// <summary>
    /// Represents a daily log entry for a project (diário de obra).
    /// </summary>
    public class DailyLog
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public Project? Project { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow.Date;
        public string? AuthorId { get; set; }

        [MaxLength(2000)]
        public string Text { get; set; } = string.Empty;

        public List<DailyPhoto> Photos { get; set; } = new();
    }
}