using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Relationships
{
    /// <summary>
    /// SAP EntityType "Relationship" (recurso "Relationships" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class RelationshipSL
    {
        public string? RelationshipDescription { get; set; }
        public int? RelationshipCode { get; set; }
    }
    public class RelationshipSLFilter : SAPB1SLFilterBase
    {

    }
}
