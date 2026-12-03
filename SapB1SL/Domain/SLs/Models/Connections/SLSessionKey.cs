using SapB1SL.Domain.SLs.Entities.Enums;

namespace SapB1SL.Domain.SLs.Models.Connections
{
    internal readonly record struct SLSessionKey(
        string URL,
        string CompanyDB,
        string UserName,
        SLSuppLangEnum Language
    );
}
