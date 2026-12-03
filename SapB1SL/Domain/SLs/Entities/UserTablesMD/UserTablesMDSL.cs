using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.UserTablesMD
{
    /// <summary>
    /// SAP EntityType "UserTablesMD" (recurso "UserTablesMD" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class UserTablesMDSL
    {
        public string? TableName { get; set; }
        public string? TableDescription { get; set; }

        /// <summary>SAP BoUTBTableType.</summary>
        public string? TableType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Archivable { get; set; }
        public string? ArchiveDateField { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DisplayMenu { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ApplyAuthorization { get; set; }
    }

    public class UserTablesMDSLFilter : SAPB1SLFilterBase
    {
    }
}
