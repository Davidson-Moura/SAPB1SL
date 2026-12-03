using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.DynamicSystemStrings
{
    /// <summary>
    /// SAP EntityType "DynamicSystemString" (recurso "DynamicSystemStrings" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class DynamicSystemStringSL
    {
        public string? FormID { get; set; }
        public string? ItemID { get; set; }
        public string? ColumnID { get; set; }
        public string? ItemString { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IsBold { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IsItalics { get; set; }
    }

    public class DynamicSystemStringSLFilter : SAPB1SLFilterBase
    {
    }
}
