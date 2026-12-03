using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.SalesTaxAuthorities
{
    /// <summary>
    /// SAP EntityType "SalesTaxAuthority" (recurso "SalesTaxAuthorities" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: TaxDefinitions.
    /// </summary>
    public class SalesTaxAuthoritySL
    {
        public string? UseTaxAccount { get; set; }
        public int? UserSignature { get; set; }
        public int? Type { get; set; }
        public string? AOrRTaxAccount { get; set; }
        public double? Rate { get; set; }
        public string? AOrPTaxAccount { get; set; }
        public double? NonDeductiblePrecent { get; set; }
        public string? NonDeductibleAccount { get; set; }
        public string? Name { get; set; }
        public string? DeferredTaxAccount { get; set; }
        public string? Code { get; set; }
        public double? MinTaxableAmount { get; set; }
        public double? MaxTaxableAmount { get; set; }
        public double? FlatTaxAmount { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? InclInPrice { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Exempt { get; set; }

        public string? APExpAccount { get; set; }
        public string? ARExpAccount { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? InclInGrossRevenue { get; set; }

        public int? TextCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? InclInFirstInstallment { get; set; }

        public double? ReverseChargePercent { get; set; }
        public string? SalesTaxRCMAccount { get; set; }
        public string? SalesTaxRCMClrAccount { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? VATExemption { get; set; }

        public double? VATExemptionBasePercent { get; set; }
        public double? VATExemptionPercent { get; set; }
    }

    public class SalesTaxAuthoritySLFilter : SAPB1SLFilterBase
    {
    }
}
