using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.BusinessPartners
{
    /// <summary>
    /// SAP EntityType "BusinessPartner" (recurso "BusinessPartners" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: ElectronicProtocol, BPAddress, ContactEmployee, BPAccountReceivablePayble, BPPaymentMethod,
    /// BPWithholdingTax, BPPaymentDate, BPBranchAssignmentItem, BPBankAccount, BPFiscalTaxID, DiscountGroup,
    /// BPIntrastatExtension, BPBlockSendingMarketingContent, BPCurrencies.
    /// </summary>
    public class BusinessPartnerSL
    {
        public string? CardCode { get; set; }
        public string? CardName { get; set; }

        /// <summary>SAP BoCardTypes.</summary>
        public string? CardType { get; set; }
        public int? GroupCode { get; set; }
        public string? Address { get; set; }
        public string? ZipCode { get; set; }
        public string? MailAddress { get; set; }
        public string? MailZipCode { get; set; }
        public string? Phone1 { get; set; }
        public string? Phone2 { get; set; }
        public string? Fax { get; set; }
        public string? ContactPerson { get; set; }
        public string? Notes { get; set; }
        public int? PayTermsGrpCode { get; set; }
        public double? CreditLimit { get; set; }
        public double? MaxCommitment { get; set; }
        public double? DiscountPercent { get; set; }

        /// <summary>SAP BoVatStatus.</summary>
        public string? VatLiable { get; set; }
        public string? FederalTaxID { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DeductibleAtSource { get; set; }
        public double? DeductionPercent { get; set; }
        public DateTime? DeductionValidUntil { get; set; }
        public int? PriceListNum { get; set; }
        public double? IntrestRatePercent { get; set; }
        public double? CommissionPercent { get; set; }
        public int? CommissionGroupCode { get; set; }
        public string? FreeText { get; set; }
        public int? SalesPersonCode { get; set; }
        public string? Currency { get; set; }
        public string? RateDiffAccount { get; set; }
        public string? Cellular { get; set; }
        public int? AvarageLate { get; set; }
        public string? City { get; set; }
        public string? County { get; set; }
        public string? Country { get; set; }
        public string? MailCity { get; set; }
        public string? MailCounty { get; set; }
        public string? MailCountry { get; set; }
        public string? EmailAddress { get; set; }
        public string? Picture { get; set; }
        public string? DefaultAccount { get; set; }
        public string? DefaultBranch { get; set; }
        public string? DefaultBankCode { get; set; }
        public string? AdditionalID { get; set; }
        public string? Pager { get; set; }
        public string? FatherCard { get; set; }
        public string? CardForeignName { get; set; }

        /// <summary>SAP BoFatherCardTypes.</summary>
        public string? FatherType { get; set; }
        public string? DeductionOffice { get; set; }
        public string? ExportCode { get; set; }
        public double? MinIntrest { get; set; }
        public double? CurrentAccountBalance { get; set; }
        public double? OpenDeliveryNotesBalance { get; set; }
        public double? OpenOrdersBalance { get; set; }
        public double? OpenChecksBalance { get; set; }
        public string? VatGroup { get; set; }
        public int? ShippingType { get; set; }
        public string? Password { get; set; }
        public string? Indicator { get; set; }
        public string? IBAN { get; set; }
        public int? CreditCardCode { get; set; }
        public string? CreditCardNum { get; set; }
        public DateTime? CreditCardExpiration { get; set; }
        public string? DebitorAccount { get; set; }
        public int? OpenOpportunities { get; set; }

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
        public string? Block { get; set; }
        public string? BillToState { get; set; }
        public string? ShipToState { get; set; }
        public string? ExemptNum { get; set; }
        public int? Priority { get; set; }
        public int? FormCode1099 { get; set; }
        public string? Box1099 { get; set; }
        public string? PeymentMethodCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? BackOrder { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PartialDelivery { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? BlockDunning { get; set; }
        public string? BankCountry { get; set; }
        public string? HouseBank { get; set; }
        public string? HouseBankCountry { get; set; }
        public string? HouseBankAccount { get; set; }
        public string? ShipToDefault { get; set; }
        public int? DunningLevel { get; set; }
        public DateTime? DunningDate { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CollectionAuthorization { get; set; }
        public string? DME { get; set; }
        public string? InstructionKey { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? SinglePayment { get; set; }
        public string? ISRBillerID { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PaymentBlock { get; set; }
        public string? ReferenceDetails { get; set; }
        public string? HouseBankBranch { get; set; }
        public string? OwnerIDNumber { get; set; }
        public int? PaymentBlockDescription { get; set; }
        public string? TaxExemptionLetterNum { get; set; }
        public double? MaxAmountOfExemption { get; set; }
        public DateTime? ExemptionValidityDateFrom { get; set; }
        public DateTime? ExemptionValidityDateTo { get; set; }
        public string? LinkedBusinessPartner { get; set; }
        public int? LastMultiReconciliationNum { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DeferredTax { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Equalization { get; set; }

        /// <summary>SAP BoYesNoNoneEnum.</summary>
        public string? SubjectToWithholdingTax { get; set; }
        public string? CertificateNumber { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string? NationalInsuranceNum { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? AccrualCriteria { get; set; }
        public string? WTCode { get; set; }
        public string? BillToBuildingFloorRoom { get; set; }
        public string? DownPaymentClearAct { get; set; }
        public string? ChannelBP { get; set; }
        public int? DefaultTechnician { get; set; }
        public string? BilltoDefault { get; set; }
        public string? CustomerBillofExchangDisc { get; set; }
        public int? Territory { get; set; }
        public string? ShipToBuildingFloorRoom { get; set; }
        public string? CustomerBillofExchangPres { get; set; }
        public string? ProjectCode { get; set; }
        public string? VatGroupLatinAmerica { get; set; }
        public string? DunningTerm { get; set; }
        public string? Website { get; set; }
        public string? OtherReceivablePayable { get; set; }
        public string? BillofExchangeonCollection { get; set; }

        /// <summary>SAP BoCardCompanyTypes.</summary>
        public string? CompanyPrivate { get; set; }
        public int? LanguageCode { get; set; }
        public string? UnpaidBillofExchange { get; set; }
        public int? WithholdingTaxDeductionGroup { get; set; }
        public int? ClosingDateProcedureNumber { get; set; }
        public string? Profession { get; set; }
        public string? BankChargesAllocationCode { get; set; }

        /// <summary>SAP BoTaxRoundingRuleTypes.</summary>
        public string? TaxRoundingRule { get; set; }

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
        public string? CompanyRegistrationNumber { get; set; }
        public string? VerificationNumber { get; set; }

        /// <summary>SAP DiscountGroupBaseObjectEnum.</summary>
        public string? DiscountBaseObject { get; set; }

        /// <summary>SAP DiscountGroupRelationsEnum.</summary>
        public string? DiscountRelations { get; set; }

        /// <summary>SAP AssesseeTypeEnum.</summary>
        public string? TypeReport { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ThresholdOverlook { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? SurchargeOverlook { get; set; }
        public int? Remark1 { get; set; }
        public string? ConCerti { get; set; }
        public string? DownPaymentInterimAccount { get; set; }

        /// <summary>SAP OperationCode347Enum.</summary>
        public string? OperationCode347 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? InsuranceOperation347 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? HierarchicalDeduction { get; set; }

        /// <summary>SAP ShaamGroupEnum.</summary>
        public string? ShaamGroup { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? WithholdingTaxCertified { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? BookkeepingCertified { get; set; }
        public string? PlanningGroup { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Affiliate { get; set; }
        public int? Industry { get; set; }
        public string? VatIDNum { get; set; }
        public string? DatevAccount { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DatevFirstDataEntry { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? UseShippedGoodsAccount { get; set; }
        public string? GTSRegNo { get; set; }
        public string? GTSBankAccountNo { get; set; }
        public string? GTSBillingAddrTel { get; set; }
        public int? ETaxWebSite { get; set; }
        public string? HouseBankIBAN { get; set; }
        public string? VATRegistrationNumber { get; set; }
        public string? RepresentativeName { get; set; }
        public string? IndustryType { get; set; }
        public string? BusinessType { get; set; }
        public int? Series { get; set; }

        /// <summary>SAP AutomaticPostingEnum.</summary>
        public string? AutomaticPosting { get; set; }
        public string? InterestAccount { get; set; }
        public string? FeeAccount { get; set; }
        public int? CampaignNumber { get; set; }
        public string? AliasName { get; set; }
        public int? DefaultBlanketAgreementNumber { get; set; }

        /// <summary>SAP DiscountGroupRelationsEnum.</summary>
        public string? EffectiveDiscount { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? NoDiscounts { get; set; }

        /// <summary>SAP EffectivePriceEnum.</summary>
        public string? EffectivePrice { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? EffectivePriceConsidersPriceBeforeDiscount { get; set; }
        public string? GlobalLocationNumber { get; set; }
        public string? EDISenderID { get; set; }
        public string? EDIRecipientID { get; set; }

        /// <summary>SAP ResidenceNumberTypeEnum.</summary>
        public string? ResidenNumber { get; set; }
        public string? RelationshipCode { get; set; }
        public DateTime? RelationshipDateFrom { get; set; }
        public DateTime? RelationshipDateTill { get; set; }
        public string? UnifiedFederalTaxID { get; set; }
        public int? AttachmentEntry { get; set; }

        /// <summary>SAP TypeOfOperationEnum.</summary>
        public string? TypeOfOperation { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? EndorsableChecksFromBP { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? AcceptsEndorsedChecks { get; set; }
        public int? OwnerCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? BlockSendingMarketingContent { get; set; }
        public string? AgentCode { get; set; }

        /// <summary>SAP PriceModeEnum.</summary>
        public string? PriceMode { get; set; }

        /// <summary>SAP EDocGenerationTypeEnum.</summary>
        public string? EDocGenerationType { get; set; }
        public string? EDocStreet { get; set; }
        public string? EDocStreetNumber { get; set; }
        public int? EDocBuildingNumber { get; set; }
        public string? EDocZipCode { get; set; }
        public string? EDocCity { get; set; }
        public string? EDocCountry { get; set; }
        public string? EDocDistrict { get; set; }
        public string? EDocRepresentativeFirstName { get; set; }
        public string? EDocRepresentativeSurname { get; set; }
        public string? EDocRepresentativeCompany { get; set; }
        public string? EDocRepresentativeFiscalCode { get; set; }
        public string? EDocRepresentativeAdditionalId { get; set; }
        public string? EDocPECAddress { get; set; }
        public string? IPACodeForPA { get; set; }
        public DateTime? UpdateDate { get; set; }
        public TimeSpan? UpdateTime { get; set; }

        /// <summary>SAP ExemptionMaxAmountValidationTypeEnum.</summary>
        public string? ExemptionMaxAmountValidationType { get; set; }
        public string? ECommerceMerchantID { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? UseBillToAddrToDetermineTax { get; set; }
        public DateTime? CreateDate { get; set; }
        public TimeSpan? CreateTime { get; set; }
        public int? DefaultTransporterEntry { get; set; }
        public int? DefaultTransporterLineNumber { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? FCERelevant { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? FCEValidateBaseDelivery { get; set; }
        public int? MainUsage { get; set; }
        public int? EBooksVATExemptionCause { get; set; }
        public string? LegalText { get; set; }
        public int? DataVersion { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ExchangeRateForIncomingPayment { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ExchangeRateForOutgoingPayment { get; set; }
        public string? CertificateDetails { get; set; }
        public string? DefaultCurrency { get; set; }
        public string? EORINumber { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? FCEAsPaymentMeans { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? NotRelevantForMonthlyInvoice { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? NaturalPer { get; set; }
        public string? SirenNumber { get; set; }
        public string? SiretNumber { get; set; }
        public string? VATExemptionReason { get; set; }
        public string? RoutingCode { get; set; }

        /// <summary>SAP BoPublicDirectoryStatusTypes.</summary>
        public string? PublicDirectoryStatus { get; set; }
    }

    public class BusinessPartnerSLFilter : SAPB1SLFilterBase
    {

    }
}
