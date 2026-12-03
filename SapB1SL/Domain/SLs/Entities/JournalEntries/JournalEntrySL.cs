using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.JournalEntries
{
    /// <summary>
    /// SAP EntityType "JournalEntry" (recurso "JournalEntries" da Service Layer). Fidelidade total às
    /// propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas ainda: JournalEntryLines,
    /// WithholdingTaxDataCollection, ElectronicProtocols.
    /// </summary>
    public class JournalEntrySL
    {
        public DateTime? ReferenceDate { get; set; }
        public string? Memo { get; set; }
        public string? Reference { get; set; }
        public string? Reference2 { get; set; }
        public string? TransactionCode { get; set; }
        public string? ProjectCode { get; set; }
        public DateTime? TaxDate { get; set; }
        public int? JdtNum { get; set; }
        public string? Indicator { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? UseAutoStorno { get; set; }

        public DateTime? StornoDate { get; set; }
        public DateTime? VatDate { get; set; }
        public int? Series { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? StampTax { get; set; }

        public DateTime? DueDate { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? AutoVAT { get; set; }

        public int? Number { get; set; }
        public int? FolioNumber { get; set; }
        public string? FolioPrefixString { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ReportEU { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Report347 { get; set; }

        /// <summary>SAP PrintStatusEnum.</summary>
        public string? Printed { get; set; }

        public int? LocationCode { get; set; }

        /// <summary>SAP TransTypesEnum.</summary>
        public string? OriginalJournal { get; set; }

        public int? Original { get; set; }
        public string? BaseReference { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? BlockDunningLetter { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? AutomaticWT { get; set; }

        public double? WTSum { get; set; }
        public double? WTSumSC { get; set; }
        public double? WTSumFC { get; set; }
        public string? SignatureInputMessage { get; set; }
        public string? SignatureDigest { get; set; }
        public string? CertificationNumber { get; set; }
        public int? PrivateKeyVersion { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Corisptivi { get; set; }

        public string? Reference3 { get; set; }
        public string? DocumentType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DeferredTax { get; set; }

        public int? BlanketAgreementNumber { get; set; }

        /// <summary>SAP OperationCodeTypeEnum.</summary>
        public string? OperationCode { get; set; }

        /// <summary>SAP ResidenceNumberTypeEnum.</summary>
        public string? ResidenceNumberType { get; set; }

        /// <summary>SAP ECDPostingTypeEnum.</summary>
        public string? ECDPostingType { get; set; }

        public int? ExposedTransNumber { get; set; }
        public string? PointOfIssueCode { get; set; }

        /// <summary>SAP FolioLetterEnum.</summary>
        public string? Letter { get; set; }

        public int? FolioNumberFrom { get; set; }
        public int? FolioNumberTo { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IsCostCenterTransfer { get; set; }

        public string? ReportingSectionControlStatementVAT { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ExcludeFromTaxReportControlStatementVAT { get; set; }

        public string? SAPPassport { get; set; }
        public int? Cig { get; set; }
        public int? Cup { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? AdjustTransaction { get; set; }

        public int? AttachmentEntry { get; set; }

        /// <summary>SAP SAFTTransactionTypeEnum.</summary>
        public string? SAFTTransactionType { get; set; }

        public string? AllocationNumberIL { get; set; }
        public string? SAFTTransactionTypeEx { get; set; }
    }

    public class JournalEntrySLFilter : SAPB1SLFilterBase
    {
    }
}
