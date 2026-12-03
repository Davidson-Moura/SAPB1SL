using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.DistributionRules
{
    public class DistributionRuleSL
    {
        public string? FactorCode { get; set; }
        public string? FactorDescription { get; set; }
        public double? TotalFactor { get; set; }
        public string? Direct { get; set; }
        public int? InWhichDimension { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Active { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IsFixedAmount { get; set; }

        public List<DistributionRuleLineSL>? DistributionRuleLines { get; set; }
    }

    /// <summary>SAP ComplexType "DistributionRuleLine" — rateio por centro de custo (dimensão).</summary>
    public class DistributionRuleLineSL
    {
        public string? CenterCode { get; set; }
        public double? TotalInCenter { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
    }

    public class DistributionRuleSLFilter : SAPB1SLFilterBase
    {
        public int? InWhichDimension { get; set; }
    }
}
