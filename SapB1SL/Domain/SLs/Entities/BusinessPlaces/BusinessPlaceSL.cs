using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.BusinessPlaces
{
    /// <summary>
    /// SAP EntityType "BusinessPlace" (recurso "BusinessPlaces" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: BusinessPlaceIENumber, BusinessPlaceTributaryInfo.
    /// </summary>
    public class BusinessPlaceSL
    {
        public int? BPLID { get; set; }
        public string? BPLName { get; set; }
        public string? BPLNameForeign { get; set; }
        public string? VATRegNum { get; set; }
        public string? RepName { get; set; }
        public string? Industry { get; set; }
        public string? Business { get; set; }
        public string? Address { get; set; }
        public string? Addressforeign { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? MainBPL { get; set; }
        public string? TaxOfficeNo { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Disabled { get; set; }
        public string? DefaultCustomerID { get; set; }
        public string? DefaultVendorID { get; set; }
        public string? DefaultWarehouseID { get; set; }
        public string? DefaultTaxCode { get; set; }
        public string? TaxOffice { get; set; }
        public string? FederalTaxID { get; set; }
        public string? FederalTaxID2 { get; set; }
        public string? FederalTaxID3 { get; set; }
        public string? AdditionalIdNumber { get; set; }
        public int? NatureOfCompanyCode { get; set; }
        public int? EconomicActivityTypeCode { get; set; }
        public string? CreditContributionOriginCode { get; set; }
        public string? IPIPeriodCode { get; set; }
        public int? CooperativeAssociationTypeCode { get; set; }
        public int? ProfitTaxationCode { get; set; }
        public int? CompanyQualificationCode { get; set; }
        public int? DeclarerTypeCode { get; set; }
        public string? PreferredStateCode { get; set; }
        public string? AddressType { get; set; }
        public string? Street { get; set; }
        public string? StreetNo { get; set; }
        public string? Building { get; set; }
        public string? ZipCode { get; set; }
        public string? Block { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? County { get; set; }
        public string? Country { get; set; }
        public string? AliasName { get; set; }
        public string? CommercialRegister { get; set; }
        public DateTime? DateOfIncorporation { get; set; }
        public string? SPEDProfile { get; set; }
        public int? EnvironmentType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Opting4ICMS { get; set; }
        public string? PaymentClearingAccount { get; set; }
        public string? GlobalLocationNumber { get; set; }
        public string? DefaultResourceWarehouseID { get; set; }
    }
    public class BusinessPlaceSLFilter : SAPB1SLFilterBase
    {

    }
}
