using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.ServiceCalls
{
    /// <summary>
    /// SAP EntityType "ServiceCall" (recurso "ServiceCalls" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: ServiceCallActivity, ServiceCallInventoryExpense, ServiceCallSolution, ServiceCallScheduling,
    /// ServiceCallBPAddressComponent.
    /// </summary>
    public class ServiceCallSL
    {
        public int? ServiceCallID { get; set; }
        public string? Subject { get; set; }
        public string? CustomerCode { get; set; }
        public string? CustomerName { get; set; }
        public int? ContactCode { get; set; }
        public string? ManufacturerSerialNum { get; set; }
        public string? InternalSerialNum { get; set; }
        public int? ContractID { get; set; }
        public DateTime? ContractEndDate { get; set; }
        public DateTime? ResolutionDate { get; set; }
        public TimeSpan? ResolutionTime { get; set; }
        public int? Origin { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemDescription { get; set; }
        public int? ItemGroupCode { get; set; }
        public int? Status { get; set; }

        /// <summary>SAP BoSvcCallPriorities.</summary>
        public string? Priority { get; set; }
        public int? CallType { get; set; }
        public int? ProblemType { get; set; }
        public int? AssigneeCode { get; set; }
        public string? Description { get; set; }
        public int? TechnicianCode { get; set; }
        public string? Resolution { get; set; }
        public DateTime? CreationDate { get; set; }
        public TimeSpan? CreationTime { get; set; }
        public int? Responder { get; set; }
        public TimeSpan? UpdatedTime { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? BelongsToAQueue { get; set; }
        public TimeSpan? ResponseByTime { get; set; }
        public DateTime? ResponseByDate { get; set; }
        public DateTime? ResolutionOnDate { get; set; }
        public TimeSpan? ResponseOnTime { get; set; }
        public DateTime? ResponseOnDate { get; set; }
        public TimeSpan? ClosingTime { get; set; }
        public DateTime? AssignedDate { get; set; }
        public string? Queue { get; set; }
        public int? ResponseAssignee { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? EntitledforService { get; set; }
        public TimeSpan? ResolutionOnTime { get; set; }
        public TimeSpan? AssignedTime { get; set; }
        public DateTime? ClosingDate { get; set; }
        public int? Series { get; set; }
        public int? DocNum { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? HandWritten { get; set; }
        public string? PeriodIndicator { get; set; }
        public DateTime? StartDate { get; set; }
        public TimeSpan? StartTime { get; set; }
        public DateTime? EndDueDate { get; set; }
        public TimeSpan? EndTime { get; set; }
        public double? Duration { get; set; }

        /// <summary>SAP BoDurations.</summary>
        public string? DurationType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Reminder { get; set; }
        public double? ReminderPeriod { get; set; }

        /// <summary>SAP BoDurations.</summary>
        public string? ReminderType { get; set; }
        public int? Location { get; set; }
        public string? AddressName { get; set; }

        /// <summary>SAP BoAddressType.</summary>
        public string? AddressType { get; set; }
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? Room { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DisplayInCalendar { get; set; }
        public string? CustomerRefNo { get; set; }
        public int? ProblemSubType { get; set; }
        public int? AttachmentEntry { get; set; }

        /// <summary>SAP ServiceTypeEnum.</summary>
        public string? ServiceBPType { get; set; }
        public string? BPContactPerson { get; set; }
        public string? BPPhone1 { get; set; }
        public string? BPPhone2 { get; set; }
        public string? BPCellular { get; set; }
        public string? BPFax { get; set; }
        public string? BPeMail { get; set; }
        public string? BPProjectCode { get; set; }
        public int? BPTerritory { get; set; }
        public string? BPShipToCode { get; set; }
        public string? BPShipToAddress { get; set; }
        public string? BPBillToCode { get; set; }
        public string? BPBillToAddress { get; set; }
        public string? Telephone { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string? SupplementaryCode { get; set; }
    }
    public class ServiceCallSLFilter : SAPB1SLFilterBase
    {

    }
}
