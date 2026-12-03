using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Attachments2
{
    /// <summary>
    /// SAP EntityType "Attachments2" (recurso "Attachments2" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: Attachments2_Line.
    /// </summary>
    public class Attachments2SL
    {
        public int? AbsoluteEntry { get; set; }
    }

    public class Attachments2SLFilter : SAPB1SLFilterBase
    {

    }
}
