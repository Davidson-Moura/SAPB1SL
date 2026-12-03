using SapB1SL.Domain.SLs.Entities.Enums;

namespace SapB1SL.Domain.SLs.Models.Connections
{
    public sealed record SLLoginParameters(
        string URL,
        string CompanyDB,
        string UserName,
        bool SLL_Only = false,
        SLSuppLangEnum Language = SLSuppLangEnum.ln_Null
    )
    {
        private SLSessionKey? _key;
        internal SLSessionKey Key {
            get
            {
                _key ??= new SLSessionKey(this.URL, this.CompanyDB, this.UserName, this.Language);
                return _key.Value;
            }
        }
        private string _password = string.Empty;
        public string Password { get => "*****"; set => _password = value; }
        internal string GetPassword() => _password;

        public void Validate()
        {
            if (string.IsNullOrEmpty(URL)) throw new Exception("URL inválida.");
            if (string.IsNullOrEmpty(CompanyDB)) throw new Exception("Base de dados inválida.");
            if (string.IsNullOrEmpty(UserName)) throw new Exception("Usuário inválida.");
            if (string.IsNullOrEmpty(_password)) throw new Exception("Senha inválida.");
        }
    };
}
