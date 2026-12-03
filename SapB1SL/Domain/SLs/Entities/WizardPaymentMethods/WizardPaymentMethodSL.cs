using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.WizardPaymentMethods
{
    /// <summary>
    /// SAP EntityType "WizardPaymentMethod" (recurso "WizardPaymentMethods" da Service Layer).
    /// Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas ainda:
    /// CurrencyRestrictions.
    /// </summary>
    public class WizardPaymentMethodSL
    {
        public string? PaymentMethodCode { get; set; }
        public string? Description { get; set; }

        /// <summary>SAP BoPaymentTypeEnum.</summary>
        public string? Type { get; set; }

        /// <summary>SAP BoPaymentMeansEnum.</summary>
        public string? PaymentMeans { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CheckAddress { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CheckBankDetails { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CollectionAuthorizationCheck { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? BlockForeignPayment { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? BlockForeignBank { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CurrencyRestriction { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PostOfficeBank { get; set; }

        public double? MinimumAmount { get; set; }
        public double? MaximumAmount { get; set; }
        public string? DefaultBank { get; set; }
        public int? UserSignature { get; set; }
        public DateTime? CreationDate { get; set; }
        public string? BankCountry { get; set; }
        public string? DefaultAccount { get; set; }
        public string? GLAccount { get; set; }
        public string? Branch { get; set; }
        public string? KeyCode { get; set; }
        public string? TransactionType { get; set; }
        public string? Format { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? AgentCollection { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? SendforAcceptance { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? GroupByDate { get; set; }

        public string? DepositNorm { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DebitMemo { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? GroupByPaymentReference { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? GroupInvoicesbyPay { get; set; }

        /// <summary>SAP BoDueDateEnum.</summary>
        public string? DueDateSelection { get; set; }

        public int? PaymentTermsCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PosttoGLInterimAccount { get; set; }

        public int? BankAccountKey { get; set; }
        public string? DocType { get; set; }
        public string? Accepted { get; set; }
        public string? PortfolioID { get; set; }
        public string? CurCode { get; set; }
        public string? Instruction1 { get; set; }
        public string? Instruction2 { get; set; }
        public string? PaymentPlace { get; set; }
        public string? BarcodeDll { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Active { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? GroupInvoicesByPayToBank { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? GroupInvoicesByCurrency { get; set; }

        public double? BankChargeRate { get; set; }
        public string? ReportCode { get; set; }
        public string? CancelInstruction { get; set; }
        public string? OccurenceCode { get; set; }
        public string? MovementCode { get; set; }
        public string? DirectDebit { get; set; }
    }

    public class WizardPaymentMethodSLFilter : SAPB1SLFilterBase
    {
    }
}
