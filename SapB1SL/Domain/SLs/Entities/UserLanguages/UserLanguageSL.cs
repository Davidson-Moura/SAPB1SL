using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.UserLanguages
{
    /// <summary>
    /// SAP EntityType "UserLanguage" (recurso "UserLanguages" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class UserLanguageSL
    {
        public int? Code { get; set; }
        public string? LanguageShortName { get; set; }
        public string? LanguageFullName { get; set; }
        public int? RelatedSystemLanguage { get; set; }
    }
    public class UserLanguageSLFilter : SAPB1SLFilterBase
    {

    }
}
