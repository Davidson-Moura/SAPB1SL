using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Documents
{
    /// <summary>
    /// SAP EntityType "Document" — entidade genérica por trás de todos os recursos de documento de
    /// venda/compra/estoque (Invoices, Orders, PurchaseInvoices, PurchaseOrders, DownPayments,
    /// PurchaseDownPayments, CreditNotes, DeliveryNotes, Returns, Quotations, Drafts,
    /// PurchaseCreditNotes, PurchaseDeliveryNotes, PurchaseReturns, PurchaseQuotations,
    /// CorrectionInvoice(Reversal), CorrectionPurchaseInvoice(Reversal), InventoryGenEntries/Exits,
    /// PurchaseRequests, ReturnRequest, GoodsReturnRequest, SelfInvoices, SelfCreditMemos,
    /// InventoryTransferRequests, SalesTaxInvoices, PurchaseTaxInvoices — o schema é o mesmo, só o
    /// endpoint muda). Fidelidade total às propriedades escalares reais do metadata (SAP B1 Service
    /// Layer), exceto UDFs específicos de instalação (campos "U_*") — esses são particulares de cada
    /// tenant SAP e não fazem parte do schema genérico da lib.
    ///
    /// Não modeladas ainda (deliberado, não é omissão silenciosa): as sub-coleções/complex types
    /// avançados — Document_ApprovalRequests, EWayBillDetails, EDeliveryInfo, ElectronicProtocols,
    /// DocumentAdditionalExpenses, DocumentDistributedExpenses, WithholdingTaxDataWTXCollection,
    /// WithholdingTaxDataCollection, DocumentPackages, DocumentSpecialLines, DocumentInstallments,
    /// DownPaymentsToDraw, TaxExtension, AddressExtension, DocumentReferences,
    /// DocumentAdditionalIntrastatExpenses. Extensão sob demanda.
    /// </summary>
    public class DocumentSL
    {
        public int? DocEntry { get; set; }
        public int? DocNum { get; set; }

        /// <summary>SLDocumentType.Items/Service.</summary>
        public string? DocType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? HandWritten { get; set; }

        /// <summary>SAP PrintStatusEnum.</summary>
        public string? Printed { get; set; }

        public DateTime? DocDate { get; set; }
        public DateTime? DocDueDate { get; set; }
        public string? CardCode { get; set; }
        public string? CardName { get; set; }
        public string? Address { get; set; }
        public string? NumAtCard { get; set; }
        public double? DocTotal { get; set; }
        public int? AttachmentEntry { get; set; }
        public string? DocCurrency { get; set; }
        public double? DocRate { get; set; }
        public string? Reference1 { get; set; }
        public string? Reference2 { get; set; }
        public string? Comments { get; set; }
        public string? JournalMemo { get; set; }
        public int? PaymentGroupCode { get; set; }
        public TimeSpan? DocTime { get; set; }
        public int? SalesPersonCode { get; set; }
        public int? TransportationCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Confirmed { get; set; }

        public int? ImportFileNum { get; set; }

        /// <summary>SAP BoDocSummaryTypes.</summary>
        public string? SummeryType { get; set; }

        public int? ContactPersonCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ShowSCN { get; set; }

        public int? Series { get; set; }
        public DateTime? TaxDate { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PartialSupply { get; set; }

        /// <summary>SLDocumentObjectType.* — identifica de qual recurso (Invoices, Orders, ...) este documento é.</summary>
        public string? DocObjectCode { get; set; }

        public string? ShipToCode { get; set; }
        public string? Indicator { get; set; }
        public string? FederalTaxID { get; set; }
        public double? DiscountPercent { get; set; }
        public string? PaymentReference { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int? FinancialPeriod { get; set; }
        public int? UserSign { get; set; }
        public int? TransNum { get; set; }
        public double? VatSum { get; set; }
        public double? VatSumSys { get; set; }
        public double? VatSumFc { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? NetProcedure { get; set; }

        public double? DocTotalFc { get; set; }
        public double? DocTotalSys { get; set; }
        public int? Form1099 { get; set; }
        public string? Box1099 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? RevisionPo { get; set; }

        public DateTime? RequriedDate { get; set; }
        public DateTime? CancelDate { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? BlockDunning { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Submitted { get; set; }

        public int? Segment { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PickStatus { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Pick { get; set; }

        public string? PaymentMethod { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PaymentBlock { get; set; }

        public int? PaymentBlockEntry { get; set; }
        public string? CentralBankIndicator { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? MaximumCashDiscount { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Reserve { get; set; }

        /// <summary>Código do projeto (Projects.Code).</summary>
        public string? Project { get; set; }

        public DateTime? ExemptionValidityDateFrom { get; set; }
        public DateTime? ExemptionValidityDateTo { get; set; }

        /// <summary>SAP BoDocWhsUpdateTypes.</summary>
        public string? WareHouseUpdateType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Rounding { get; set; }

        public string? ExternalCorrectedDocNum { get; set; }
        public int? InternalCorrectedDocNum { get; set; }
        public int? NextCorrectingDocument { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DeferredTax { get; set; }

        public string? TaxExemptionLetterNum { get; set; }
        public double? WTApplied { get; set; }
        public double? WTAppliedFC { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? BillOfExchangeReserved { get; set; }

        public string? AgentCode { get; set; }
        public double? WTAppliedSC { get; set; }
        public double? TotalEqualizationTax { get; set; }
        public double? TotalEqualizationTaxFC { get; set; }
        public double? TotalEqualizationTaxSC { get; set; }
        public int? NumberOfInstallments { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ApplyTaxOnFirstInstallment { get; set; }

        /// <summary>SAP BoTaxOnInstallmentsTypeEnum.</summary>
        public string? TaxOnInstallments { get; set; }

        public double? WTNonSubjectAmount { get; set; }
        public double? WTNonSubjectAmountSC { get; set; }
        public double? WTNonSubjectAmountFC { get; set; }
        public double? WTExemptedAmount { get; set; }
        public double? WTExemptedAmountSC { get; set; }
        public double? WTExemptedAmountFC { get; set; }
        public double? BaseAmount { get; set; }
        public double? BaseAmountSC { get; set; }
        public double? BaseAmountFC { get; set; }
        public double? WTAmount { get; set; }
        public double? WTAmountSC { get; set; }
        public double? WTAmountFC { get; set; }
        public DateTime? VatDate { get; set; }
        public int? DocumentsOwner { get; set; }
        public string? FolioPrefixString { get; set; }
        public int? FolioNumber { get; set; }

        /// <summary>SAP BoDocumentSubType.</summary>
        public string? DocumentSubType { get; set; }

        public string? BPChannelCode { get; set; }
        public int? BPChannelContact { get; set; }
        public string? Address2 { get; set; }

        /// <summary>SLDocumentStatus.bost_*.</summary>
        public string? DocumentStatus { get; set; }

        public string? PeriodIndicator { get; set; }
        public string? PayToCode { get; set; }
        public string? ManualNumber { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? UseShpdGoodsAct { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IsPayToBank { get; set; }

        public string? PayToBankCountry { get; set; }
        public string? PayToBankCode { get; set; }
        public string? PayToBankAccountNo { get; set; }
        public string? PayToBankBranch { get; set; }
        public int? BPL_IDAssignedToInvoice { get; set; }
        public double? DownPayment { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ReserveInvoice { get; set; }

        public int? LanguageCode { get; set; }
        public string? TrackingNumber { get; set; }
        public string? PickRemark { get; set; }
        public DateTime? ClosingDate { get; set; }
        public int? SequenceCode { get; set; }
        public int? SequenceSerial { get; set; }
        public string? SeriesString { get; set; }
        public string? SubSeriesString { get; set; }
        public string? SequenceModel { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? UseCorrectionVATGroup { get; set; }

        public double? TotalDiscount { get; set; }
        public double? DownPaymentAmount { get; set; }
        public double? DownPaymentPercentage { get; set; }

        /// <summary>SAP DownPaymentTypeEnum.</summary>
        public string? DownPaymentType { get; set; }

        public double? DownPaymentAmountSC { get; set; }
        public double? DownPaymentAmountFC { get; set; }
        public double? VatPercent { get; set; }
        public double? ServiceGrossProfitPercent { get; set; }
        public string? OpeningRemarks { get; set; }
        public string? ClosingRemarks { get; set; }
        public double? RoundingDiffAmount { get; set; }
        public double? RoundingDiffAmountFC { get; set; }
        public double? RoundingDiffAmountSC { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Cancelled { get; set; }

        public string? SignatureInputMessage { get; set; }
        public string? SignatureDigest { get; set; }
        public string? CertificationNumber { get; set; }
        public int? PrivateKeyVersion { get; set; }
        public string? ControlAccount { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? InsuranceOperation347 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ArchiveNonremovableSalesQuotation { get; set; }

        public int? GTSChecker { get; set; }
        public int? GTSPayee { get; set; }
        public int? ExtraMonth { get; set; }
        public int? ExtraDays { get; set; }
        public int? CashDiscountDateOffset { get; set; }

        /// <summary>SAP BoPayTermDueTypes.</summary>
        public string? StartFrom { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? NTSApproved { get; set; }

        public int? ETaxWebSite { get; set; }
        public string? ETaxNumber { get; set; }
        public string? NTSApprovedNumber { get; set; }

        /// <summary>SAP EDocGenerationTypeEnum.</summary>
        public string? EDocGenerationType { get; set; }

        public int? EDocSeries { get; set; }
        public string? EDocNum { get; set; }
        public int? EDocExportFormat { get; set; }

        /// <summary>SAP EDocStatusEnum.</summary>
        public string? EDocStatus { get; set; }

        public string? EDocErrorCode { get; set; }
        public string? EDocErrorMessage { get; set; }

        /// <summary>SAP BoSoStatus.</summary>
        public string? DownPaymentStatus { get; set; }

        public int? GroupSeries { get; set; }
        public int? GroupNumber { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? GroupHandWritten { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ReopenOriginalDocument { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ReopenManuallyClosedOrCanceledDocument { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CreateOnlineQuotation { get; set; }

        public string? POSEquipmentNumber { get; set; }
        public string? POSManufacturerSerialNumber { get; set; }
        public int? POSCashierNumber { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ApplyCurrentVATRatesForDownPaymentsToDraw { get; set; }

        /// <summary>SAP ClosingOptionEnum.</summary>
        public string? ClosingOption { get; set; }

        public DateTime? SpecifiedClosingDate { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? OpenForLandedCosts { get; set; }

        /// <summary>SLDocumentAuthorizationStatusEnum.das*.</summary>
        public string? AuthorizationStatus { get; set; }

        public double? TotalDiscountFC { get; set; }
        public double? TotalDiscountSC { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? RelevantToGTS { get; set; }

        public string? BPLName { get; set; }
        public string? VATRegNum { get; set; }
        public int? AnnualInvoiceDeclarationReference { get; set; }
        public string? Supplier { get; set; }
        public int? Releaser { get; set; }
        public int? Receiver { get; set; }
        public int? BlanketAgreementNumber { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IsAlteration { get; set; }

        /// <summary>SAP CancelStatusEnum.</summary>
        public string? CancelStatus { get; set; }

        public int? DraftKey { get; set; }
        public DateTime? AssetValueDate { get; set; }
        public string? Requester { get; set; }
        public string? RequesterName { get; set; }
        public int? RequesterBranch { get; set; }
        public int? RequesterDepartment { get; set; }
        public string? RequesterEmail { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? SendNotification { get; set; }

        public int? ReqType { get; set; }
        public string? ReqCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? InvoicePayment { get; set; }

        /// <summary>SAP DocumentDeliveryTypeEnum.</summary>
        public string? DocumentDelivery { get; set; }

        public string? AuthorizationCode { get; set; }
        public DateTime? StartDeliveryDate { get; set; }
        public TimeSpan? StartDeliveryTime { get; set; }
        public DateTime? EndDeliveryDate { get; set; }
        public TimeSpan? EndDeliveryTime { get; set; }
        public string? VehiclePlate { get; set; }
        public string? ATDocumentType { get; set; }

        /// <summary>SAP ElecCommStatusEnum.</summary>
        public string? ElecCommStatus { get; set; }

        public string? ElecCommMessage { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ReuseDocumentNum { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ReuseNotaFiscalNum { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PrintSEPADirect { get; set; }

        public string? FiscalDocNum { get; set; }
        public int? POSDailySummaryNo { get; set; }
        public int? POSReceiptNo { get; set; }
        public string? PointOfIssueCode { get; set; }

        /// <summary>SAP FolioLetterEnum.</summary>
        public string? Letter { get; set; }

        public int? FolioNumberFrom { get; set; }
        public int? FolioNumberTo { get; set; }

        /// <summary>SAP BoInterimDocTypes.</summary>
        public string? InterimType { get; set; }

        public int? RelatedType { get; set; }
        public int? RelatedEntry { get; set; }
        public string? SAPPassport { get; set; }
        public string? DocumentTaxID { get; set; }
        public DateTime? DateOfReportingControlStatementVAT { get; set; }
        public string? ReportingSectionControlStatementVAT { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ExcludeFromTaxReportControlStatementVAT { get; set; }

        public int? POS_CashRegister { get; set; }
        public TimeSpan? UpdateTime { get; set; }
        public string? CreateQRCodeFrom { get; set; }

        /// <summary>SAP PriceModeDocumentEnum.</summary>
        public string? PriceMode { get; set; }

        public int? PriceListNum { get; set; }
        public string? DownPaymentTrasactionID { get; set; }
        public string? OriginalRefNo { get; set; }
        public DateTime? OriginalRefDate { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Revision { get; set; }

        /// <summary>SAP GSTTransactionTypeEnum.</summary>
        public string? GSTTransactionType { get; set; }

        public string? OriginalCreditOrDebitNo { get; set; }
        public DateTime? OriginalCreditOrDebitDate { get; set; }
        public string? ECommerceOperator { get; set; }
        public string? ECommerceGSTIN { get; set; }
        public string? TaxInvoiceNo { get; set; }
        public DateTime? TaxInvoiceDate { get; set; }
        public string? ShipFrom { get; set; }

        /// <summary>SAP CommissionTradeTypeEnum.</summary>
        public string? CommissionTrade { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CommissionTradeReturn { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? UseBillToAddrToDetermineTax { get; set; }

        public int? IssuingReason { get; set; }
        public int? Cig { get; set; }
        public int? Cup { get; set; }

        /// <summary>SAP EDocTypeEnum.</summary>
        public string? EDocType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? FCEAsPaymentMeans { get; set; }

        public double? PaidToDate { get; set; }
        public double? PaidToDateFC { get; set; }
        public double? PaidToDateSys { get; set; }
        public string? FatherCard { get; set; }

        /// <summary>SAP BoFatherCardTypes.</summary>
        public string? FatherType { get; set; }

        public string? ShipState { get; set; }
        public string? ShipPlace { get; set; }
        public string? CustOffice { get; set; }
        public string? FCI { get; set; }
        public string? AddLegIn { get; set; }
        public int? LegTextF { get; set; }
        public string? DANFELgTxt { get; set; }
        public int? DataVersion { get; set; }
        public int? LastPageFolioNumber { get; set; }

        /// <summary>SLDocumentStatus.bost_*.</summary>
        public string? InventoryStatus { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PlasticPackagingTaxRelevant { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? NotRelevantForMonthlyInvoice { get; set; }

        /// <summary>SAP BoPayTermDueTypes.</summary>
        public string? EndAt { get; set; }

        public string? ShipToCodeForReturn { get; set; }
        public string? AddressForReturn { get; set; }

        public List<DocumentLineSL>? DocumentLines { get; set; }
    }

    /// <summary>
    /// SAP ComplexType "DocumentLine" — linha de um DocumentSL. Fidelidade total às propriedades
    /// escalares reais, exceto UDFs de instalação ("U_B1SYS_*"). As sub-coleções avançadas
    /// (LineTaxJurisdictions, GeneratedAssets, EBooksDetails, DocLinePickLists,
    /// DocumentLineAdditionalExpenses, WithholdingTaxLines, SerialNumbers, BatchNumbers,
    /// DocumentLinesBinAllocations, ExportProcesses, CCDNumbers, ImportProcesses) não estão
    /// modeladas ainda — extensão sob demanda.
    /// </summary>
    public class DocumentLineSL
    {
        public int? LineNum { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemDescription { get; set; }
        public double? Quantity { get; set; }
        public DateTime? ShipDate { get; set; }
        public double? Price { get; set; }
        public double? PriceAfterVAT { get; set; }
        public string? Currency { get; set; }
        public double? Rate { get; set; }
        public double? DiscountPercent { get; set; }
        public string? VendorNum { get; set; }
        public string? SerialNum { get; set; }
        public string? WarehouseCode { get; set; }
        public int? SalesPersonCode { get; set; }
        public double? CommisionPercent { get; set; }

        /// <summary>SAP BoItemTreeTypes.</summary>
        public string? TreeType { get; set; }

        /// <summary>Conta contábil — relevante para linhas de serviço (SLDocumentType.Service).</summary>
        public string? AccountCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? UseBaseUnits { get; set; }

        public string? SupplierCatNum { get; set; }

        /// <summary>Código da regra de rateio (DistributionRules.FactorCode) para o Dimension 1.</summary>
        public string? CostingCode { get; set; }

        /// <summary>Código do projeto (Projects.Code).</summary>
        public string? ProjectCode { get; set; }

        public string? BarCode { get; set; }
        public string? VatGroup { get; set; }
        public double? Height1 { get; set; }
        public int? Hight1Unit { get; set; }
        public double? Height2 { get; set; }
        public int? Height2Unit { get; set; }
        public double? Lengh1 { get; set; }
        public int? Lengh1Unit { get; set; }
        public double? Lengh2 { get; set; }
        public int? Lengh2Unit { get; set; }
        public double? Weight1 { get; set; }
        public int? Weight1Unit { get; set; }
        public double? Weight2 { get; set; }
        public int? Weight2Unit { get; set; }
        public double? Factor1 { get; set; }
        public double? Factor2 { get; set; }
        public double? Factor3 { get; set; }
        public double? Factor4 { get; set; }

        /// <summary>Tipo do documento de origem, no fluxo de "copiar de" (ex.: Order -> Invoice).</summary>
        public int? BaseType { get; set; }
        public int? BaseEntry { get; set; }
        public int? BaseLine { get; set; }

        public double? Volume { get; set; }
        public int? VolumeUnit { get; set; }
        public double? Width1 { get; set; }
        public int? Width1Unit { get; set; }
        public double? Width2 { get; set; }
        public int? Width2Unit { get; set; }
        public string? Address { get; set; }
        public string? TaxCode { get; set; }

        /// <summary>SAP BoTaxTypes.</summary>
        public string? TaxType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? TaxLiable { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PickStatus { get; set; }

        public double? PickQuantity { get; set; }
        public int? PickListIdNumber { get; set; }
        public string? OriginalItem { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? BackOrder { get; set; }

        public string? FreeText { get; set; }
        public int? ShippingMethod { get; set; }
        public int? POTargetNum { get; set; }
        public string? POTargetEntry { get; set; }
        public int? POTargetRowNum { get; set; }

        /// <summary>SAP BoCorInvItemStatus.</summary>
        public string? CorrectionInvoiceItem { get; set; }

        public double? CorrInvAmountToStock { get; set; }
        public double? CorrInvAmountToDiffAcct { get; set; }
        public double? AppliedTax { get; set; }
        public double? AppliedTaxFC { get; set; }
        public double? AppliedTaxSC { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? WTLiable { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DeferredTax { get; set; }

        public double? EqualizationTaxPercent { get; set; }
        public double? TotalEqualizationTax { get; set; }
        public double? TotalEqualizationTaxFC { get; set; }
        public double? TotalEqualizationTaxSC { get; set; }
        public double? NetTaxAmount { get; set; }
        public double? NetTaxAmountFC { get; set; }
        public double? NetTaxAmountSC { get; set; }
        public string? MeasureUnit { get; set; }
        public double? UnitsOfMeasurment { get; set; }
        public double? LineTotal { get; set; }
        public double? TaxPercentagePerRow { get; set; }
        public double? TaxTotal { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ConsumerSalesForecast { get; set; }

        public double? ExciseAmount { get; set; }
        public double? TaxPerUnit { get; set; }
        public double? TotalInclTax { get; set; }
        public string? CountryOrg { get; set; }
        public string? SWW { get; set; }

        /// <summary>SAP BoTransactionTypeEnum.</summary>
        public string? TransactionType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DistributeExpense { get; set; }

        public double? RowTotalFC { get; set; }
        public double? RowTotalSC { get; set; }
        public double? LastBuyInmPrice { get; set; }
        public double? LastBuyDistributeSumFc { get; set; }
        public double? LastBuyDistributeSumSc { get; set; }
        public double? LastBuyDistributeSum { get; set; }
        public double? StockDistributesumForeign { get; set; }
        public double? StockDistributesumSystem { get; set; }
        public double? StockDistributesum { get; set; }
        public double? StockInmPrice { get; set; }

        /// <summary>SAP BoDocumentLinePickStatus.</summary>
        public string? PickStatusEx { get; set; }

        public double? TaxBeforeDPM { get; set; }
        public double? TaxBeforeDPMFC { get; set; }
        public double? TaxBeforeDPMSC { get; set; }
        public string? CFOPCode { get; set; }
        public string? CSTCode { get; set; }
        public int? Usage { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? TaxOnly { get; set; }

        public int? VisualOrder { get; set; }
        public double? BaseOpenQuantity { get; set; }
        public double? UnitPrice { get; set; }

        /// <summary>SLDocumentStatus.bost_*.</summary>
        public string? LineStatus { get; set; }

        public double? PackageQuantity { get; set; }
        public string? Text { get; set; }

        /// <summary>SAP BoDocLineType.</summary>
        public string? LineType { get; set; }

        public string? COGSCostingCode { get; set; }
        public string? COGSAccountCode { get; set; }
        public string? ChangeAssemlyBoMWarehouse { get; set; }
        public double? GrossBuyPrice { get; set; }
        public int? GrossBase { get; set; }
        public double? GrossProfitTotalBasePrice { get; set; }
        public string? CostingCode2 { get; set; }
        public string? CostingCode3 { get; set; }
        public string? CostingCode4 { get; set; }
        public string? CostingCode5 { get; set; }
        public string? ItemDetails { get; set; }
        public int? LocationCode { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }
        public double? RemainingOpenQuantity { get; set; }
        public double? OpenAmount { get; set; }
        public double? OpenAmountFC { get; set; }
        public double? OpenAmountSC { get; set; }
        public string? ExLineNo { get; set; }
        public DateTime? RequiredDate { get; set; }
        public double? RequiredQuantity { get; set; }
        public string? COGSCostingCode2 { get; set; }
        public string? COGSCostingCode3 { get; set; }
        public string? COGSCostingCode4 { get; set; }
        public string? COGSCostingCode5 { get; set; }
        public string? CSTforIPI { get; set; }
        public string? CSTforPIS { get; set; }
        public string? CSTforCOFINS { get; set; }
        public string? CreditOriginCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? WithoutInventoryMovement { get; set; }

        public int? AgreementNo { get; set; }
        public int? AgreementRowNumber { get; set; }
        public int? ActualBaseEntry { get; set; }
        public int? ActualBaseLine { get; set; }
        public int? DocEntry { get; set; }
        public double? Surpluses { get; set; }
        public double? DefectAndBreakup { get; set; }
        public double? Shortages { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ConsiderQuantity { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PartialRetirement { get; set; }

        public double? RetirementQuantity { get; set; }
        public double? RetirementAPC { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ThirdParty { get; set; }

        public string? PoNum { get; set; }
        public int? PoItmNum { get; set; }
        public string? ExpenseType { get; set; }
        public string? ReceiptNumber { get; set; }

        /// <summary>SAP BoExpenseOperationTypeEnum.</summary>
        public string? ExpenseOperationType { get; set; }

        public string? FederalTaxID { get; set; }
        public double? GrossProfit { get; set; }
        public double? GrossProfitFC { get; set; }
        public double? GrossProfitSC { get; set; }

        /// <summary>SAP DocumentPriceSourceEnum.</summary>
        public string? PriceSource { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? EnableReturnCost { get; set; }

        public double? ReturnCost { get; set; }
        public string? LineVendor { get; set; }
        public int? ReturnAction { get; set; }
        public int? ReturnReason { get; set; }
        public int? StgSeqNum { get; set; }
        public int? StgEntry { get; set; }
        public string? StgDesc { get; set; }
        public int? UoMEntry { get; set; }
        public string? UoMCode { get; set; }
        public double? InventoryQuantity { get; set; }
        public double? RemainingOpenInventoryQuantity { get; set; }
        public int? ParentLineNum { get; set; }
        public int? Incoterms { get; set; }
        public int? TransportMode { get; set; }
        public int? NatureOfTransaction { get; set; }
        public string? DestinationCountryForImport { get; set; }
        public int? DestinationRegionForImport { get; set; }
        public string? OriginCountryForExport { get; set; }
        public int? OriginRegionForExport { get; set; }

        /// <summary>SAP BoDocItemType.</summary>
        public string? ItemType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ChangeInventoryQuantityIndependently { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? FreeOfChargeBP { get; set; }

        public int? SACEntry { get; set; }
        public int? HSNEntry { get; set; }
        public double? GrossPrice { get; set; }
        public double? GrossTotal { get; set; }
        public double? GrossTotalFC { get; set; }
        public double? GrossTotalSC { get; set; }
        public int? NCMCode { get; set; }
        public string? NVECode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IndEscala { get; set; }

        public double? CtrSealQty { get; set; }
        public string? CNJPMan { get; set; }
        public int? CESTCode { get; set; }
        public string? UFFiscalBenefitCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ReverseCharge { get; set; }

        public string? ShipToCode { get; set; }
        public string? ShipToDescription { get; set; }
        public string? ShipFromCode { get; set; }
        public string? ShipFromDescription { get; set; }
        public int? OwnerCode { get; set; }
        public double? ExternalCalcTaxRate { get; set; }
        public double? ExternalCalcTaxAmount { get; set; }
        public double? ExternalCalcTaxAmountFC { get; set; }
        public double? ExternalCalcTaxAmountSC { get; set; }
        public int? StandardItemIdentification { get; set; }
        public int? CommodityClassification { get; set; }
        public double? WeightOfRecycledPlastic { get; set; }
        public string? PlasticPackageExemptionReason { get; set; }
        public string? LegalText { get; set; }
        public int? Cig { get; set; }
        public int? Cup { get; set; }
        public double? OperatingProfit { get; set; }
        public double? OperatingProfitFC { get; set; }
        public double? OperatingProfitSC { get; set; }
        public double? NetIncome { get; set; }
        public double? NetIncomeFC { get; set; }
        public double? NetIncomeSC { get; set; }
        public string? CSTforIBS { get; set; }
        public string? CSTforCBS { get; set; }
        public string? CSTforIS { get; set; }
        public int? UnencumberedReason { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CUSplit { get; set; }

        public int? ListNum { get; set; }
        public string? RecognizedTaxCode { get; set; }
    }

    public class DocumentSLFilter : SAPB1SLFilterBase
    {
        public string? CardCode { get; set; }
        public string? DocumentStatus { get; set; }
    }
}
