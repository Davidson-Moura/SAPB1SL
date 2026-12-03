using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.PaymentRunExport
{
    /// <summary>
    /// SAP EntityType "PaymentRunExport" (recurso "PaymentRunExport" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: PaymentRunExport_Line.
    /// </summary>
    public class PaymentRunExportSL
    {
        public int? AbsoluteEntry { get; set; }
        public DateTime? RunDate { get; set; }
        public string? VendorNum { get; set; }
        public string? CustomerNum { get; set; }
        public string? PaymentMethod { get; set; }
        public int? DocNum { get; set; }
        public DateTime? FiscalYear { get; set; }
        public string? Countery { get; set; }
        public string? CompanyTaxNum { get; set; }
        public string? PayeeName { get; set; }
        public string? PayeePostalCode { get; set; }
        public string? PayeeCity { get; set; }
        public string? PayeeStreet { get; set; }
        public string? PayeeCountry { get; set; }
        public string? PayeeState { get; set; }
        public string? PayeeBankName { get; set; }
        public string? PayeeBankZip { get; set; }
        public string? PayeeBankCity { get; set; }
        public string? PayeeBankStreet { get; set; }
        public string? PayeeBankCountry { get; set; }
        public string? PayeeBankAccount { get; set; }
        public string? PayeeBankCode { get; set; }
        public string? PayeeBankCtrlKey { get; set; }
        public string? PayeeBankSwiftNum { get; set; }
        public string? PayeeBankIBAN { get; set; }
        public DateTime? PostingDate { get; set; }
        public string? BankAccount { get; set; }
        public string? BankCountry { get; set; }
        public string? BankCode { get; set; }
        public string? BankIBAN { get; set; }
        public string? GLAccount { get; set; }
        public string? Currency { get; set; }
        public double? DocAmountLocal { get; set; }
        public string? DocCurrnecy { get; set; }
        public double? DocAmountForign { get; set; }
        public double? DocCashDiscount { get; set; }
        public double? DocCashDiscountForign { get; set; }
        public int? DocNumOffieldPaid { get; set; }
        public double? DocRate { get; set; }
        public int? WizCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CollectionAuthorization { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PayeeBankPostOffice { get; set; }
        public int? PayeeBankNextCheckNumber { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PayeeBankHouseBank { get; set; }
        public string? PayeeBankBlock { get; set; }
        public string? PayeeBankCounty { get; set; }
        public string? PayeeBankState { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PayeeBankBISR { get; set; }
        public string? PayeeBankUserNum1 { get; set; }
        public string? PayeeBankUserNum2 { get; set; }
        public string? PayeeBankUserNum3 { get; set; }
        public string? PayeeBankUserNum4 { get; set; }
        public string? InstructionKey { get; set; }
        public string? PaymentFormat { get; set; }
        public string? CompanyName { get; set; }
        public string? CompanyAddress { get; set; }

        /// <summary>SAP BoOpexStatus.</summary>
        public string? Status { get; set; }
        public string? CompIsrBillerID { get; set; }
        public string? VendorIsrBillerID { get; set; }
        public string? AdditionalIdNumber { get; set; }
        public string? OrganizationNumber { get; set; }
        public string? PayeeBankBranch { get; set; }
        public string? PaymentBankBranch { get; set; }
        public string? UserName { get; set; }
        public string? UserEMail { get; set; }
        public string? UserMobilePhoneNumber { get; set; }
        public string? UserFaxNumber { get; set; }
        public int? UserDepartment { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DebitMemo { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? EUInternalTransfer { get; set; }
        public string? FilePath { get; set; }
        public string? OrderingParty { get; set; }
        public string? PaymentBankControlKey { get; set; }
        public string? PayeeTaxNumber { get; set; }
        public string? PaymentKeyCode { get; set; }
        public string? PayeeReferenceDetails { get; set; }
        public string? FormatName { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PaymentDonewithCheck { get; set; }
        public string? CompanyBlock { get; set; }
        public string? CompanyCity { get; set; }
        public string? CompanyCounty { get; set; }
        public string? CompanyState { get; set; }
        public string? CompanyStreet { get; set; }
        public string? CompanyZipCode { get; set; }
        public string? PaymentBankCharges { get; set; }
        public string? PaymentBankUserNo1 { get; set; }
        public string? PaymentBankUserNo2 { get; set; }
        public string? PaymentBankUserNo3 { get; set; }
        public string? PaymentBankUserNo4 { get; set; }
        public string? PaymentBankChargesAllocationCode { get; set; }
        public int? PaymentOrderNum { get; set; }
        public string? FreeText1 { get; set; }
        public string? FreeText2 { get; set; }
        public string? FreeText3 { get; set; }

        /// <summary>SAP PaymentRunExportRowTypeEnum.</summary>
        public string? RowType { get; set; }
    }
    public class PaymentRunExportSLFilter : SAPB1SLFilterBase
    {

    }
}
