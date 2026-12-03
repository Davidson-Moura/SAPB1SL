using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.ProductionOrders
{
    /// <summary>
    /// SAP EntityType "ProductionOrder" (recurso "ProductionOrders" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: ProductionOrderLine, ProductionOrdersSalesOrderLine, ProductionOrdersStage,
    /// ProductionOrdersDocumentReference.
    /// </summary>
    public class ProductionOrderSL
    {
        public int? AbsoluteEntry { get; set; }
        public int? DocumentNumber { get; set; }
        public int? Series { get; set; }
        public string? ItemNo { get; set; }

        /// <summary>SAP BoProductionOrderStatusEnum.</summary>
        public string? ProductionOrderStatus { get; set; }

        /// <summary>SAP BoProductionOrderTypeEnum.</summary>
        public string? ProductionOrderType { get; set; }
        public double? PlannedQuantity { get; set; }
        public double? CompletedQuantity { get; set; }
        public double? RejectedQuantity { get; set; }
        public DateTime? PostingDate { get; set; }
        public DateTime? DueDate { get; set; }
        public int? ProductionOrderOriginEntry { get; set; }
        public int? ProductionOrderOriginNumber { get; set; }

        /// <summary>SAP BoProductionOrderOriginEnum.</summary>
        public string? ProductionOrderOrigin { get; set; }
        public int? UserSignature { get; set; }
        public string? Remarks { get; set; }
        public DateTime? ClosingDate { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string? CustomerCode { get; set; }
        public string? Warehouse { get; set; }
        public string? InventoryUOM { get; set; }
        public string? JournalRemarks { get; set; }
        public int? TransactionNumber { get; set; }
        public DateTime? CreationDate { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Printed { get; set; }
        public string? DistributionRule { get; set; }
        public string? Project { get; set; }
        public string? DistributionRule2 { get; set; }
        public string? DistributionRule3 { get; set; }
        public string? DistributionRule4 { get; set; }
        public string? DistributionRule5 { get; set; }
        public int? UoMEntry { get; set; }
        public DateTime? StartDate { get; set; }
        public string? ProductDescription { get; set; }
        public int? Priority { get; set; }

        /// <summary>SAP ResourceAllocationEnum.</summary>
        public string? RoutingDateCalculation { get; set; }

        /// <summary>SAP BoUpdateAllocationEnum.</summary>
        public string? UpdateAllocation { get; set; }

        /// <summary>SAP LinkedToObjectType.</summary>
        public string? LinkToObject { get; set; }
        public string? SAPPassport { get; set; }
        public int? AttachmentEntry { get; set; }
        public string? PickRemarks { get; set; }
    }

    public class ProductionOrderSLFilter : SAPB1SLFilterBase
    {
    }
}
