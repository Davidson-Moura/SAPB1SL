using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.ItemGroups
{
    /// <summary>
    /// SAP EntityType "ItemGroups" (recurso "ItemGroups" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: ItemGroupsWarehouseInfo.
    /// </summary>
    public class ItemGroupsSL
    {
        public string? PriceDifferencesAccount { get; set; }
        public string? StockInflationAdjustAccount { get; set; }
        public double? MinimumOrderQuantity { get; set; }
        public int? OrderInterval { get; set; }
        public string? ExchangeRateDifferencesAccount { get; set; }
        public string? IncreasingAccount { get; set; }
        public string? StockInflationOffsetAccount { get; set; }

        /// <summary>SAP BoProcurementMethod.</summary>
        public string? ProcurementMethod { get; set; }

        /// <summary>SAP BoMRPComponentWarehouse.</summary>
        public string? ComponentWarehouse { get; set; }

        public string? PurchaseOffsetAccount { get; set; }

        /// <summary>SAP BoInventorySystem.</summary>
        public string? InventorySystem { get; set; }

        public string? WIPMaterialVarianceAccount { get; set; }

        /// <summary>SAP BoPlanningSystem.</summary>
        public string? PlanningSystem { get; set; }

        public string? PurchaseAccount { get; set; }
        public string? ReturningAccount { get; set; }
        public string? CostInflationAccount { get; set; }
        public string? ExpensesAccount { get; set; }
        public string? RevenuesAccount { get; set; }
        public string? TransfersAccount { get; set; }
        public int? LeadTime { get; set; }
        public double? OrderMultiple { get; set; }
        public string? CostInflationOffsetAccount { get; set; }
        public string? InventoryAccount { get; set; }
        public string? DecreaseGLAccount { get; set; }
        public int? Number { get; set; }
        public string? GoodsClearingAccount { get; set; }
        public string? IncreaseGLAccount { get; set; }
        public string? ForeignRevenuesAccount { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Alert { get; set; }

        public string? WIPMaterialAccount { get; set; }
        public string? ShippedGoodsAccount { get; set; }
        public string? ExemptRevenuesAccount { get; set; }
        public string? DecreasingAccount { get; set; }
        public string? VATInRevenueAccount { get; set; }
        public string? VarianceAccount { get; set; }
        public string? EUExpensesAccount { get; set; }
        public string? ForeignExpensesAccount { get; set; }
        public int? CycleCode { get; set; }
        public string? CostAccount { get; set; }
        public string? EURevenuesAccount { get; set; }
        public string? PAReturnAccount { get; set; }
        public string? GroupName { get; set; }
        public string? ExpenseClearingAct { get; set; }
        public string? PurchaseCreditAcc { get; set; }
        public string? EUPurchaseCreditAcc { get; set; }
        public string? ForeignPurchaseCreditAcc { get; set; }
        public string? SalesCreditAcc { get; set; }
        public string? SalesCreditEUAcc { get; set; }
        public string? ExemptedCredits { get; set; }
        public string? SalesCreditForeignAcc { get; set; }
        public string? ExpenseOffsetAccount { get; set; }
        public string? NegativeInventoryAdjustmentAccount { get; set; }
        public string? WHIncomingCenvatAccount { get; set; }
        public string? WHOutgoingCenvatAccount { get; set; }
        public string? StockInTransitAccount { get; set; }
        public string? WipOffsetProfitAndLossAccount { get; set; }
        public string? InventoryOffsetProfitAndLossAccount { get; set; }
        public int? ToleranceDays { get; set; }
        public int? DefaultUoMGroup { get; set; }
        public int? DefaultInventoryUoM { get; set; }
        public string? PurchaseBalanceAccount { get; set; }

        /// <summary>SAP ItemClassEnum.</summary>
        public string? ItemClass { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? RawMaterial { get; set; }
    }

    public class ItemGroupsSLFilter : SAPB1SLFilterBase
    {
    }
}
