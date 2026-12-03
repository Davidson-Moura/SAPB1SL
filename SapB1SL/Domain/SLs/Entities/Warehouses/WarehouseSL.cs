using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Warehouses
{
    /// <summary>
    /// SAP EntityType "Warehouse" (recurso "Warehouses" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class WarehouseSL
    {
        public string? Street { get; set; }
        public string? StockInflationOffsetAccount { get; set; }
        public string? ZipCode { get; set; }
        public string? DecreasingAccount { get; set; }
        public string? PurchaseAccount { get; set; }
        public string? EURevenuesAccount { get; set; }
        public string? ReturningAccount { get; set; }
        public string? ShippedGoodsAccount { get; set; }
        public string? StockInflationAdjustAccount { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? AllowUseTax { get; set; }
        public string? CostInflationAccount { get; set; }
        public string? ForeignExpensesAccount { get; set; }
        public string? EUExpensesAccount { get; set; }
        public string? CostInflationOffsetAccount { get; set; }
        public string? ExpensesClearingAccount { get; set; }
        public string? PurchaseReturningAccount { get; set; }
        public string? VATInRevenueAccount { get; set; }
        public string? FederalTaxID { get; set; }
        public int? Location { get; set; }
        public string? Block { get; set; }
        public string? ExpenseAccount { get; set; }
        public string? DecreaseGLAccount { get; set; }
        public string? RevenuesAccount { get; set; }
        public string? TaxGroup { get; set; }
        public string? ExemptRevenuesAccount { get; set; }
        public string? PurchaseOffsetAccount { get; set; }
        public string? CostOfGoodsSold { get; set; }
        public string? WarehouseCode { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? PriceDifferencesAccount { get; set; }
        public string? VarianceAccount { get; set; }
        public string? Country { get; set; }
        public string? IncreaseGLAccount { get; set; }
        public string? ExchangeRateDifferencesAccount { get; set; }
        public string? WIPMaterialAccount { get; set; }
        public string? WarehouseName { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DropShip { get; set; }
        public string? WIPMaterialVarianceAccount { get; set; }
        public string? TransfersAcc { get; set; }
        public int? InternalKey { get; set; }
        public string? ForeignRevenuesAcc { get; set; }
        public string? BuildingFloorRoom { get; set; }
        public string? County { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Nettable { get; set; }
        public string? IncreasingAcc { get; set; }
        public string? ExpenseOffsetingAct { get; set; }
        public string? GoodsClearingAcc { get; set; }
        public string? StockAccount { get; set; }
        public int? BusinessPlaceID { get; set; }
        public string? PurchaseCreditAcc { get; set; }
        public string? EUPurchaseCreditAcc { get; set; }
        public string? ForeignPurchaseCreditAcc { get; set; }
        public string? SalesCreditAcc { get; set; }
        public string? SalesCreditEUAcc { get; set; }
        public string? ExemptedCredits { get; set; }
        public string? SalesCreditForeignAcc { get; set; }
        public string? NegativeInventoryAdjustmentAccount { get; set; }
        public string? WHShipToName { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Excisable { get; set; }
        public string? WHIncomingCenvatAccount { get; set; }
        public string? WHOutgoingCenvatAccount { get; set; }
        public string? StockInTransitAccount { get; set; }
        public string? WipOffsetProfitAndLossAccount { get; set; }
        public string? InventoryOffsetProfitAndLossAccount { get; set; }
        public string? AddressType { get; set; }
        public string? StreetNo { get; set; }
        public int? Storekeeper { get; set; }
        public string? Shipper { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ManageSerialAndBatchNumbers { get; set; }
        public string? GlobalLocationNumber { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? EnableBinLocations { get; set; }
        public string? BinLocCodeSeparator { get; set; }
        public int? DefaultBin { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DefaultBinEnforced { get; set; }

        /// <summary>SAP BoDocWhsAutoIssueMethod.</summary>
        public string? AutoAllocOnIssue { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? EnableReceivingBinLocations { get; set; }

        /// <summary>SAP ReceivingBinLocationsMethodEnum.</summary>
        public string? ReceivingBinLocationsBy { get; set; }
        public string? PurchaseBalanceAccount { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Inactive { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? RestrictReceiptToEmptyBinLocation { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ReceiveUpToMaxQuantity { get; set; }

        /// <summary>SAP AutoAllocOnReceiptMethodEnum.</summary>
        public string? AutoAllocOnReceipt { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ReceiveUpToMaxWeight { get; set; }

        /// <summary>SAP ReceivingUpToMethodEnum.</summary>
        public string? ReceiveUpToMethod { get; set; }
        public string? LegalText { get; set; }
        public string? AddressName2 { get; set; }
        public string? AddressName3 { get; set; }
    }
    public class WarehouseSLFilter : SAPB1SLFilterBase
    {

    }
}
