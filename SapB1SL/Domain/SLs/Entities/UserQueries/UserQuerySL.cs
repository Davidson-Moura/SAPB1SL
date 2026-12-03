using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.UserQueries
{
    /// <summary>
    /// SAP EntityType "UserQuery" (recurso "UserQueries" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class UserQuerySL
    {
        public int? InternalKey { get; set; }
        public int? QueryCategory { get; set; }
        public string? QueryDescription { get; set; }
        public string? Query { get; set; }
        public string? ProcedureAlias { get; set; }
        public string? ProcedureName { get; set; }

        /// <summary>SAP UserQueryTypeEnum.</summary>
        public string? QueryType { get; set; }

        public string? MenuCaption { get; set; }
        public int? ParentMenuID { get; set; }
        public int? MenuPosition { get; set; }
        public string? MenuUniqueID { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? EnableMenuEntry { get; set; }
    }

    public class UserQuerySLFilter : SAPB1SLFilterBase
    {
    }
}
