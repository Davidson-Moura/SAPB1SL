using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.ActivityStatuses
{
    /// <summary>
    /// SAP EntityType "ActivityStatus" (recurso "ActivityStatuses" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class ActivityStatusSL
    {
        public string? StatusDescription { get; set; }
        public int? StatusId { get; set; }
        public string? StatusName { get; set; }
    }

    public class ActivityStatusSLFilter : SAPB1SLFilterBase
    {
    }
}
