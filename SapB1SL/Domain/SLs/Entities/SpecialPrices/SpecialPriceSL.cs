using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.SpecialPrices
{
    /// <summary>
    /// SAP EntityType "SpecialPrice" (recurso "SpecialPrices" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: SpecialPriceDataArea.
    /// </summary>
    public class SpecialPriceSL
    {
        public string? ItemCode { get; set; }
        public string? CardCode { get; set; }
        public double? Price { get; set; }
        public string? Currency { get; set; }
        public double? DiscountPercent { get; set; }
        public int? PriceListNum { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? AutoUpdate { get; set; }

        /// <summary>SAP SourceCurrencyEnum.</summary>
        public string? SourcePrice { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Valid { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
    }
    public class SpecialPriceSLFilter : SAPB1SLFilterBase
    {

    }
}
