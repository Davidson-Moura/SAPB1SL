using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.CreditPaymentMethods
{
    /// <summary>
    /// SAP EntityType "CreditPaymentMethod" (recurso "CreditPaymentMethods" da Service Layer).
    /// Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas ainda:
    /// nenhuma.
    /// </summary>
    public class CreditPaymentMethodSL
    {
        public int? PaymentMethodCode { get; set; }
        public string? Name { get; set; }
        public int? AssignedtoCreditCard { get; set; }
        public string? PaymentCode { get; set; }
        public double? MinimumCreditAmount { get; set; }
        public double? MinimumPaymentAmount { get; set; }
        public double? MaxQtyWithoutApproval { get; set; }

        /// <summary>SAP InstallmentPaymentsPossiblityEnum.</summary>
        public string? InstallmentPaymentsPossible { get; set; }
    }

    public class CreditPaymentMethodSLFilter : SAPB1SLFilterBase
    {
    }
}
