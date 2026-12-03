using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.WarehouseLocations
{
    /// <summary>
    /// SAP EntityType "WarehouseLocation" (recurso "WarehouseLocations" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class WarehouseLocationSL
    {
        public int? Code { get; set; }
        public string? Name { get; set; }
        public string? LSTVATNumber { get; set; }
        public string? CSTNumber { get; set; }
        public string? ExemptionNumber { get; set; }
        public string? TANNumber { get; set; }
        public string? ServiceTaxNumber { get; set; }
        public string? AssesseeType { get; set; }
        public string? CompanyType { get; set; }
        public string? NatureOfBusiness { get; set; }
        public string? TINNumber { get; set; }
        public string? RegistrationType { get; set; }
        public string? EccNumber { get; set; }
        public string? CERange { get; set; }
        public string? CEDivision { get; set; }
        public string? CECommissionerate { get; set; }
        public string? ManufacturerCode { get; set; }
        public string? Jurisdiction { get; set; }
        public string? Street { get; set; }
        public string? Block { get; set; }
        public string? ZipCode { get; set; }
        public string? City { get; set; }
        public string? County { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? PANNumber { get; set; }
        public string? CERegisterNumber { get; set; }
        public string? BuildingFloorRoom { get; set; }
        public string? GSTIN { get; set; }

        /// <summary>SAP BoGSTRegnTypeEnum.</summary>
        public string? GstType { get; set; }
        public string? GSTTDS { get; set; }
        public string? GSTISD { get; set; }
    }

    public class WarehouseLocationSLFilter : SAPB1SLFilterBase
    {

    }
}
