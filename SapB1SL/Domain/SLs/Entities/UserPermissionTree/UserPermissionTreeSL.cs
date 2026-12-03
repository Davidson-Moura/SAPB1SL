using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.UserPermissionTree
{
    /// <summary>
    /// SAP EntityType "UserPermissionTree" (recurso "UserPermissionTree" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: UserPermissionForm.
    /// </summary>
    public class UserPermissionTreeSL
    {
        public int? UserSignature { get; set; }
        public int? DisplayOrder { get; set; }
        public string? PermissionID { get; set; }

        /// <summary>SAP BoUPTOptions.</summary>
        public string? Options { get; set; }
        public string? Name { get; set; }
        public int? Levels { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IsItem { get; set; }
        public string? ParentID { get; set; }
    }

    public class UserPermissionTreeSLFilter : SAPB1SLFilterBase
    {
    }
}
