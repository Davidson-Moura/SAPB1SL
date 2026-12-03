using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.ActivityLocations
{
    /// <summary>
    /// SAP EntityType "ActivityLocation" (recurso "ActivityLocations" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class ActivityLocationSL
    {
        public int? Code { get; set; }
        public string? Name { get; set; }
    }

    public class ActivityLocationSLFilter : SAPB1SLFilterBase
    {
    }
}
