using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.FormattedSearches
{
    /// <summary>
    /// SAP EntityType "FormattedSearch" (recurso "FormattedSearches" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: UserValidValue, FieldID.
    /// </summary>
    public class FormattedSearchSL
    {
        public string? FormID { get; set; }
        public string? ItemID { get; set; }
        public string? ColumnID { get; set; }

        /// <summary>SAP BoFormattedSearchActionEnum.</summary>
        public string? Action { get; set; }
        public int? QueryID { get; set; }
        public int? Index { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Refresh { get; set; }
        public string? FieldID { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ForceRefresh { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ByField { get; set; }

        /// <summary>SAP FormattedSearchByFieldEnum.</summary>
        public string? ByFieldEx { get; set; }
    }

    public class FormattedSearchSLFilter : SAPB1SLFilterBase
    {
    }
}
