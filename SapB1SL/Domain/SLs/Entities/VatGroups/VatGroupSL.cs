using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.VatGroups
{
    /// <summary>
    /// SAP EntityType "VatGroup" (recurso "VatGroups" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: VatGroups_Line.
    /// </summary>
    public class VatGroupSL
    {
        public string? Code { get; set; }
        public string? Name { get; set; }

        /// <summary>SAP BoVatCategoryEnum.</summary>
        public string? Category { get; set; }
        public string? TaxAccount { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? EU { get; set; }
        public string? TriangularDeal { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? AcquisitionReverse { get; set; }
        public double? NonDeduct { get; set; }
        public string? AcquisitionTax { get; set; }
        public string? GoodsShipment { get; set; }
        public string? NonDeductAcc { get; set; }
        public string? DeferredTaxAcc { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Correction { get; set; }
        public string? VatCorrection { get; set; }
        public string? EqualizationTaxAccount { get; set; }
        public string? ServiceSupply { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Inactive { get; set; }

        /// <summary>SAP TaxTypeBlackListEnum.</summary>
        public string? TaxTypeBlackList { get; set; }

        /// <summary>SAP Report349CodeListEnum.</summary>
        public string? Report349Code { get; set; }
        public string? VATInRevenueAccount { get; set; }
        public string? DownPaymentTaxOffsetAccount { get; set; }
        public string? CashDiscountAccount { get; set; }
        public string? VATDeductibleAccount { get; set; }

        /// <summary>SAP VatGroupsTaxRegionEnum.</summary>
        public string? TaxRegion { get; set; }
        public string? AcquisitionReverseCorrespondingTaxCode { get; set; }
        public int? EBooksVatCategory { get; set; }
        public string? TaxExemptionReason { get; set; }

        /// <summary>SAP SAFTTaxCodeEnum.</summary>
        public string? SAFTTaxCode { get; set; }
        public int? EBooksVatExemptionCause { get; set; }
        public int? EBooksVatExpClassType { get; set; }
        public int? EBooksVatExpClassCategory { get; set; }
        public string? SAFTTaxCodeEx { get; set; }
        public string? GroupDescription { get; set; }
        public int? VATType { get; set; }
        public string? FReINVTaxExemptionReason { get; set; }
    }

    public class VatGroupSLFilter : SAPB1SLFilterBase
    {

    }
}
