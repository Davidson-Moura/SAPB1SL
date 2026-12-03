using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.LocalEra
{
    /// <summary>
    /// SAP EntityType "LocalEra" (recurso "LocalEra" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class LocalEraSL
    {
        public string? EraName { get; set; }
        public DateTime? StartDate { get; set; }
        public string? Code { get; set; }
    }

    public class LocalEraSLFilter : SAPB1SLFilterBase
    {

    }
}
