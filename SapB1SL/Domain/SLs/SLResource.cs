namespace SapB1SL.Domain.SLs
{
    public static class SLResource
    {
        public const string Batch = "$batch";
        public const string SQLQueries = "SQLQueries";

        // Todos os recursos abaixo (até PurchaseTaxInvoices) usam o EntityType "SAPB1.Document" —
        // mesmo schema (DocumentSL/DocumentLineSL), só o endpoint muda.
        public const string Invoices = "Invoices";
        public const string Orders = "Orders";
        public const string PurchaseInvoices = "PurchaseInvoices";
        public const string PurchaseOrders = "PurchaseOrders";
        public const string DownPayments = "DownPayments";
        public const string PurchaseDownPayments = "PurchaseDownPayments";
        public const string CreditNotes = "CreditNotes";
        public const string DeliveryNotes = "DeliveryNotes";
        public const string Returns = "Returns";
        public const string Quotations = "Quotations";
        public const string Drafts = "Drafts";
        public const string PurchaseCreditNotes = "PurchaseCreditNotes";
        public const string PurchaseDeliveryNotes = "PurchaseDeliveryNotes";
        public const string PurchaseReturns = "PurchaseReturns";
        public const string PurchaseQuotations = "PurchaseQuotations";
        public const string CorrectionInvoice = "CorrectionInvoice";
        public const string CorrectionInvoiceReversal = "CorrectionInvoiceReversal";
        public const string CorrectionPurchaseInvoice = "CorrectionPurchaseInvoice";
        public const string CorrectionPurchaseInvoiceReversal = "CorrectionPurchaseInvoiceReversal";
        public const string InventoryGenEntries = "InventoryGenEntries";
        public const string InventoryGenExits = "InventoryGenExits";
        public const string PurchaseRequests = "PurchaseRequests";
        public const string ReturnRequest = "ReturnRequest";
        public const string GoodsReturnRequest = "GoodsReturnRequest";
        public const string SelfInvoices = "SelfInvoices";
        public const string SelfCreditMemos = "SelfCreditMemos";

        // Mesma família de documentos comerciais, mas com EntityType próprio (não "Document"):
        // SalesTaxInvoiceSL/PurchaseTaxInvoiceSL/StockTransferSL (Entities/SalesTaxInvoices,
        // Entities/PurchaseTaxInvoices, Entities/StockTransfers).
        public const string SalesTaxInvoices = "SalesTaxInvoices";
        public const string PurchaseTaxInvoices = "PurchaseTaxInvoices";
        public const string StockTransfers = "StockTransfers";
        public const string StockTransferDrafts = "StockTransferDrafts";
        public const string InventoryTransferRequests = "InventoryTransferRequests";

        public const string Projects = "Projects";
        public const string Dimensions = "Dimensions";
        public const string DistributionRules = "DistributionRules";
        public const string ChartOfAccounts = "ChartOfAccounts";

        // Todos os recursos abaixo têm classe de entidade dedicada em Domain/SLs/Entities/<Resource>
        // (uma pasta por recurso, nome igual à constante), gerada a partir do metadata.xml real.
        public const string AccountSegmentationCategories = "AccountSegmentationCategories";
        public const string AccountSegmentations = "AccountSegmentations";
        public const string ActivityLocations = "ActivityLocations";
        public const string ActivityStatuses = "ActivityStatuses";
        public const string ActivityTypes = "ActivityTypes";
        public const string AdditionalExpenses = "AdditionalExpenses";
        public const string AlternateCatNum = "AlternateCatNum";
        public const string Attachments2 = "Attachments2";
        public const string BPFiscalRegistryID = "BPFiscalRegistryID";
        public const string BPPriorities = "BPPriorities";
        public const string BankPages = "BankPages";
        public const string Banks = "Banks";
        public const string BillOfExchangeTransactions = "BillOfExchangeTransactions";
        public const string BudgetDistributions = "BudgetDistributions";
        public const string BudgetScenarios = "BudgetScenarios";
        public const string Budgets = "Budgets";
        public const string BusinessPartnerGroups = "BusinessPartnerGroups";
        public const string BusinessPartners = "BusinessPartners";
        public const string BusinessPlaces = "BusinessPlaces";
        public const string ChecksforPayment = "ChecksforPayment";
        public const string ChooseFromList = "ChooseFromList";
        public const string ClosingDateProcedure = "ClosingDateProcedure";
        public const string CommissionGroups = "CommissionGroups";
        public const string Contacts = "Contacts";
        public const string ContractTemplates = "ContractTemplates";
        public const string Counties = "Counties";
        public const string CreditCardPayments = "CreditCardPayments";
        public const string CreditCards = "CreditCards";
        public const string CreditPaymentMethods = "CreditPaymentMethods";
        public const string Currencies = "Currencies";
        public const string CustomerEquipmentCards = "CustomerEquipmentCards";
        public const string CustomsGroups = "CustomsGroups";
        public const string DeductionTaxGroups = "DeductionTaxGroups";
        public const string DeductionTaxHierarchies = "DeductionTaxHierarchies";
        public const string DunningLetters = "DunningLetters";
        public const string DynamicSystemStrings = "DynamicSystemStrings";
        public const string EmployeesInfo = "EmployeesInfo";
        public const string FactoringIndicators = "FactoringIndicators";
        public const string FormattedSearches = "FormattedSearches";
        public const string Forms1099 = "Forms1099";
        public const string HouseBankAccounts = "HouseBankAccounts";

        // IncomingPayments, PaymentDrafts e VendorPayments compartilham o EntityType "Payment"
        // (PaymentSL, Entities/Payments).
        public const string IncomingPayments = "IncomingPayments";
        public const string PaymentDrafts = "PaymentDrafts";
        public const string VendorPayments = "VendorPayments";

        public const string Industries = "Industries";
        public const string InventoryCycles = "InventoryCycles";
        public const string ItemGroups = "ItemGroups";
        public const string ItemProperties = "ItemProperties";
        public const string Items = "Items";
        public const string JournalEntries = "JournalEntries";
        public const string KnowledgeBaseSolutions = "KnowledgeBaseSolutions";
        public const string LandedCostsCodes = "LandedCostsCodes";
        public const string LengthMeasures = "LengthMeasures";
        public const string LocalEra = "LocalEra";
        public const string Manufacturers = "Manufacturers";
        public const string MaterialRevaluation = "MaterialRevaluation";
        public const string Messages = "Messages";
        public const string MultiLanguageTranslations = "MultiLanguageTranslations";
        public const string NotaFiscalCFOP = "NotaFiscalCFOP";
        public const string NotaFiscalCST = "NotaFiscalCST";
        public const string NotaFiscalUsage = "NotaFiscalUsage";
        public const string PackagesTypes = "PackagesTypes";
        public const string PaymentRunExport = "PaymentRunExport";
        public const string PaymentTermsTypes = "PaymentTermsTypes";
        public const string PickLists = "PickLists";
        public const string PriceLists = "PriceLists";
        public const string ProductTrees = "ProductTrees";
        public const string ProductionOrders = "ProductionOrders";
        public const string QueryCategories = "QueryCategories";
        public const string Queue = "Queue";
        public const string Relationships = "Relationships";
        public const string SalesForecast = "SalesForecast";
        public const string SalesOpportunities = "SalesOpportunities";
        public const string SalesPersons = "SalesPersons";
        public const string SalesStages = "SalesStages";
        public const string SalesTaxAuthorities = "SalesTaxAuthorities";
        public const string SalesTaxAuthoritiesTypes = "SalesTaxAuthoritiesTypes";
        public const string SalesTaxCodes = "SalesTaxCodes";
        public const string ServiceCalls = "ServiceCalls";
        public const string ServiceContracts = "ServiceContracts";
        public const string ShippingTypes = "ShippingTypes";
        public const string SpecialPrices = "SpecialPrices";
        public const string StockTakings = "StockTakings";
        public const string Teams = "Teams";
        public const string Territories = "Territories";
        public const string UserDefaultGroups = "UserDefaultGroups";
        public const string UserFieldsMD = "UserFieldsMD";
        public const string UserKeysMD = "UserKeysMD";
        public const string UserLanguages = "UserLanguages";
        public const string UserObjectsMD = "UserObjectsMD";
        public const string UserPermissionTree = "UserPermissionTree";

        /// <summary>Catálogo/definição de queries salvas no SAP (EntityType "UserQuery") — não confundir com <see cref="SQLQueries"/>, que é a execução ad-hoc (SqlCode/SqlText via SQLQuerySLRepository).</summary>
        public const string UserQueries = "UserQueries";

        public const string UserTablesMD = "UserTablesMD";
        public const string Users = "Users";
        public const string VatGroups = "VatGroups";
        public const string WarehouseLocations = "WarehouseLocations";
        public const string Warehouses = "Warehouses";
        public const string WeightMeasures = "WeightMeasures";
        public const string WithholdingTaxCodes = "WithholdingTaxCodes";
        public const string WizardPaymentMethods = "WizardPaymentMethods";
    }
}
