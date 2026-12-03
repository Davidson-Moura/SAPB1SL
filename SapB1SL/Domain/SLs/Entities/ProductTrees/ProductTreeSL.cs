using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.ProductTrees
{
    /// <summary>
    /// SAP EntityType "ProductTree" (recurso "ProductTrees" da Service Layer). Fidelidade total às
    /// propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas ainda: ProductTreeLines,
    /// ProductTreeStages.
    /// </summary>
    public class ProductTreeSL
    {
        public string? TreeCode { get; set; }

        /// <summary>SAP BoItemTreeTypes.</summary>
        public string? TreeType { get; set; }

        public double? Quantity { get; set; }
        public string? DistributionRule { get; set; }
        public string? Project { get; set; }
        public string? DistributionRule2 { get; set; }
        public string? DistributionRule3 { get; set; }
        public string? DistributionRule4 { get; set; }
        public string? DistributionRule5 { get; set; }
        public int? PriceList { get; set; }
        public string? Warehouse { get; set; }
        public double? PlanAvgProdSize { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? HideBOMComponentsInPrintout { get; set; }

        public string? ProductDescription { get; set; }
        public int? AttachmentEntry { get; set; }
    }

    public class ProductTreeSLFilter : SAPB1SLFilterBase
    {
    }
}
