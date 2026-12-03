using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.CustomerEquipmentCards
{
    /// <summary>
    /// SAP EntityType "CustomerEquipmentCard" (recurso "CustomerEquipmentCards" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: CustomerEquipmentCardBusinessPartners.
    /// </summary>
    public class CustomerEquipmentCardSL
    {
        public int? EquipmentCardNum { get; set; }
        public string? CustomerCode { get; set; }
        public string? CustomerName { get; set; }
        public int? ContactEmployeeCode { get; set; }
        public string? DirectCustomerCode { get; set; }
        public string? DirectCustomerName { get; set; }
        public string? ManufacturerSerialNum { get; set; }
        public string? InternalSerialNum { get; set; }
        public int? RequiredResolutionTime { get; set; }

        /// <summary>SAP BoResolutionUnits.</summary>
        public string? RequiredResolutionUnit { get; set; }

        public string? ItemCode { get; set; }
        public string? ItemDescription { get; set; }
        public int? InvoiceCode { get; set; }
        public int? InvoiceNumber { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string? ContactPhone { get; set; }
        public string? Street { get; set; }
        public string? Block { get; set; }
        public string? ZipCode { get; set; }
        public string? City { get; set; }
        public string? County { get; set; }
        public string? CountryCode { get; set; }
        public string? StateCode { get; set; }
        public string? InstallLocation { get; set; }
        public int? ContractCode { get; set; }
        public DateTime? ContractStartDate { get; set; }
        public DateTime? ContractEndDate { get; set; }
        public int? DeliveryCode { get; set; }
        public int? DeliveryNumber { get; set; }

        /// <summary>SAP BoSerialNumberStatus.</summary>
        public string? StatusOfSerialNumber { get; set; }

        public int? ReplaceSN { get; set; }
        public int? DefaultTechnician { get; set; }
        public int? ReplacedBySN { get; set; }
        public int? Defaultterritory { get; set; }
        public string? BuildingFloorRoom { get; set; }
        public int? AttachmentEntry { get; set; }
        public string? StreetNo { get; set; }

        /// <summary>SAP BoEquipmentBPType.</summary>
        public string? ServiceBPType { get; set; }
    }

    public class CustomerEquipmentCardSLFilter : SAPB1SLFilterBase
    {
    }
}
