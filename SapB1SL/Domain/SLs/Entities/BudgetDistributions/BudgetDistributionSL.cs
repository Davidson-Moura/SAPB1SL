using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.BudgetDistributions
{
    /// <summary>
    /// SAP EntityType "BudgetDistribution" (recurso "BudgetDistributions" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class BudgetDistributionSL
    {
        public double? September { get; set; }
        public double? August { get; set; }
        public double? July { get; set; }
        public double? June { get; set; }
        public double? May { get; set; }
        public double? April { get; set; }
        public double? March { get; set; }
        public double? February { get; set; }
        public double? December { get; set; }
        public double? November { get; set; }
        public double? October { get; set; }
        public double? January { get; set; }
        public double? BudgetAmount { get; set; }
        public string? Description { get; set; }
        public int? DivisionCode { get; set; }
    }

    public class BudgetDistributionSLFilter : SAPB1SLFilterBase
    {

    }
}
