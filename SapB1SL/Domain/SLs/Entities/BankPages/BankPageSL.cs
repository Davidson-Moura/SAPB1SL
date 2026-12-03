using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.BankPages
{
    /// <summary>
    /// SAP EntityType "BankPage" (recurso "BankPages" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class BankPageSL
    {
        public string? AccountCode { get; set; }
        public int? Sequence { get; set; }
        public string? AccountName { get; set; }
        public string? Reference { get; set; }
        public DateTime? DueDate { get; set; }
        public string? Memo { get; set; }
        public double? DebitAmount { get; set; }
        public double? CreditAmount { get; set; }
        public int? BankMatch { get; set; }
        public string? DataSource { get; set; }
        public int? UserSignature { get; set; }
        public string? ExternalCode { get; set; }
        public string? CardCode { get; set; }
        public string? CardName { get; set; }
        public int? StatementNumber { get; set; }
        public string? InvoiceNumber { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PaymentCreated { get; set; }
        public int? VisualOrder { get; set; }

        /// <summary>SAP BoBpsDocTypes.</summary>
        public string? DocNumberType { get; set; }
        public string? PaymentReference { get; set; }
        public string? InvoiceNumberEx { get; set; }
        public string? BICSwiftCode { get; set; }
    }

    public class BankPageSLFilter : SAPB1SLFilterBase
    {
    }
}
