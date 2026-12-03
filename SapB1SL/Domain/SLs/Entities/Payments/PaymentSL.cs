using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Payments
{
    /// <summary>
    /// SAP EntityType "Payment" (recursos "IncomingPayments", "PaymentDrafts", "VendorPayments" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: PaymentCheck, PaymentInvoice, PaymentCreditCard, PaymentAccount, PaymentDocumentReferences,
    /// BillOfExchange, WithholdingTaxCertificatesData, ElectronicProtocol, CashFlowAssignment,
    /// Payments_ApprovalRequest, WithholdingTaxDataWTX.
    /// </summary>
    public class PaymentSL
    {
        public int? DocNum { get; set; }

        /// <summary>SAP BoRcptTypes.</summary>
        public string? DocType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? HandWritten { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Printed { get; set; }
        public DateTime? DocDate { get; set; }
        public string? CardCode { get; set; }
        public string? CardName { get; set; }
        public string? Address { get; set; }
        public string? CashAccount { get; set; }
        public string? DocCurrency { get; set; }
        public double? CashSum { get; set; }
        public string? CheckAccount { get; set; }
        public string? TransferAccount { get; set; }
        public double? TransferSum { get; set; }
        public DateTime? TransferDate { get; set; }
        public string? TransferReference { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? LocalCurrency { get; set; }
        public double? DocRate { get; set; }
        public string? Reference1 { get; set; }
        public string? Reference2 { get; set; }
        public string? CounterReference { get; set; }
        public string? PaymentReferenceNo { get; set; }
        public string? Remarks { get; set; }
        public string? JournalRemarks { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? SplitTransaction { get; set; }
        public int? ContactPersonCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ApplyVAT { get; set; }
        public DateTime? TaxDate { get; set; }
        public int? Series { get; set; }
        public string? BankCode { get; set; }
        public string? BankAccount { get; set; }
        public double? DiscountPercent { get; set; }
        public string? ProjectCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CurrencyIsLocal { get; set; }
        public double? DeductionPercent { get; set; }
        public double? DeductionSum { get; set; }
        public double? CashSumFC { get; set; }
        public double? CashSumSys { get; set; }
        public string? BoeAccount { get; set; }
        public double? BillOfExchangeAmount { get; set; }

        /// <summary>SAP BoBoeStatus.</summary>
        public string? BillofExchangeStatus { get; set; }
        public double? BillOfExchangeAmountFC { get; set; }
        public double? BillOfExchangeAmountSC { get; set; }
        public string? BillOfExchangeAgent { get; set; }
        public string? WTCode { get; set; }
        public double? WTAmount { get; set; }
        public double? WTAmountFC { get; set; }
        public double? WTAmountSC { get; set; }
        public string? WTAccount { get; set; }
        public double? WTTaxableAmount { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Proforma { get; set; }
        public string? PayToBankCode { get; set; }
        public string? PayToBankBranch { get; set; }
        public string? PayToBankAccountNo { get; set; }
        public string? PayToCode { get; set; }
        public string? PayToBankCountry { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IsPayToBank { get; set; }
        public int? DocEntry { get; set; }

        /// <summary>SAP BoPaymentPriorities.</summary>
        public string? PaymentPriority { get; set; }
        public string? TaxGroup { get; set; }
        public double? BankChargeAmount { get; set; }
        public double? BankChargeAmountInFC { get; set; }
        public double? BankChargeAmountInSC { get; set; }
        public double? UnderOverpaymentdifference { get; set; }
        public double? UnderOverpaymentdiffSC { get; set; }
        public double? WtBaseSum { get; set; }
        public double? WtBaseSumFC { get; set; }
        public double? WtBaseSumSC { get; set; }
        public DateTime? VatDate { get; set; }
        public string? TransactionCode { get; set; }

        /// <summary>SAP BoORCTPaymentTypeEnum.</summary>
        public string? PaymentType { get; set; }
        public double? TransferRealAmount { get; set; }

        /// <summary>SAP BoPaymentsObjectType.</summary>
        public string? DocObjectCode { get; set; }

        /// <summary>SAP BoRcptTypes.</summary>
        public string? DocTypte { get; set; }
        public DateTime? DueDate { get; set; }
        public int? LocationCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Cancelled { get; set; }

        /// <summary>SAP CancelStatusEnum.</summary>
        public string? CancelStatus { get; set; }
        public string? ControlAccount { get; set; }
        public double? UnderOverpaymentdiffFC { get; set; }

        /// <summary>SAP PaymentsAuthorizationStatusEnum.</summary>
        public string? AuthorizationStatus { get; set; }
        public int? BPLID { get; set; }
        public string? BPLName { get; set; }
        public string? VATRegNum { get; set; }
        public int? BlanketAgreement { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PaymentByWTCertif { get; set; }
        public int? Cig { get; set; }
        public int? Cup { get; set; }
        public int? AttachmentEntry { get; set; }
        public string? SignatureInputMessage { get; set; }
        public string? SignatureDigest { get; set; }
        public string? CertificationNumber { get; set; }
        public int? PrivateKeyVersion { get; set; }
        public int? EDocExportFormat { get; set; }

        /// <summary>SAP ElecCommStatusEnum.</summary>
        public string? ElecCommStatus { get; set; }
        public string? ElecCommMessage { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? SplitVendorCreditRow { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DigitalPayments { get; set; }
        public string? AllocationNumberIL { get; set; }
    }

    public class PaymentSLFilter : SAPB1SLFilterBase
    {

    }
}
