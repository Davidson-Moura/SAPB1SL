namespace SapB1SL.Domain.SLs.Entities.Enums
{
    public enum B1ObjectEnum
    {
        PurchaseInvoicesReserves = -18,
        InvoicesReserves = -13,
        None = 0,
        /// <summary>ChartOfAccounts object</summary>
        ChartOfAccounts = 1,

        /// <summary>BusinessPartners object</summary>
        BusinessPartners = 2,

        /// <summary>Banks object</summary>
        Banks = 3,

        /// <summary>Items object</summary>
        Items = 4,

        /// <summary>VatGroups object</summary>
        VatGroups = 5,

        /// <summary>PriceLists object</summary>
        PriceLists = 6,

        /// <summary>SpecialPrices object</summary>
        SpecialPrices = 7,

        /// <summary>ItemProperties object</summary>
        ItemProperties = 8,

        /// <summary>BusinessPartnerGroups object</summary>
        BusinessPartnerGroups = 10,

        /// <summary>Users object</summary>
        Users = 12,

        /// <summary>Documents object that represents a sales invoice document</summary>
        Invoices = 13,

        /// <summary>Documents object that represents a sales credit note document</summary>
        CreditNotes = 14,

        /// <summary>Documents object that represents a sales delivery note document</summary>
        DeliveryNotes = 15,

        /// <summary>Documents object that represents a sales return document</summary>
        Returns = 16,

        /// <summary>Documents object that represents a sales order document</summary>
        SaleOrders = 17,

        /// <summary>Documents object that represents a purchase invoice document</summary>
        PurchaseInvoices = 18,

        /// <summary>Documents object that represents a purchase credit note document</summary>
        PurchaseCreditNotes = 19,

        /// <summary>Documents object that represents a purchase delivery note document</summary>
        PurchaseDeliveryNotes = 20,

        /// <summary>Documents object that represents a a purchase return document</summary>
        PurchaseReturns = 21,

        /// <summary>Documents object that represents a purchase order document</summary>
        PurchaseOrders = 22,

        /// <summary>Documents object that represents a sales quotation document</summary>
        SalesQuotations = 23,

        /// <summary>Payments object</summary>
        IncomingPayments = 24,

        /// <summary>JournalVouchers object</summary>
        JournalVouchers = 28,

        /// <summary>JournalEntries object that represents a normal journal entry</summary>
        JournalEntries = 30,

        /// <summary>StockTaking object</summary>
        StockTakings = 31,

        /// <summary>Contacts object</summary>
        Contacts = 33,

        /// <summary>CreditCards object</summary>
        CreditCards = 36,

        /// <summary>Currencies object</summary>
        CurrencyCodes = 37,

        /// <summary>PaymentTermsTypes object</summary>
        PaymentTermsTypes = 40,

        /// <summary>BankPages object</summary>
        BankPages = 42,

        /// <summary>Manufacturers object</summary>
        Manufacturers = 43,

        /// <summary>Payments object that represents payments to vendors</summary>
        VendorPayments = 46,

        /// <summary>LandedCostsCodes object</summary>
        LandedCostsCodes = 48,

        /// <summary>ShippingTypes object</summary>
        ShippingTypes = 49,

        /// <summary>LengthMeasures object</summary>
        LengthMeasures = 50,

        /// <summary>WeightMeasures object</summary>
        WeightMeasures = 51,

        /// <summary>ItemGroups object</summary>
        ItemGroups = 52,

        /// <summary>SalesPersons object</summary>
        SalesPersons = 53,

        /// <summary>CustomsGroups object</summary>
        CustomsGroups = 56,

        /// <summary>ChecksforPayment object</summary>
        ChecksforPayment = 57,

        /// <summary>Documents object for entering general items to inventory</summary>
        InventoryGenEntry = 59,

        /// <summary>Documents object for removing general items from inventory</summary>
        InventoryGenExit = 60,

        /// <summary>Warehouses object</summary>
        Warehouses = 64,

        /// <summary>CommissionGroups object</summary>
        CommissionGroups = 65,

        /// <summary>ProductTrees object</summary>
        ProductTrees = 66,

        /// <summary>StockTransfer object</summary>
        StockTransfer = 67,

        /// <summary>WorkOrders object</summary>
        WorkOrders = 68,

        /// <summary>CreditPaymentMethods object</summary>
        CreditPaymentMethods = 70,

        /// <summary>CreditCardPayments object</summary>
        CreditCardPayments = 71,

        /// <summary>AlternateCatNum object</summary>
        AlternateCatNum = 73,

        /// <summary>Budget object</summary>
        Budget = 77,

        /// <summary>BudgetDistribution object</summary>
        BudgetDistribution = 78,

        /// <summary>Messages object</summary>
        Messages = 81,

        /// <summary>BudgetScenarios object</summary>
        BudgetScenarios = 91,

        /// <summary>UserDefaultGroups object</summary>
        UserDefaultGroups = 93,

        /// <summary>SalesOpportunities object</summary>
        SalesOpportunities = 97,

        /// <summary>SalesStages object</summary>
        SalesStages = 101,

        /// <summary>ActivityTypes object</summary>
        ActivityTypes = 103,

        /// <summary>ActivityLocations object</summary>
        ActivityLocations = 104,

        /// <summary>Documents object that represents a draft document</summary>
        Drafts = 112,

        /// <summary>DeductionTaxHierarchies object</summary>
        DeductionTaxHierarchies = 116,

        /// <summary>DeductionTaxGroups object</summary>
        DeductionTaxGroups = 117,

        /// <summary>AdditionalExpenses object</summary>
        AdditionalExpenses = 125,

        /// <summary>SalesTaxAuthorities object</summary>
        SalesTaxAuthorities = 126,

        /// <summary>SalesTaxAuthoritiesTypes object</summary>
        SalesTaxAuthoritiesTypes = 127,

        /// <summary>SalesTaxCodes object</summary>
        SalesTaxCodes = 128,

        /// <summary>QueryCategories object</summary>
        QueryCategories = 134,

        /// <summary>FactoringIndicators object</summary>
        FactoringIndicators = 138,

        /// <summary>Payments draft object</summary>
        PaymentsDrafts = 140,

        /// <summary>AccountSegmentations object</summary>
        AccountSegmentations = 142,

        /// <summary>AccountSegmentationCategories object</summary>
        AccountSegmentationCategories = 143,

        /// <summary>WarehouseLocations object</summary>
        WarehouseLocations = 144,

        /// <summary>Forms1099 object</summary>
        Forms1099 = 145,

        /// <summary>InventoryCycles object</summary>
        InventoryCycles = 146,

        /// <summary>WizardPaymentMethods object</summary>
        WizardPaymentMethods = 147,

        /// <summary>BPPriorities object</summary>
        BPPriorities = 150,

        /// <summary>DunningLetters object</summary>
        DunningLetters = 151,

        /// <summary>UserFieldsMD object</summary>
        UserFields = 152,

        /// <summary>UserTablesMD object</summary>
        UserTables = 153,

        /// <summary>PickLists object</summary>
        PickLists = 156,

        /// <summary>PaymentRunExport object</summary>
        PaymentRunExport = 158,

        /// <summary>UserQueries object</summary>
        UserQueries = 160,

        /// <summary>MaterialRevaluation object</summary>
        MaterialRevaluation = 162,

        /// <summary>Documents object that represents a purchase invoice correction document</summary>
        CorrectionPurchaseInvoice = 163,

        /// <summary>Documents object that represents a reverse purchase invoice correction document</summary>
        CorrectionPurchaseInvoiceReversal = 164,

        /// <summary>Documents object that represents a correction invoice document</summary>
        CorrectionInvoice = 165,

        /// <summary>Documents object that represents a reverse invoice correction document</summary>
        CorrectionInvoiceReversal = 166,

        /// <summary>ContractTemplates object</summary>
        ContractTemplates = 170,

        /// <summary>EmployeesInfo object</summary>
        EmployeesInfo = 171,

        /// <summary>CustomerEquipmentCards object</summary>
        CustomerEquipmentCards = 176,

        /// <summary>WithholdingTaxCodes object</summary>
        WithholdingTaxCodes = 178,

        /// <summary>BillOfExchangeTransaction object</summary>
        BillOfExchangeTransactions = 182,

        /// <summary>KnowledgeBaseSolutions object</summary>
        KnowledgeBaseSolutions = 189,

        /// <summary>ServiceContracts object</summary>
        ServiceContracts = 190,

        /// <summary>ServiceCalls object</summary>
        ServiceCalls = 191,

        /// <summary>UserKeysMD object</summary>
        UserKeys = 193,

        /// <summary>Queue object</summary>
        Queue = 194,

        /// <summary>SalesForecast object</summary>
        SalesForecast = 198,

        /// <summary>Territories object</summary>
        Territories = 200,

        /// <summary>Industries object</summary>
        Industries = 201,

        /// <summary>ProductionOrders object</summary>
        ProductionOrders = 202,

        /// <summary>Documents object that represents a down payments document</summary>
        DownPayments = 203,

        /// <summary>Documents object that represents a purchase down payments document</summary>
        PurchaseDownPayments = 204,

        /// <summary>PackagesTypes object</summary>
        PackagesTypes = 205,

        /// <summary>UserObjectsMD object</summary>
        UserObjectsMD = 206,

        /// <summary>Teams object</summary>
        Teams = 211,

        /// <summary>Relationships object</summary>
        Relationships = 212,

        /// <summary>UserPermissionTree object</summary>
        UserPermissionTree = 214,

        /// <summary>ActivityStatus object</summary>
        ActivityStatus = 217,

        /// <summary>ChooseFromList object</summary>
        ChooseFromList = 218,

        /// <summary>FormattedSearches object</summary>
        FormattedSearches = 219,

        /// <summary>Attachments2 object</summary>
        Attachments2 = 221,

        /// <summary>UserLanguages object</summary>
        UserLanguages = 223,

        /// <summary>MultiLanguageTranslations object</summary>
        MultiLanguageTranslations = 224,

        /// <summary>DynamicSystemStrings object</summary>
        DynamicSystemStrings = 229,

        /// <summary>HouseBankAccounts object</summary>
        HouseBankAccounts = 231,

        /// <summary>BusinessPlaces object</summary>
        BusinessPlaces = 247,

        /// <summary>LocalEra object</summary>
        LocalEra = 250,

        /// <summary>NotaFiscalCFOP object</summary>
        NotaFiscalCFOP = 258,

        /// <summary>NotaFiscalCST object</summary>
        NotaFiscalCST = 259,

        /// <summary>NotaFiscalUsage object</summary>
        NotaFiscalUsage = 260,

        /// <summary>ClosingDateProcedure object</summary>
        ClosingDateProcedure = 261,

        /// <summary>Counties object</summary>
        Counties = 265,

        /// <summary>BPFiscalRegistryID object</summary>
        BPFiscalRegistryID = 278,

        /// <summary>Sales tax invoice object</summary>
        SalesTaxInvoice = 280,

        /// <summary>Purchase tax invoice object</summary>
        PurchaseTaxInvoice = 281,

        /// <summary>Recordset object</summary>
        BoRecordset = 300,

        /// <summary>RecordRecordsetExset object</summary>
        BoRecordsetEx = 301,

        /// <summary>SBObob object</summary>
        BoBridge = 305,

        /// <summary>StockTransfer draft object</summary>
        StockTransferDraft = 1179,

        /// <summary>Documents object that represents a purchase quotation document</summary>
        PurchaseQuotations = 540000006,

        /// <summary>StockTransfer request object</summary>
        InventoryTransferRequest = 1250000001,

        /// <summary>Documents object that represents a purchase request document</summary>
        PurchaseRequest = 1470000113,

        /// <summary>Documents object that represents a return request document</summary>
        ReturnRequest = 234000031,

        /// <summary>Documents object that represents a goods return request document</summary>
        GoodsReturnRequest = 234000032,

        /// <summary>SelfInvoice object</summary>
        SelfInvoice = 254000065,

        /// <summary>SelfCreditMemo object</summary>
        SelfCreditMemo = 254000066
    }
}
