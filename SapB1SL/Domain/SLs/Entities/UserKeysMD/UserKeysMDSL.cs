using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.UserKeysMD
{
    /// <summary>
    /// SAP EntityType "UserKeysMD" (recurso "UserKeysMD" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: UserKeysMD_Element.
    /// </summary>
    public class UserKeysMDSL
    {
        public string? TableName { get; set; }
        public int? KeyIndex { get; set; }
        public string? KeyName { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Unique { get; set; }
    }

    public class UserKeysMDSLFilter : SAPB1SLFilterBase
    {
    }
}
