using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.UserObjectsMD
{
    /// <summary>
    /// SAP EntityType "UserObjectsMD" (recurso "UserObjectsMD" da Service Layer). Fidelidade total às
    /// propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas ainda: UserObjectMD_ChildTables,
    /// UserObjectMD_FindColumns, UserObjectMD_FormColumns, UserObjectMD_EnhancedFormColumns.
    /// </summary>
    public class UserObjectsMDSL
    {
        public string? TableName { get; set; }
        public string? Code { get; set; }
        public string? LogTableName { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CanCreateDefaultForm { get; set; }

        /// <summary>SAP BoUDOObjType.</summary>
        public string? ObjectType { get; set; }

        public string? ExtensionName { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CanCancel { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CanDelete { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CanLog { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ManageSeries { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CanFind { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CanYearTransfer { get; set; }

        public string? Name { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CanClose { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? OverwriteDllfile { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? UseUniqueFormType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CanArchive { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? MenuItem { get; set; }

        public string? MenuCaption { get; set; }
        public int? FatherMenuID { get; set; }
        public int? Position { get; set; }
        public string? MenuUID { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? EnableEnhancedForm { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? RebuildEnhancedForm { get; set; }

        public string? FormSRF { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ApplyAuthorization { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? PersonalDataProtection { get; set; }
    }

    public class UserObjectsMDSLFilter : SAPB1SLFilterBase
    {
    }
}
