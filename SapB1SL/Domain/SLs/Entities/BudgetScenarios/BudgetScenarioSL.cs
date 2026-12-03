using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.BudgetScenarios
{
    /// <summary>
    /// SAP EntityType "BudgetScenario" (recurso "BudgetScenarios" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class BudgetScenarioSL
    {
        public string? Name { get; set; }
        public double? InitialRatioPercentage { get; set; }
        public DateTime? StartofFiscalYear { get; set; }
        public int? BasicBudget { get; set; }
        public int? Numerator { get; set; }

        /// <summary>SAP BoRoundingMethod.</summary>
        public string? RoundingMethod { get; set; }
        public string? Project { get; set; }
        public string? DistributionRule { get; set; }
        public string? DistributionRule2 { get; set; }
        public string? DistributionRule3 { get; set; }
        public string? DistributionRule4 { get; set; }
        public string? DistributionRule5 { get; set; }
    }
    public class BudgetScenarioSLFilter : SAPB1SLFilterBase
    {

    }
}
