using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.SalesOpportunities
{
    /// <summary>
    /// SAP EntityType "SalesOpportunities" (recurso "SalesOpportunities" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: SalesOpportunitiesLine, SalesOpportunitiesCompetitionItem, SalesOpportunitiesPartner,
    /// SalesOpportunitiesInterest, SalesOpportunitiesReason.
    /// </summary>
    public class SalesOpportunitiesSL
    {
        public int? SequentialNo { get; set; }
        public string? CardCode { get; set; }
        public int? SalesPerson { get; set; }
        public int? ContactPerson { get; set; }
        public int? Source { get; set; }
        public int? InterestField1 { get; set; }
        public int? InterestField2 { get; set; }
        public int? InterestField3 { get; set; }
        public int? InterestLevel { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? PredictedClosingDate { get; set; }
        public double? MaxLocalTotal { get; set; }
        public double? MaxSystemTotal { get; set; }
        public double? WeightedSumLC { get; set; }
        public double? WeightedSumSC { get; set; }
        public double? GrossProfit { get; set; }
        public double? GrossProfitTotalLocal { get; set; }
        public double? GrossProfitTotalSystem { get; set; }
        public string? Remarks { get; set; }

        /// <summary>SAP BoSoOsStatus.</summary>
        public string? Status { get; set; }

        public int? ReasonForClosing { get; set; }
        public double? TotalAmountLocal { get; set; }
        public double? TotalAmounSystem { get; set; }
        public double? ClosingGrossProfitLocal { get; set; }
        public double? ClosingGrossProfitSystem { get; set; }
        public double? ClosingPercentage { get; set; }
        public int? CurrentStageNo { get; set; }
        public int? CurrentStageNumber { get; set; }
        public string? OpportunityName { get; set; }
        public int? Industry { get; set; }
        public string? LinkedDocumentType { get; set; }
        public int? DataOwnershipfield { get; set; }
        public string? StatusRemarks { get; set; }
        public string? ProjectCode { get; set; }
        public string? BPChanelName { get; set; }
        public int? UserSignature { get; set; }
        public string? CustomerName { get; set; }
        public string? DocumentCheckbox { get; set; }
        public int? LinkedDocumentNumber { get; set; }
        public int? Territory { get; set; }
        public DateTime? ClosingDate { get; set; }
        public int? BPChannelContact { get; set; }
        public string? BPChanelCode { get; set; }

        /// <summary>SAP BoSoClosedInTypes.</summary>
        public string? ClosingType { get; set; }

        public int? AttachmentEntry { get; set; }

        /// <summary>SAP OpportunityTypeEnum.</summary>
        public string? OpportunityType { get; set; }

        public DateTime? UpdateDate { get; set; }
        public TimeSpan? UpdateTime { get; set; }
    }

    public class SalesOpportunitiesSLFilter : SAPB1SLFilterBase
    {
    }
}
