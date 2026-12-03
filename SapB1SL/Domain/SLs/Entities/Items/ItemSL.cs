using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Items
{
    /// <summary>
    /// SAP EntityType "Item" (recurso "Items" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: ItemPrice, ItemWarehouseInfo, ItemPreferredVendor, ItemLocalizationInfo, ItemProject,
    /// ItemDistributionRule, ItemAttributeGroups, ItemDepreciationParameter, ItemPeriodControl,
    /// ItemUnitOfMeasurement, ItemBarCode, ItemIntrastatExtension.
    /// </summary>
    public class ItemSL
    {
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? ForeignName { get; set; }
        public int? ItemsGroupCode { get; set; }
        public int? CustomsGroupCode { get; set; }
        public string? SalesVATGroup { get; set; }
        public string? BarCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? VatLiable { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PurchaseItem { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? SalesItem { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? InventoryItem { get; set; }
        public string? IncomeAccount { get; set; }
        public string? ExemptIncomeAccount { get; set; }
        public string? ExpanseAccount { get; set; }
        public string? Mainsupplier { get; set; }
        public string? SupplierCatalogNo { get; set; }
        public double? DesiredInventory { get; set; }
        public double? MinInventory { get; set; }
        public string? Picture { get; set; }
        public string? User_Text { get; set; }
        public string? SerialNum { get; set; }
        public double? CommissionPercent { get; set; }
        public double? CommissionSum { get; set; }
        public int? CommissionGroup { get; set; }

        /// <summary>SAP BoItemTreeTypes.</summary>
        public string? TreeType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? AssetItem { get; set; }
        public string? DataExportCode { get; set; }
        public int? Manufacturer { get; set; }
        public double? QuantityOnStock { get; set; }
        public double? QuantityOrderedFromVendors { get; set; }
        public double? QuantityOrderedByCustomers { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ManageSerialNumbers { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ManageBatchNumbers { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Valid { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string? ValidRemarks { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Frozen { get; set; }
        public DateTime? FrozenFrom { get; set; }
        public DateTime? FrozenTo { get; set; }
        public string? FrozenRemarks { get; set; }
        public string? SalesUnit { get; set; }
        public double? SalesItemsPerUnit { get; set; }
        public string? SalesPackagingUnit { get; set; }
        public double? SalesQtyPerPackUnit { get; set; }
        public double? SalesUnitLength { get; set; }
        public int? SalesLengthUnit { get; set; }
        public double? SalesUnitWidth { get; set; }
        public int? SalesWidthUnit { get; set; }
        public double? SalesUnitHeight { get; set; }
        public int? SalesHeightUnit { get; set; }
        public double? SalesUnitVolume { get; set; }
        public int? SalesVolumeUnit { get; set; }
        public double? SalesUnitWeight { get; set; }
        public int? SalesWeightUnit { get; set; }
        public string? PurchaseUnit { get; set; }
        public double? PurchaseItemsPerUnit { get; set; }
        public string? PurchasePackagingUnit { get; set; }
        public double? PurchaseQtyPerPackUnit { get; set; }
        public double? PurchaseUnitLength { get; set; }
        public int? PurchaseLengthUnit { get; set; }
        public double? PurchaseUnitWidth { get; set; }
        public int? PurchaseWidthUnit { get; set; }
        public double? PurchaseUnitHeight { get; set; }
        public int? PurchaseHeightUnit { get; set; }
        public double? PurchaseUnitVolume { get; set; }
        public int? PurchaseVolumeUnit { get; set; }
        public double? PurchaseUnitWeight { get; set; }
        public int? PurchaseWeightUnit { get; set; }
        public string? PurchaseVATGroup { get; set; }
        public double? SalesFactor1 { get; set; }
        public double? SalesFactor2 { get; set; }
        public double? SalesFactor3 { get; set; }
        public double? SalesFactor4 { get; set; }
        public double? PurchaseFactor1 { get; set; }
        public double? PurchaseFactor2 { get; set; }
        public double? PurchaseFactor3 { get; set; }
        public double? PurchaseFactor4 { get; set; }
        public double? MovingAveragePrice { get; set; }
        public string? ForeignRevenuesAccount { get; set; }
        public string? ECRevenuesAccount { get; set; }
        public string? ForeignExpensesAccount { get; set; }
        public string? ECExpensesAccount { get; set; }
        public double? AvgStdPrice { get; set; }
        public string? DefaultWarehouse { get; set; }
        public int? ShipType { get; set; }

        /// <summary>SAP BoGLMethods.</summary>
        public string? GLMethod { get; set; }

        /// <summary>SAP BoTaxTypes.</summary>
        public string? TaxType { get; set; }
        public double? MaxInventory { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ManageStockByWarehouse { get; set; }
        public int? PurchaseHeightUnit1 { get; set; }
        public double? PurchaseUnitHeight1 { get; set; }
        public int? PurchaseLengthUnit1 { get; set; }
        public double? PurchaseUnitLength1 { get; set; }
        public int? PurchaseWeightUnit1 { get; set; }
        public double? PurchaseUnitWeight1 { get; set; }
        public int? PurchaseWidthUnit1 { get; set; }
        public double? PurchaseUnitWidth1 { get; set; }
        public int? SalesHeightUnit1 { get; set; }
        public double? SalesUnitHeight1 { get; set; }
        public int? SalesLengthUnit1 { get; set; }
        public double? SalesUnitLength1 { get; set; }
        public int? SalesWeightUnit1 { get; set; }
        public double? SalesUnitWeight1 { get; set; }
        public int? SalesWidthUnit1 { get; set; }
        public double? SalesUnitWidth1 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ForceSelectionOfSerialNumber { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ManageSerialNumbersOnReleaseOnly { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? WTLiable { get; set; }

        /// <summary>SAP BoInventorySystem.</summary>
        public string? CostAccountingMethod { get; set; }
        public string? SWW { get; set; }
        public string? WarrantyTemplate { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IndirectTax { get; set; }
        public string? ArTaxCode { get; set; }
        public string? ApTaxCode { get; set; }
        public string? BaseUnitName { get; set; }
        public string? ItemCountryOrg { get; set; }

        /// <summary>SAP BoIssueMethod.</summary>
        public string? IssueMethod { get; set; }

        /// <summary>SAP BoManageMethod.</summary>
        public string? SRIAndBatchManageMethod { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IsPhantom { get; set; }
        public string? InventoryUOM { get; set; }

        /// <summary>SAP BoPlanningSystem.</summary>
        public string? PlanningSystem { get; set; }

        /// <summary>SAP BoProcurementMethod.</summary>
        public string? ProcurementMethod { get; set; }

        /// <summary>SAP BoMRPComponentWarehouse.</summary>
        public string? ComponentWarehouse { get; set; }
        public int? OrderIntervals { get; set; }
        public double? OrderMultiple { get; set; }
        public int? LeadTime { get; set; }
        public double? MinOrderQuantity { get; set; }

        /// <summary>SAP ItemTypeEnum.</summary>
        public string? ItemType { get; set; }

        /// <summary>SAP ItemClassEnum.</summary>
        public string? ItemClass { get; set; }
        public int? OutgoingServiceCode { get; set; }
        public int? IncomingServiceCode { get; set; }
        public int? ServiceGroup { get; set; }
        public int? NCMCode { get; set; }

        /// <summary>SAP BoMaterialTypes.</summary>
        public string? MaterialType { get; set; }
        public int? MaterialGroup { get; set; }
        public string? ProductSource { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties1 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties2 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties3 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties4 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties5 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties6 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties7 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties8 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties9 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties10 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties11 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties12 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties13 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties14 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties15 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties16 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties17 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties18 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties19 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties20 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties21 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties22 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties23 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties24 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties25 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties26 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties27 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties28 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties29 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties30 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties31 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties32 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties33 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties34 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties35 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties36 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties37 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties38 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties39 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties40 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties41 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties42 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties43 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties44 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties45 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties46 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties47 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties48 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties49 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties50 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties51 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties52 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties53 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties54 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties55 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties56 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties57 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties58 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties59 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties60 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties61 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties62 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties63 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Properties64 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? AutoCreateSerialNumbersOnRelease { get; set; }
        public int? DNFEntry { get; set; }
        public string? GTSItemSpec { get; set; }
        public string? GTSItemTaxCategory { get; set; }
        public int? FuelID { get; set; }
        public string? BeverageTableCode { get; set; }
        public string? BeverageGroupCode { get; set; }
        public int? BeverageCommercialBrandCode { get; set; }
        public int? Series { get; set; }
        public int? ToleranceDays { get; set; }

        /// <summary>SAP TypeOfAdvancedRulesEnum.</summary>
        public string? TypeOfAdvancedRules { get; set; }

        /// <summary>SAP IssuePrimarilyByEnum.</summary>
        public string? IssuePrimarilyBy { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? NoDiscounts { get; set; }
        public string? AssetClass { get; set; }
        public string? AssetGroup { get; set; }
        public string? InventoryNumber { get; set; }
        public int? Technician { get; set; }
        public int? Employee { get; set; }
        public int? Location { get; set; }

        /// <summary>SAP AssetStatusEnum.</summary>
        public string? AssetStatus { get; set; }
        public DateTime? CapitalizationDate { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? StatisticalAsset { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Cession { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DeactivateAfterUsefulLife { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ManageByQuantity { get; set; }
        public int? UoMGroupEntry { get; set; }
        public int? InventoryUoMEntry { get; set; }
        public int? DefaultSalesUoMEntry { get; set; }
        public int? DefaultPurchasingUoMEntry { get; set; }
        public string? DepreciationGroup { get; set; }
        public string? AssetSerialNumber { get; set; }
        public double? InventoryWeight { get; set; }
        public int? InventoryWeightUnit { get; set; }
        public double? InventoryWeight1 { get; set; }
        public int? InventoryWeightUnit1 { get; set; }
        public string? DefaultCountingUnit { get; set; }
        public double? CountingItemsPerUnit { get; set; }
        public int? DefaultCountingUoMEntry { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Excisable { get; set; }
        public int? ChapterID { get; set; }
        public string? ScsCode { get; set; }

        /// <summary>SAP SpecialProductTypeEnum.</summary>
        public string? SpProdType { get; set; }
        public double? ProdStdCost { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? InCostRollup { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? VirtualAssetItem { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? EnforceAssetSerialNumbers { get; set; }
        public int? AttachmentEntry { get; set; }
        public string? LinkedResource { get; set; }
        public DateTime? UpdateDate { get; set; }
        public TimeSpan? UpdateTime { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? GSTRelevnt { get; set; }
        public int? SACEntry { get; set; }

        /// <summary>SAP GSTTaxCategoryEnum.</summary>
        public string? GSTTaxCategory { get; set; }
        public int? ServiceCategoryEntry { get; set; }
        public double? CapitalGoodsOnHoldPercent { get; set; }
        public double? CapitalGoodsOnHoldLimit { get; set; }
        public double? AssessableValue { get; set; }
        public double? AssVal4WTR { get; set; }

        /// <summary>SAP SOIExcisableTypeEnum.</summary>
        public string? SOIExcisable { get; set; }
        public string? TNVED { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ImportedItem { get; set; }
        public int? PricingUnit { get; set; }
        public DateTime? CreateDate { get; set; }
        public TimeSpan? CreateTime { get; set; }
        public string? NVECode { get; set; }
        public double? CtrSealQty { get; set; }
        public int? CESTCode { get; set; }
        public string? LegalText { get; set; }
        public int? DataVersion { get; set; }
        public string? CreateQRCodeFrom { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? TraceableItem { get; set; }
        public int? CommodityClassification { get; set; }
        public double? WeightOfRecycledPlastic { get; set; }
        public string? PlasticPackageTaxCategory { get; set; }
        public string? PlasticPackageExemptionReasonForPurchase { get; set; }
        public string? PlasticPackageExemptionReasonForProduction { get; set; }

        /// <summary>SAP SAFTProductTypeEnum.</summary>
        public string? SAFTProductType { get; set; }
        public string? SAFTProductTypeEx { get; set; }
        public int? StandardItemIdentification { get; set; }
    }

    public class ItemSLFilter : SAPB1SLFilterBase
    {

    }
}
