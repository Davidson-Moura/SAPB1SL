using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.CreditCards
{
    /// <summary>
    /// SAP EntityType "CreditCard" (recurso "CreditCards" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class CreditCardSL
    {
        public int? CreditCardCode { get; set; }
        public string? CreditCardName { get; set; }
        public string? GLAccount { get; set; }
        public string? Telephone { get; set; }
        public string? CompanyID { get; set; }
        public string? CountryCode { get; set; }
    }

    public class CreditCardSLFilter : SAPB1SLFilterBase
    {
    }
}
