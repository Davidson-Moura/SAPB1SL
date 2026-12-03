using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Dimensions
{
    public class DimensionSL
    {
        public int? DimensionCode { get; set; }
        public string? DimensionName { get; set; }
        public string? DimensionDescription { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IsActive { get; set; }
    }
    public class DimensionSLFilter : SAPB1SLFilterBase
    {

    }
}
