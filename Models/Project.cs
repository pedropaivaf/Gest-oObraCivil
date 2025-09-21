using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoObraCivilBlazor.Models
{
    /// <summary>
    /// Represents a construction project/obra.
    /// </summary>
    public class Project
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Client { get; set; }

        [MaxLength(200)]
        public string? Location { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDatePlanned { get; set; }
        public DateTime? EndDateActual { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Planejada"; // Planejada, Em execução, Concluída

        // Id of the user who manages the project (IdentityUser.Id)
        public string? ManagerId { get; set; }

        public decimal BudgetPlanned { get; set; }

        // Computed field for progress percentage (calculated by tasks). Not mapped.
        [NotMapped]
        public double PercentComplete { get; set; }

        // Navigation properties
        public List<TaskItem> Tasks { get; set; } = new();
        public List<BudgetItem> BudgetItems { get; set; } = new();
        public List<Expense> Expenses { get; set; } = new();
        public List<DailyLog> DailyLogs { get; set; } = new();
        public List<Document> Documents { get; set; } = new();
    }
}