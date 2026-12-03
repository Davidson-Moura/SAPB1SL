namespace SapB1SL.Domain.SLs.Entities.Enums
{
    /// <summary>
    /// SAP BoObjectTypes — subconjunto usado em Document.DocObjectCode para os recursos de documento
    /// cobertos por esta lib (Invoices, Orders, PurchaseInvoices, PurchaseOrders, DownPayments,
    /// PurchaseDownPayments). Note que é uma representação em string do mesmo conceito de
    /// B1ObjectEnum (que usa os códigos numéricos do objeto).
    /// </summary>
    public struct SLDocumentObjectType
    {
        public const string Invoices = "oInvoices";
        public const string Orders = "oOrders";
        public const string PurchaseInvoices = "oPurchaseInvoices";
        public const string PurchaseOrders = "oPurchaseOrders";
        public const string DownPayments = "oDownPayments";
        public const string PurchaseDownPayments = "oPurchaseDownPayments";
    }
}
