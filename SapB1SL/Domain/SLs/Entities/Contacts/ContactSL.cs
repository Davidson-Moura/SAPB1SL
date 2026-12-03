using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Contacts
{
    /// <summary>
    /// SAP EntityType "Contact" (recurso "Contacts" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class ContactSL
    {
        public string? CardCode { get; set; }
        public string? Notes { get; set; }
        public DateTime? ContactDate { get; set; }
        public TimeSpan? ContactTime { get; set; }
        public DateTime? Recontact { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Closed { get; set; }
        public DateTime? CloseDate { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public int? Subject { get; set; }
        public string? DocType { get; set; }
        public string? DocNum { get; set; }
        public string? DocEntry { get; set; }
        public int? ContactCode { get; set; }

        /// <summary>SAP BoMsgPriorities.</summary>
        public string? Priority { get; set; }
        public string? Details { get; set; }

        /// <summary>SAP BoActivities.</summary>
        public string? Activity { get; set; }
        public int? ActivityType { get; set; }
        public int? Location { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public double? Duration { get; set; }

        /// <summary>SAP BoDurations.</summary>
        public string? DurationType { get; set; }
        public int? SalesEmployee { get; set; }
        public int? ContactPersonCode { get; set; }
        public int? HandledBy { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Reminder { get; set; }
        public double? ReminderPeriod { get; set; }

        /// <summary>SAP BoDurations.</summary>
        public string? ReminderType { get; set; }
        public string? City { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Personalflag { get; set; }
        public string? Street { get; set; }
        public int? ParentobjectId { get; set; }
        public string? Parentobjecttype { get; set; }
        public string? Room { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Inactiveflag { get; set; }
        public string? State { get; set; }
        public int? PreviousActivity { get; set; }
        public string? Country { get; set; }
        public int? Status { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Tentativeflag { get; set; }
        public DateTime? EndDuedate { get; set; }
        public string? DocTypeEx { get; set; }
        public int? AttachmentEntry { get; set; }
        public DateTime? StartDate { get; set; }
        public int? UserSignature { get; set; }
        public int? UserSignature2 { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Emailedflag { get; set; }
    }

    public class ContactSLFilter : SAPB1SLFilterBase
    {

    }
}
