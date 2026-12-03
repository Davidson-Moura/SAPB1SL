using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.SalesStages
{
    /// <summary>
    /// SAP EntityType "SalesStage" (recurso "SalesStages" da Service Layer). Fidelidade total às
    /// propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas ainda: nenhuma.
    /// </summary>
    public class SalesStageSL
    {
        public int? SequenceNo { get; set; }
        public string? Name { get; set; }
        public int? Stageno { get; set; }
        public double? ClosingPercentage { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Cancelled { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IsSales { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IsPurchasing { get; set; }
    }

    public class SalesStageSLFilter : SAPB1SLFilterBase
    {
    }
}
