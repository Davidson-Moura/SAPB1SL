using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.InventoryCycles
{
    /// <summary>
    /// SAP EntityType "InventoryCycles" (recurso "InventoryCycles" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class InventoryCyclesSL
    {
        public int? CycleCode { get; set; }
        public string? CycleName { get; set; }

        /// <summary>SAP BoFrequency.</summary>
        public string? Frequency { get; set; }
        public int? Day { get; set; }
        public TimeSpan? Hour { get; set; }
        public DateTime? NextCountingDate { get; set; }
        public int? Interval { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Sunday { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Monday { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Tuesday { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Wednesday { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Thursday { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Friday { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Saturday { get; set; }

        /// <summary>SAP RepeatOptionEnum.</summary>
        public string? RepeatOption { get; set; }

        /// <summary>SAP RecurrenceSequenceEnum.</summary>
        public string? RecurrenceSequenceSpecifier { get; set; }
        public int? RecurrenceDayInMonth { get; set; }
        public int? RecurrenceMonth { get; set; }

        /// <summary>SAP RecurrenceDayOfWeekEnum.</summary>
        public string? RecurrenceDayOfWeek { get; set; }

        /// <summary>SAP EndTypeEnum.</summary>
        public string? endType { get; set; }
        public int? MaxOccurrence { get; set; }
        public DateTime? SeriesEndDate { get; set; }
    }
    public class InventoryCyclesSLFilter : SAPB1SLFilterBase
    {

    }
}
