using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.UserFieldsMD
{
    /// <summary>
    /// SAP EntityType "UserFieldMD" (recurso "UserFieldsMD" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: ValidValueMD.
    /// </summary>
    public class UserFieldMDSL
    {
        public string? Name { get; set; }

        /// <summary>SAP BoFieldTypes.</summary>
        public string? Type { get; set; }
        public int? Size { get; set; }
        public string? Description { get; set; }

        /// <summary>SAP BoFldSubTypes.</summary>
        public string? SubType { get; set; }
        public string? LinkedTable { get; set; }
        public string? DefaultValue { get; set; }
        public string? TableName { get; set; }
        public int? FieldID { get; set; }
        public int? EditSize { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Mandatory { get; set; }
        public string? LinkedUDO { get; set; }

        /// <summary>SAP UDFLinkedSystemObjectTypesEnum.</summary>
        public string? LinkedSystemObject { get; set; }
    }

    public class UserFieldMDSLFilter : SAPB1SLFilterBase
    {

    }
}
