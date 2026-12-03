using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Currencies
{
    /// <summary>
    /// SAP EntityType "Currency" (recurso "Currencies" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class CurrencySL
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? DocumentsCode { get; set; }
        public string? InternationalDescription { get; set; }
        public string? HundredthName { get; set; }
        public string? EnglishName { get; set; }
        public string? EnglishHundredthName { get; set; }
        public string? PluralInternationalDescription { get; set; }
        public string? PluralHundredthName { get; set; }
        public string? PluralEnglishName { get; set; }
        public string? PluralEnglishHundredthName { get; set; }

        /// <summary>SAP CurrenciesDecimalsEnum.</summary>
        public string? Decimals { get; set; }

        /// <summary>SAP RoundingSysEnum.</summary>
        public string? Rounding { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? RoundingInPayment { get; set; }
        public double? MaxIncomingAmtDiff { get; set; }
        public double? MaxOutgoingAmtDiff { get; set; }
        public double? MaxIncomingAmtDiffPercent { get; set; }
        public double? MaxOutgoingAmtDiffPercent { get; set; }
    }

    public class CurrencySLFilter : SAPB1SLFilterBase
    {
    }
}
