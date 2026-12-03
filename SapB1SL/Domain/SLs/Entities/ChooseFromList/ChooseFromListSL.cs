using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.ChooseFromList
{
    /// <summary>
    /// SAP EntityType "ChooseFromList" (recurso "ChooseFromList" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: ChooseFromList_Line.
    /// </summary>
    public class ChooseFromListSL
    {
        public string? ObjectName { get; set; }
    }

    public class ChooseFromListSLFilter : SAPB1SLFilterBase
    {
    }
}
