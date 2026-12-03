using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.ContractTemplates
{
    /// <summary>
    /// SAP EntityType "ContractTemplate" (recurso "ContractTemplates" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class ContractTemplateSL
    {
        public string? TemplateName { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? TemplateIsDeleted { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? TemplateIsRenewal { get; set; }
        public int? RemindBeforeRenewal { get; set; }

        /// <summary>SAP BoRemindUnits.</summary>
        public string? RemindUnit { get; set; }
        public int? DurationOfCoverage { get; set; }
        public int? ResponseValue { get; set; }

        /// <summary>SAP BoResolutionUnits.</summary>
        public string? ResolutionUnit { get; set; }
        public string? Description { get; set; }

        /// <summary>SAP BoContractTypes.</summary>
        public string? ContractType { get; set; }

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
        public string? Remarks { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IncludeHolidays { get; set; }

        /// <summary>SAP BoResponseUnit.</summary>
        public string? ResponseUnit { get; set; }
        public int? ResolutionTime { get; set; }
        public int? AttachmentEntry { get; set; }
    }
    public class ContractTemplateSLFilter : SAPB1SLFilterBase
    {

    }
}
