using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Territories
{
    /// <summary>
    /// SAP EntityType "Territory" (recurso "Territories" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class TerritorySL
    {
        public int? TerritoryID { get; set; }
        public string? Description { get; set; }
        public int? LocationIndex { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Inactive { get; set; }
        public int? Parent { get; set; }
    }

    public class TerritorySLFilter : SAPB1SLFilterBase
    {
    }
}
