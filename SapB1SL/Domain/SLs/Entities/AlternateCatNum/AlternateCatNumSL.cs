using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.AlternateCatNum
{
    /// <summary>
    /// SAP EntityType "AlternateCatNum" (recurso "AlternateCatNum" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class AlternateCatNumSL
    {
        public string? ItemCode { get; set; }
        public string? CardCode { get; set; }
        public string? Substitute { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DisplayBPCatalogNumber { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IsDefault { get; set; }
        public string? Description { get; set; }
    }
    public class AlternateCatNumSLFilter : SAPB1SLFilterBase
    {

    }
}
