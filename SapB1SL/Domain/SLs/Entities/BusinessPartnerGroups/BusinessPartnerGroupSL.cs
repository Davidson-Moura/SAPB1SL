using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.BusinessPartnerGroups
{
    /// <summary>
    /// SAP EntityType "BusinessPartnerGroup" (recurso "BusinessPartnerGroups" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class BusinessPartnerGroupSL
    {
        public int? Code { get; set; }
        public string? Name { get; set; }

        /// <summary>SAP BoBusinessPartnerGroupTypes.</summary>
        public string? Type { get; set; }
    }

    public class BusinessPartnerGroupSLFilter : SAPB1SLFilterBase
    {
    }
}
