using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.ServiceContracts
{
    /// <summary>
    /// SAP EntityType "ServiceContract" (recurso "ServiceContracts" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: ServiceContract_Line.
    /// </summary>
    public class ServiceContractSL
    {
        public int? ContractID { get; set; }
        public string? CustomerCode { get; set; }
        public string? CustomerName { get; set; }
        public int? ContactCode { get; set; }
        public int? Owner { get; set; }

        /// <summary>SAP BoSvcContractStatus.</summary>
        public string? Status { get; set; }
        public string? ContractTemplate { get; set; }

        /// <summary>SAP BoContractTypes.</summary>
        public string? ContractType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Renewal { get; set; }
        public int? ReminderTime { get; set; }

        /// <summary>SAP BoRemindUnits.</summary>
        public string? RemindUnit { get; set; }
        public int? DurationOfCoverage { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? ResolutionTime { get; set; }

        /// <summary>SAP BoResolutionUnits.</summary>
        public string? ResolutionUnit { get; set; }
        public string? Description { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? MondayEnabled { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? TuesdayEnabled { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? WednesdayEnabled { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ThursdayEnabled { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? FridayEnabled { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? SaturdayEnabled { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? SundayEnabled { get; set; }
        public TimeSpan? MondayStart { get; set; }
        public TimeSpan? MondayEnd { get; set; }
        public TimeSpan? TuesdayStart { get; set; }
        public TimeSpan? TuesdayEnd { get; set; }
        public TimeSpan? WednesdayStart { get; set; }
        public TimeSpan? WednesdayEnd { get; set; }
        public TimeSpan? ThursdayStart { get; set; }
        public TimeSpan? ThursdayEnd { get; set; }
        public TimeSpan? FridayStart { get; set; }
        public TimeSpan? FridayEnd { get; set; }
        public TimeSpan? SaturdayStart { get; set; }
        public TimeSpan? SaturdayEnd { get; set; }
        public TimeSpan? SundayStart { get; set; }
        public TimeSpan? SundayEnd { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IncludeParts { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IncludeLabor { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IncludeTravel { get; set; }
        public string? TemplateRemarks { get; set; }
        public string? Remarks { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IncludeHolidays { get; set; }

        /// <summary>SAP BoServiceTypes.</summary>
        public string? ServiceType { get; set; }

        /// <summary>SAP BoResponseUnit.</summary>
        public string? ResponseUnit { get; set; }
        public int? ResponseTime { get; set; }
        public DateTime? TerminationDate { get; set; }
        public int? AttachmentEntry { get; set; }

        /// <summary>SAP ServiceTypeEnum.</summary>
        public string? ServiceBPType { get; set; }
    }

    public class ServiceContractSLFilter : SAPB1SLFilterBase
    {

    }
}
