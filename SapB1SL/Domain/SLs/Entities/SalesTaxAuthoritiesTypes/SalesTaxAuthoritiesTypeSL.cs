using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.SalesTaxAuthoritiesTypes
{
    /// <summary>
    /// SAP EntityType "SalesTaxAuthoritiesType" (recurso "SalesTaxAuthoritiesTypes" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class SalesTaxAuthoritiesTypeSL
    {
        public int? UserSignature { get; set; }
        public string? Name { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? VAT { get; set; }
        public int? Numerator { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? TaxCreditControl { get; set; }
        public int? NfTaxId { get; set; }
        public int? TaxParamSetId { get; set; }
    }

    public class SalesTaxAuthoritiesTypeSLFilter : SAPB1SLFilterBase
    {
    }
}
