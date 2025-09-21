using System;
using System.ComponentModel.DataAnnotations;

namespace GestaoObraCivilBlazor.Models
{
    /// <summary>
    /// Represents a cost/expense recorded against a project (and optionally a task).
    /// </summary>
    public class Expense
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public Project? Project { get; set; }

        public int? TaskItemId { get; set; }
        public TaskItem? TaskItem { get; set; }

        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;

        [MaxLength(200)]
        public string? Notes { get; set; }

        // URL to the uploaded attachment (invoice, receipt). Stored in Blob.
        [MaxLength(500)]
        public string? AttachmentUrl { get; set; }
    }
}