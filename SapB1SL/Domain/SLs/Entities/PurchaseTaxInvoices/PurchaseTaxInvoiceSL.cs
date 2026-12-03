using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.PurchaseTaxInvoices
{
    /// <summary>
    /// SAP EntityType "PurchaseTaxInvoice" (recurso "PurchaseTaxInvoices" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: PurchaseTaxInvoiceLines, PurchaseTaxInvoiceOperationCodes, PurchaseTaxInvoiceDocumentReferences,
    /// PurchaseTaxInvoiceLinkedDownPayments.
    /// </summary>
    public class PurchaseTaxInvoiceSL
    {
        public int? DocEntry { get; set; }
        public int? DocNum { get; set; }

        /// <summary>SAP BoTaxInvoiceTypes.</summary>
        public string? DocType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Printed { get; set; }

        public DateTime? DocDate { get; set; }
        public string? CardCode { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public DateTime? DocDueDate { get; set; }
        public int? Series { get; set; }
        public int? Segment { get; set; }
        public int? ContactPersonCode { get; set; }
        public DateTime? TaxDate { get; set; }
        public string? Comments { get; set; }
        public string? ShipToCode { get; set; }
        public string? Address { get; set; }
        public string? Address2 { get; set; }

        /// <summary>SAP BoCurrencySources.</summary>
        public string? CurrencySource { get; set; }

        public string? DocCurrency { get; set; }
        public string? CustomerOrVendorRefNo { get; set; }
        public string? CustomerOrVendorName { get; set; }
        public DateTime? CancelDate { get; set; }
        public double? DocumentTotal { get; set; }
        public double? TaxTotal { get; set; }
        public string? PaymentRefNo { get; set; }
        public DateTime? PaymentRefDate { get; set; }
        public int? AlterationRevision { get; set; }
    }

    public class PurchaseTaxInvoiceSLFilter : SAPB1SLFilterBase
    {
    }
}
