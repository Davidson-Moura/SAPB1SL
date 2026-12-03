using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.ChartOfAccounts
{
    /// <summary>SAP EntityType "ChartOfAccount". Subconjunto curado dos ~78 campos reais.</summary>
    public class ChartOfAccountSL
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
        public double? Balance { get; set; }
        public double? Balance_syscurr { get; set; }
        public double? Balance_FrgnCurr { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CashAccount { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ActiveAccount { get; set; }

        /// <summary>SAP BoAccountTypes (at_Revenues/at_Expenses/at_Other).</summary>
        public string? AccountType { get; set; }

        public string? AcctCurrency { get; set; }
        public string? FatherAccountKey { get; set; }
        public string? ExternalCode { get; set; }

        /// <summary>Código do projeto (Projects.Code).</summary>
        public string? ProjectCode { get; set; }

        public string? Details { get; set; }
        public string? ForeignName { get; set; }
    }

    public class ChartOfAccountSLFilter : SAPB1SLFilterBase
    {
    }
}
