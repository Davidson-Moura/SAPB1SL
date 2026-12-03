using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.MultiLanguageTranslations
{
    /// <summary>
    /// SAP EntityType "MultiLanguageTranslation" (recurso "MultiLanguageTranslations" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: TranslationsInUserLanguage.
    /// </summary>
    public class MultiLanguageTranslationSL
    {
        public int? Numerator { get; set; }
        public string? TableName { get; set; }
        public string? FieldAlias { get; set; }
        public string? PrimaryKeyofobject { get; set; }
    }
    public class MultiLanguageTranslationSLFilter : SAPB1SLFilterBase
    {

    }
}
