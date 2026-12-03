namespace SapB1SL.Domain.SLs.Entities.Enums
{
    /// <summary>SAP BoDocumentTypes — indica se o documento é de itens (estoque) ou de serviço.</summary>
    public struct SLDocumentType
    {
        public const string Items = "dDocument_Items";
        public const string Service = "dDocument_Service";
    }
}
