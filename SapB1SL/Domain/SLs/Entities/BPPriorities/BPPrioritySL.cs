using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.BPPriorities
{
    /// <summary>
    /// SAP EntityType "BPPriority" (recurso "BPPriorities" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class BPPrioritySL
    {
        public int? Priority { get; set; }
        public string? PriorityDescription { get; set; }
    }
    public class BPPrioritySLFilter : SAPB1SLFilterBase
    {

    }
}
