using System.Globalization;

namespace SapB1SL.Domain.SLs.Entities.Enums
{
    public enum SLSuppLangEnum
    {
        ln_Null = 0,
        ln_Hebrew = 1,
        ln_Spanish_Ar = 2,
        ln_English = 3,
        ln_Polish = 5,
        ln_English_Sg = 6,
        ln_Spanish_Pa = 7,
        ln_English_Gb = 8,
        ln_German = 9,
        ln_Serbian = 10,
        ln_Danish = 11,
        ln_Norwegian = 12,
        ln_Italian = 13,
        ln_Hungarian = 14,
        ln_Chinese = 15,
        ln_Dutch = 16,
        ln_Finnish = 17,
        ln_Greek = 18,
        ln_Portuguese = 19,
        ln_Swedish = 20,
        ln_English_Cy = 21,
        ln_French = 22,
        ln_Spanish = 23,
        ln_Russian = 24,
        ln_Spanish_La = 25,
        ln_Czech_Cz = 26,
        ln_Slovak_Sk = 27,
        ln_Korean_Kr = 28,
        ln_Portuguese_Br = 29,
        ln_Japanese_Jp = 30,
        ln_Turkish_Tr = 31,
        ln_Arabic = 32,
        ln_Ukrainian = 33,
        ln_TrdtnlChinese_Hk = 35
    }
    public struct SLSuppLang
    {
        public CultureInfo ToCulture(SLSuppLangEnum lngEnum)
        {
            switch (lngEnum)
            {
                case SLSuppLangEnum.ln_Hebrew:
                    return new CultureInfo("he-IL");
                case SLSuppLangEnum.ln_Spanish_Ar:
                    return new CultureInfo("es-AR");
                case SLSuppLangEnum.ln_English:
                    return new CultureInfo("en-US");
                case SLSuppLangEnum.ln_Polish:
                    return new CultureInfo("pl-PL");
                case SLSuppLangEnum.ln_English_Sg:
                    return new CultureInfo("en-SG");
                case SLSuppLangEnum.ln_Spanish_Pa:
                    return new CultureInfo("es-PA");
                case SLSuppLangEnum.ln_English_Gb:
                    return new CultureInfo("en-GB");
                case SLSuppLangEnum.ln_German:
                    return new CultureInfo("de-DE");
                case SLSuppLangEnum.ln_Serbian:
                    return new CultureInfo("sr-RS");
                case SLSuppLangEnum.ln_Danish:
                    return new CultureInfo("da-DK");
                case SLSuppLangEnum.ln_Norwegian:
                    return new CultureInfo("nb-NO");
                case SLSuppLangEnum.ln_Italian:
                    return new CultureInfo("it-IT");
                case SLSuppLangEnum.ln_Hungarian:
                    return new CultureInfo("hu-HU");
                case SLSuppLangEnum.ln_Chinese:
                    return new CultureInfo("zh-CN");
                case SLSuppLangEnum.ln_Dutch:
                    return new CultureInfo("nl-NL");
                case SLSuppLangEnum.ln_Finnish:
                    return new CultureInfo("fi-FI");
                case SLSuppLangEnum.ln_Greek:
                    return new CultureInfo("el-GR");
                case SLSuppLangEnum.ln_Portuguese:
                    return new CultureInfo("pt-PT");
                case SLSuppLangEnum.ln_Swedish:
                    return new CultureInfo("sv-SE");
                case SLSuppLangEnum.ln_English_Cy:
                    return new CultureInfo("en-CY");
                case SLSuppLangEnum.ln_French:
                    return new CultureInfo("fr-FR");
                case SLSuppLangEnum.ln_Spanish:
                    return new CultureInfo("es-ES");
                case SLSuppLangEnum.ln_Russian:
                    return new CultureInfo("ru-RU");
                case SLSuppLangEnum.ln_Spanish_La:
                    return new CultureInfo("es-419");
                case SLSuppLangEnum.ln_Czech_Cz:
                    return new CultureInfo("cs-CZ");
                case SLSuppLangEnum.ln_Slovak_Sk:
                    return new CultureInfo("sk-SK");
                case SLSuppLangEnum.ln_Korean_Kr:
                    return new CultureInfo("ko-KR");
                case SLSuppLangEnum.ln_Portuguese_Br:
                    return new CultureInfo("pt-BR");
                case SLSuppLangEnum.ln_Japanese_Jp:
                    return new CultureInfo("ja-JP");
                case SLSuppLangEnum.ln_Turkish_Tr:
                    return new CultureInfo("tr-TR");
                case SLSuppLangEnum.ln_Arabic:
                    return new CultureInfo("ar-SA");
                case SLSuppLangEnum.ln_Ukrainian:
                    return new CultureInfo("uk-UA");
                case SLSuppLangEnum.ln_TrdtnlChinese_Hk:
                    return new CultureInfo("zh-HK");
                case SLSuppLangEnum.ln_Null:
                default:
                    return CultureInfo.InvariantCulture;
            }
        }

        public SLSuppLangEnum ToEnum(CultureInfo cultureInfo)
        {
            if (cultureInfo is null) return SLSuppLangEnum.ln_Null;

            switch (cultureInfo.Name)
            {
                case "he-IL":
                case "he":
                    return SLSuppLangEnum.ln_Hebrew;
                case "es-AR":
                    return SLSuppLangEnum.ln_Spanish_Ar;
                case "en-US":
                case "en":
                    return SLSuppLangEnum.ln_English;
                case "pl-PL":
                case "pl":
                    return SLSuppLangEnum.ln_Polish;
                case "en-SG":
                    return SLSuppLangEnum.ln_English_Sg;
                case "es-PA":
                    return SLSuppLangEnum.ln_Spanish_Pa;
                case "en-GB":
                    return SLSuppLangEnum.ln_English_Gb;
                case "de-DE":
                case "de":
                    return SLSuppLangEnum.ln_German;
                case "sr-RS":
                case "sr-Cyrl-RS":
                case "sr-Latn-RS":
                case "sr":
                    return SLSuppLangEnum.ln_Serbian;
                case "da-DK":
                case "da":
                    return SLSuppLangEnum.ln_Danish;
                case "nb-NO":
                case "no":
                case "nb":
                    return SLSuppLangEnum.ln_Norwegian;
                case "it-IT":
                case "it":
                    return SLSuppLangEnum.ln_Italian;
                case "hu-HU":
                case "hu":
                    return SLSuppLangEnum.ln_Hungarian;
                case "zh-CN":
                case "zh-Hans":
                case "zh":
                    return SLSuppLangEnum.ln_Chinese;
                case "nl-NL":
                case "nl":
                    return SLSuppLangEnum.ln_Dutch;
                case "fi-FI":
                case "fi":
                    return SLSuppLangEnum.ln_Finnish;
                case "el-GR":
                case "el":
                    return SLSuppLangEnum.ln_Greek;
                case "pt-PT":
                case "pt":
                    return SLSuppLangEnum.ln_Portuguese;
                case "sv-SE":
                case "sv":
                    return SLSuppLangEnum.ln_Swedish;
                case "en-CY":
                    return SLSuppLangEnum.ln_English_Cy;
                case "fr-FR":
                case "fr":
                    return SLSuppLangEnum.ln_French;
                case "es-ES":
                case "es":
                    return SLSuppLangEnum.ln_Spanish;
                case "ru-RU":
                case "ru":
                    return SLSuppLangEnum.ln_Russian;
                case "es-419":
                    return SLSuppLangEnum.ln_Spanish_La;
                case "cs-CZ":
                case "cs":
                    return SLSuppLangEnum.ln_Czech_Cz;
                case "sk-SK":
                case "sk":
                    return SLSuppLangEnum.ln_Slovak_Sk;
                case "ko-KR":
                case "ko":
                    return SLSuppLangEnum.ln_Korean_Kr;
                case "pt-BR":
                    return SLSuppLangEnum.ln_Portuguese_Br;
                case "ja-JP":
                case "ja":
                    return SLSuppLangEnum.ln_Japanese_Jp;
                case "tr-TR":
                case "tr":
                    return SLSuppLangEnum.ln_Turkish_Tr;
                case "ar-SA":
                case "ar":
                    return SLSuppLangEnum.ln_Arabic;
                case "uk-UA":
                case "uk":
                    return SLSuppLangEnum.ln_Ukrainian;
                case "zh-HK":
                case "zh-Hant-HK":
                    return SLSuppLangEnum.ln_TrdtnlChinese_Hk;
                default:
                    return SLSuppLangEnum.ln_Null;
            }
        }
    }
}
