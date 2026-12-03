using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.ChecksforPayment
{
    /// <summary>
    /// SAP EntityType "ChecksforPayment" (recurso "ChecksforPayment" da Service Layer). Fidelidade
    /// total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas ainda:
    /// ChecksforPaymentLines, ChecksforPaymentPrintStatus, ChecksforPaymentDocumentReferences.
    /// </summary>
    public class ChecksforPaymentSL
    {
        public int? CheckKey { get; set; }
        public int? CheckNumber { get; set; }
        public string? BankCode { get; set; }
        public string? Branch { get; set; }
        public string? BankName { get; set; }
        public DateTime? CheckDate { get; set; }
        public string? AccountNumber { get; set; }
        public string? Details { get; set; }
        public string? JournalEntryReference { get; set; }
        public DateTime? PaymentDate { get; set; }
        public int? PaymentNo { get; set; }
        public double? CheckAmount { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Transferable { get; set; }

        public string? VendorCode { get; set; }
        public string? CheckCurrency { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Canceled { get; set; }

        /// <summary>SAP BoCpCardAcct.</summary>
        public string? CardOrAccount { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Printed { get; set; }

        public string? VendorName { get; set; }
        public string? Signature { get; set; }
        public string? CustomerAccountCode { get; set; }
        public int? TransactionNumber { get; set; }
        public string? Address { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CreateJournalEntry { get; set; }

        public DateTime? UpdateDate { get; set; }
        public DateTime? CreationDate { get; set; }
        public double? TaxTotal { get; set; }
        public DateTime? TaxDate { get; set; }
        public double? DeductionRefundAmount { get; set; }
        public int? PrintedBy { get; set; }
        public string? CountryCode { get; set; }
        public string? TotalinWords { get; set; }
        public string? AddressName { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ManualCheck { get; set; }

        public int? AttachmentEntry { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ECheck { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PrintConfirm { get; set; }
    }

    public class ChecksforPaymentSLFilter : SAPB1SLFilterBase
    {
    }
}
