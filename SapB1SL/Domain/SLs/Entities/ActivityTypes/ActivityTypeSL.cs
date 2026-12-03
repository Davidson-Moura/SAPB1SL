using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.ActivityTypes
{
    /// <summary>
    /// SAP EntityType "ActivityType" (recurso "ActivityTypes" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class ActivityTypeSL
    {
        public int? Code { get; set; }
        public string? Name { get; set; }
    }

    public class ActivityTypeSLFilter : SAPB1SLFilterBase
    {
    }
}
