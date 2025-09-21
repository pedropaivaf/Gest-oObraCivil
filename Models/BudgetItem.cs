using System.ComponentModel.DataAnnotations;

namespace GestaoObraCivilBlazor.Models
{
    /// <summary>
    /// Represents a planned budget line for a project.
    /// </summary>
    public class BudgetItem
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public Project? Project { get; set; }

        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Subcategory { get; set; }

        public decimal AmountPlanned { get; set; }

        [MaxLength(200)]
        public string? Notes { get; set; }
    }
}