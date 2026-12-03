using SapB1SL.Domain.SLs.Models.Connections;

namespace Test
{
    /// <summary>
    /// Configuração centralizada dos testes de integração contra uma Service Layer real.
    /// Ajuste os valores abaixo para o seu ambiente (URL, credenciais, ItemCode e parceiro de
    /// negócios existentes) antes de rodar os testes que dependem de conexão — eles usam
    /// Assert.Inconclusive quando o servidor configurado aqui não está acessível.
    /// </summary>
    public static class TestConfig
    {
        public const string Url = "Imagine:50000";
        public const string CompanyDB = "Imagine";
        public const string UserName = "manager";
        public const string Password = "sap@123";
        public const bool SllOnly = false;

        /// <summary>Código de um item existente no ambiente de teste (usado em DocumentLines).</summary>
        public const string ItemCode = "1";

        /// <summary>Código de um parceiro de negócios (cliente/fornecedor) existente, usado para filtrar Documents.</summary>
        public const string Partner = "1";

        /// <summary>
        /// Liga os testes que criam/alteram/cancelam/removem registros reais no ambiente configurado
        /// acima (Add/Update/Remove/Cancel). Desligado por padrão — esses testes ficam
        /// Assert.Inconclusive até você mudar para true deliberadamente, para que `dotnet test`
        /// nunca mute sua base sem essa decisão explícita.
        /// </summary>
        public const bool AllowWriteTests = true;

        public static SLLoginParameters LoginParameters => new(Url, CompanyDB, UserName, SllOnly) { Password = Password };
        public static SLLoginParameters InvalidLoginParameters => new(Url, CompanyDB, UserName, SllOnly) { Password = "Error" };
    }
}
