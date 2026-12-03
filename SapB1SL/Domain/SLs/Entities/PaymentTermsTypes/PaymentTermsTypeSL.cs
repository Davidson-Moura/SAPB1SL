using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.PaymentTermsTypes
{
    /// <summary>
    /// SAP EntityType "PaymentTermsType" (recurso "PaymentTermsTypes" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class PaymentTermsTypeSL
    {
        public int? GroupNumber { get; set; }
        public string? PaymentTermsGroupName { get; set; }

        /// <summary>SAP BoPayTermDueTypes.</summary>
        public string? StartFrom { get; set; }
        public int? NumberOfAdditionalMonths { get; set; }
        public int? NumberOfAdditionalDays { get; set; }
        public double? CreditLimit { get; set; }
        public double? GeneralDiscount { get; set; }
        public double? InterestOnArrears { get; set; }
        public int? PriceListNo { get; set; }
        public double? LoadLimit { get; set; }

        /// <summary>SAP BoOpenIncPayment.</summary>
        public string? OpenReceipt { get; set; }
        public string? DiscountCode { get; set; }
        public string? DunningCode { get; set; }

        /// <summary>SAP BoBaselineDate.</summary>
        public string? BaselineDate { get; set; }
        public int? NumberOfInstallments { get; set; }
        public int? NumberOfToleranceDays { get; set; }

        /// <summary>SAP BoPayTermDueTypes.</summary>
        public string? EndAt { get; set; }
    }

    public class PaymentTermsTypeSLFilter : SAPB1SLFilterBase
    {

    }
}
