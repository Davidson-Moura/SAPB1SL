using SapB1SL.Domain.SLs.Models;

namespace Api.Domain.SLs.Entities.DistributionRules
{
    public class DistributionRuleSL
    {
        public string FactorCode { get; set; }
        public string FactorDescription { get; set; }
        public int InWhichDimension { get; set; }
    }
    public class DistributionRuleSLFilter : SAPB1SLFilterBase
    {
        public int? InWhichDimension { get; set; }
    }
}
