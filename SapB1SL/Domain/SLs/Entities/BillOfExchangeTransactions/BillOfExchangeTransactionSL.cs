using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.BillOfExchangeTransactions
{
    /// <summary>
    /// SAP EntityType "BillOfExchangeTransaction" (recurso "BillOfExchangeTransactions" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: BillOfExchangeTransactionLines, BillOfExchangeTransDeposits, BillOfExchangeTransBankPages.
    /// </summary>
    public class BillOfExchangeTransactionSL
    {
        /// <summary>SAP BoBOTFromStatus.</summary>
        public string? StatusFrom { get; set; }

        /// <summary>SAP BoBOTToStatus.</summary>
        public string? StatusTo { get; set; }

        public DateTime? TransactionDate { get; set; }
        public TimeSpan? TransactionTime { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IsBoeReconciled { get; set; }

        public int? TransactionNumber { get; set; }
        public DateTime? PostingDate { get; set; }
        public DateTime? TaxDate { get; set; }
        public int? BOETransactionkey { get; set; }
    }

    public class BillOfExchangeTransactionSLFilter : SAPB1SLFilterBase
    {
    }
}
