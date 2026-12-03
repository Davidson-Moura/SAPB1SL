using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.PriceLists
{
    /// <summary>
    /// SAP EntityType "PriceList" (recurso "PriceLists" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class PriceListSL
    {
        /// <summary>SAP BoRoundingMethod.</summary>
        public string? RoundingMethod { get; set; }

        /// <summary>SAP BoPriceListGroupNum.</summary>
        public string? GroupNum { get; set; }
        public int? BasePriceList { get; set; }
        public double? Factor { get; set; }
        public int? PriceListNo { get; set; }
        public string? PriceListName { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IsGrossPrice { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Active { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string? DefaultPrimeCurrency { get; set; }
        public string? DefaultAdditionalCurrency1 { get; set; }
        public string? DefaultAdditionalCurrency2 { get; set; }

        /// <summary>SAP BoRoundingRule.</summary>
        public string? RoundingRule { get; set; }
        public double? FixedAmount { get; set; }
    }
    public class PriceListSLFilter : SAPB1SLFilterBase
    {

    }
}
