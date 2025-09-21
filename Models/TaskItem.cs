using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoObraCivilBlazor.Models
{
    /// <summary>
    /// Represents a task within a construction project.
    /// </summary>
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public int ProjectId { get; set; }
        public Project? Project { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Backlog"; // Backlog, Em andamento, Concluída

        public int Priority { get; set; } = 0; // 0: baixa, 1: média, 2: alta

        public DateTime? StartPlanned { get; set; }
        public DateTime? EndPlanned { get; set; }
        public DateTime? StartActual { get; set; }
        public DateTime? EndActual { get; set; }

        // 0..100
        public double PercentComplete { get; set; } = 0.0;

        public string? AssigneeId { get; set; }

        public decimal? CostPlanned { get; set; }
        public decimal? CostActual { get; set; }

        // Optional: list of dependencies (phase 2). Not implemented.
    }
}