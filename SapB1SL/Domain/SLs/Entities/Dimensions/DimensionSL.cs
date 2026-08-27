using SapB1SL.Domain.SLs.Models;

namespace Api.Domain.SLs.Entities.Dimensions
{
    public class DimensionSL
    {
        public int DimensionCode { get; set; }
        public string DimensionName { get; set; }
        public string IsActive { get; set; }
    }
    public class DimensionSLFilter : SAPB1SLFilterBase
    {

    }
}
