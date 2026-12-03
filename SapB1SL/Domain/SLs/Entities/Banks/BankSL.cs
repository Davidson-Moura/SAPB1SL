using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Banks
{
    /// <summary>
    /// SAP EntityType "Bank" (recurso "Banks" da Service Layer). Fidelidade total às propriedades
    /// escalares reais, exceto UDFs ("U_*"). Não modeladas ainda: nenhuma.
    /// </summary>
    public class BankSL
    {
        public string? BankCode { get; set; }
        public string? BankName { get; set; }
        public string? AccountforOutgoingChecks { get; set; }
        public string? BranchforOutgoingChecks { get; set; }
        public int? NextCheckNumber { get; set; }
        public string? SwiftNo { get; set; }
        public string? IBAN { get; set; }
        public string? CountryCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PostOffice { get; set; }

        public int? AbsoluteEntry { get; set; }
        public int? DefaultBankAccountKey { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DigitalPayments { get; set; }
    }

    public class BankSLFilter : SAPB1SLFilterBase
    {
    }
}
