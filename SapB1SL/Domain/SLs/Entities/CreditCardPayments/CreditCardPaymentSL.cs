using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.CreditCardPayments
{
    /// <summary>
    /// SAP EntityType "CreditCardPayment" (recurso "CreditCardPayments" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class CreditCardPaymentSL
    {
        public string? DueDateCode { get; set; }
        public string? DueDateName { get; set; }

        /// <summary>SAP DueDateTypesEnum.</summary>
        public string? DueDatesType { get; set; }
        public int? PaymentAfterDays { get; set; }
        public int? PaymentAfterMonths { get; set; }
        public int? FromDay1 { get; set; }
        public int? ToDay1 { get; set; }
        public int? PaymentDay1 { get; set; }
        public int? NoOfMonths1 { get; set; }
        public int? FromDay2 { get; set; }
        public int? ToDay2 { get; set; }
        public int? PaymentDay2 { get; set; }
        public int? NoOfMonths2 { get; set; }
        public int? FromDay3 { get; set; }
        public int? ToDay3 { get; set; }
        public int? PaymentDay3 { get; set; }
        public int? NoOfMonths3 { get; set; }
        public int? FromDay4 { get; set; }
        public int? ToDay4 { get; set; }
        public int? PaymentDay4 { get; set; }
        public int? NoOfMonths4 { get; set; }
    }
    public class CreditCardPaymentSLFilter : SAPB1SLFilterBase
    {

    }
}
