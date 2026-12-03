using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.UserDefaultGroups
{
    /// <summary>
    /// SAP EntityType "UserDefaultGroup" (recurso "UserDefaultGroups" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: DefaultDocument, DefaultCreditCard.
    /// </summary>
    public class UserDefaultGroupSL
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Warehouse { get; set; }
        public int? SalesEmployee { get; set; }
        public string? BPforInvoicePayment { get; set; }
        public string? CashAccount { get; set; }
        public string? CheckingAcct { get; set; }

        /// <summary>SAP BoPrintReceiptEnum.</summary>
        public string? PrintReceipt { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PrintInvoiceandPaymentinS { get; set; }
        public int? WindowsColor { get; set; }
        public string? Address { get; set; }
        public string? Country { get; set; }
        public string? PrintingHeader { get; set; }
        public string? PhoneNumber1 { get; set; }
        public string? PhoneNumber2 { get; set; }
        public string? FaxNumber { get; set; }
        public string? eMail { get; set; }
        public string? AddressinForeignLanguage { get; set; }
        public string? PrintingHeaderInForeignLangu { get; set; }
        public string? PhoneNumber1ForeignLang { get; set; }
        public string? PhoneNumber2ForeignLang { get; set; }
        public string? FaxNumberForeignLang { get; set; }
        public string? DefaultTaxCode { get; set; }
        public string? AdditionalIdNumber { get; set; }
        public int? UserSignature { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? UseTax { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? UseWarehouseAddressinAPD { get; set; }
        public int? BPLID { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? AssetInDoc { get; set; }

        /// <summary>SAP BoSuppLangs.</summary>
        public string? LanguageCode { get; set; }
    }
    public class UserDefaultGroupSLFilter : SAPB1SLFilterBase
    {

    }
}
