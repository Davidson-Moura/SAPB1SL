using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.EmployeesInfo
{
    /// <summary>
    /// SAP EntityType "EmployeeInfo" (recurso "EmployeesInfo" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: EmployeeAbsenceInfo, EmployeeEducationInfo, EmployeeReviewsInfo, EmployeePreviousEmpoymentInfo,
    /// EmployeeRolesInfo, EmployeeSavingsPaymentInfo, EmployeeBranchAssignmentItem.
    /// </summary>
    public class EmployeeInfoSL
    {
        public int? EmployeeID { get; set; }
        public string? LastName { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }

        /// <summary>SAP BoGenderTypes.</summary>
        public string? Gender { get; set; }
        public string? JobTitle { get; set; }
        public int? EmployeeType { get; set; }
        public int? Department { get; set; }
        public int? Branch { get; set; }
        public string? WorkStreet { get; set; }
        public string? WorkBlock { get; set; }
        public string? WorkZipCode { get; set; }
        public string? WorkCity { get; set; }
        public string? WorkCounty { get; set; }
        public string? WorkCountryCode { get; set; }
        public string? WorkStateCode { get; set; }
        public int? Manager { get; set; }
        public int? ApplicationUserID { get; set; }
        public int? SalesPersonCode { get; set; }
        public string? OfficePhone { get; set; }
        public string? OfficeExtension { get; set; }
        public string? MobilePhone { get; set; }
        public string? Pager { get; set; }
        public string? HomePhone { get; set; }
        public string? Fax { get; set; }
        public string? eMail { get; set; }
        public DateTime? StartDate { get; set; }
        public int? StatusCode { get; set; }
        public double? Salary { get; set; }

        /// <summary>SAP BoSalaryCostUnits.</summary>
        public string? SalaryUnit { get; set; }
        public double? EmployeeCosts { get; set; }

        /// <summary>SAP BoSalaryCostUnits.</summary>
        public string? EmployeeCostUnit { get; set; }
        public DateTime? TerminationDate { get; set; }
        public int? TreminationReason { get; set; }
        public string? BankCode { get; set; }
        public string? BankBranch { get; set; }
        public string? BankBranchNum { get; set; }
        public string? BankAccount { get; set; }
        public string? HomeStreet { get; set; }
        public string? HomeBlock { get; set; }
        public string? HomeZipCode { get; set; }
        public string? HomeCity { get; set; }
        public string? HomeCounty { get; set; }
        public string? HomeCountry { get; set; }
        public string? HomeState { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? CountryOfBirth { get; set; }

        /// <summary>SAP BoMeritalStatuses.</summary>
        public string? MartialStatus { get; set; }
        public int? NumOfChildren { get; set; }
        public string? IdNumber { get; set; }
        public string? CitizenshipCountryCode { get; set; }
        public string? PassportNumber { get; set; }
        public DateTime? PassportExpirationDate { get; set; }
        public string? Picture { get; set; }
        public string? Remarks { get; set; }
        public string? SalaryCurrency { get; set; }
        public string? EmployeeCostsCurrency { get; set; }
        public string? WorkBuildingFloorRoom { get; set; }
        public string? HomeBuildingFloorRoom { get; set; }
        public int? Position { get; set; }
        public int? AttachmentEntry { get; set; }
        public string? CostCenterCode { get; set; }
        public string? CompanyNumber { get; set; }
        public int? VacationPreviousYear { get; set; }
        public int? VacationCurrentYear { get; set; }
        public string? MunicipalityKey { get; set; }
        public string? TaxClass { get; set; }
        public string? IncomeTaxLiability { get; set; }
        public string? Religion { get; set; }
        public string? PartnerReligion { get; set; }
        public double? ExemptionAmount { get; set; }

        /// <summary>SAP EmployeeExemptionUnitEnum.</summary>
        public string? ExemptionUnit { get; set; }
        public string? ExemptionCurrency { get; set; }
        public double? AdditionalAmount { get; set; }

        /// <summary>SAP EmployeeExemptionUnitEnum.</summary>
        public string? AdditionalUnit { get; set; }
        public string? AdditionalCurrency { get; set; }
        public string? TaxOfficeName { get; set; }
        public string? TaxOfficeNumber { get; set; }
        public string? HealthInsuranceName { get; set; }
        public string? HealthInsuranceCode { get; set; }
        public string? HealthInsuranceType { get; set; }
        public string? SocialInsuranceNumber { get; set; }
        public string? ProfessionStatus { get; set; }
        public string? EducationStatus { get; set; }
        public string? PersonGroup { get; set; }
        public string? JobTitleCode { get; set; }
        public string? BankCodeForDATEV { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DeviatingBankAccountOwner { get; set; }
        public string? SpouseFirstName { get; set; }
        public string? SpouseSurname { get; set; }
        public string? ExternalEmployeeNumber { get; set; }
        public string? BirthPlace { get; set; }

        /// <summary>SAP EmployeePaymentMethodEnum.</summary>
        public string? PaymentMethod { get; set; }
        public int? STDCode { get; set; }
        public string? CPF { get; set; }
        public string? CRCNumber { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? AccountantResponsible { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? LegalRepresentative { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DIRFResponsible { get; set; }
        public string? CRCState { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Active { get; set; }
        public string? IDType { get; set; }
        public int? BPLID { get; set; }
        public DateTime? PassportIssueDate { get; set; }
        public string? PassportIssuer { get; set; }

        /// <summary>SAP SPEDContabilQualificationCodeEnum.</summary>
        public string? QualificationCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PRWebAccess { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PreviousPRWebAccess { get; set; }
        public string? WorkStreetNumber { get; set; }
        public string? HomeStreetNumber { get; set; }
        public string? LinkedVendor { get; set; }
        public DateTime? CreateDate { get; set; }
        public TimeSpan? CreateTime { get; set; }
        public DateTime? UpdateDate { get; set; }
        public TimeSpan? UpdateTime { get; set; }
        public string? EmployeeCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ARetSEFAZ { get; set; }
        public string? GenderEx { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? NaturalPer { get; set; }
    }
    public class EmployeeInfoSLFilter : SAPB1SLFilterBase
    {

    }
}
