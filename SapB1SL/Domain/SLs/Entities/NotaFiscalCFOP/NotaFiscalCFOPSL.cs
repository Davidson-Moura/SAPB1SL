using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.NotaFiscalCFOP
{
    /// <summary>
    /// SAP EntityType "NotaFiscalCFOP" (recurso "NotaFiscalCFOP" da Service Layer). Fidelidade total
    /// às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas ainda: nenhuma.
    /// </summary>
    public class NotaFiscalCFOPSL
    {
        public int? ID { get; set; }
        public string? Description { get; set; }
        public string? Code { get; set; }
        public string? Application { get; set; }
    }

    public class NotaFiscalCFOPSLFilter : SAPB1SLFilterBase
    {
    }
}
