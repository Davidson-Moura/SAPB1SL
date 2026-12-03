using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.HouseBankAccounts
{
    /// <summary>
    /// SAP EntityType "HouseBankAccount" (recurso "HouseBankAccounts" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class HouseBankAccountSL
    {
        public string? BankCode { get; set; }
        public string? AccNo { get; set; }
        public string? Branch { get; set; }
        public int? NextCheckNo { get; set; }
        public string? GLAccount { get; set; }
        public string? DSC1_STREET_ALIAS { get; set; }
        public string? Block { get; set; }
        public string? ZipCode { get; set; }
        public string? City { get; set; }
        public string? County { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? BISR { get; set; }
        public string? ControlKey { get; set; }
        public string? UserNo1 { get; set; }
        public string? UserNo2 { get; set; }
        public string? UserNo3 { get; set; }
        public string? UserNo4 { get; set; }
        public string? IBAN { get; set; }
        public string? DebtofDiscountedBillofExc { get; set; }
        public int? ToleranceDays { get; set; }
        public double? MinAmountofBillofExchang { get; set; }
        public double? MaxAmountofBillofExchan { get; set; }
        public double? DiscountLimit { get; set; }
        public int? DaysInAdvance { get; set; }
        public string? BankonCollection { get; set; }
        public string? BankonDiscounted { get; set; }
        public string? GLInterimAccount { get; set; }
        public int? AbsoluteEntry { get; set; }
        public int? BankKey { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? LockChecksPrinting { get; set; }
        public string? TemplateName { get; set; }
        public int? MaximumLines { get; set; }

        /// <summary>SAP PrintOnEnum.</summary>
        public string? PrintOn { get; set; }
        public string? CustomerIdNumber { get; set; }
        public string? ISRBillerID { get; set; }
        public int? ISRType { get; set; }
        public string? AccountCheckDigit { get; set; }
        public int? OurNumber { get; set; }
        public string? AgreementNumber { get; set; }
        public string? AddressType { get; set; }
        public string? StreetNo { get; set; }
        public string? Building { get; set; }
        public int? IncomingPaymentSeries { get; set; }
        public int? OutgoingPaymentSeries { get; set; }
        public int? JournalEntrySeries { get; set; }
        public string? ImportFileName { get; set; }
        public string? AccountName { get; set; }
        public string? BICSwiftCode { get; set; }
        public string? FineAccount { get; set; }
        public string? InterestAccount { get; set; }
        public string? DiscountAccount { get; set; }
        public string? ServiceFeeAccount { get; set; }
        public string? IOFTaxAccount { get; set; }
        public string? OtherExpensesAccount { get; set; }
        public string? OtherIncomesAccount { get; set; }
        public string? RetornoFileName { get; set; }
        public string? BranchCheckDigit { get; set; }
        public string? CollectionCode { get; set; }
        public int? FileSeqNextNumber { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? NoValidationForStartingEndingBal { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ECheck { get; set; }
    }

    public class HouseBankAccountSLFilter : SAPB1SLFilterBase
    {
    }
}
