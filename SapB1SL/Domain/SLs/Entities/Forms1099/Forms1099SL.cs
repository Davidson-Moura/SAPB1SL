using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Forms1099
{
    /// <summary>
    /// SAP EntityType "Forms1099" (recurso "Forms1099" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: Boxes1099.
    /// </summary>
    public class Forms1099SL
    {
        public int? FormCode { get; set; }
        public string? Form1099 { get; set; }
    }

    public class Forms1099SLFilter : SAPB1SLFilterBase
    {
    }
}
