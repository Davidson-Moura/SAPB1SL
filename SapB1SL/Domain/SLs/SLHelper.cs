using SapB1SL.Domain.SLs.Entities.Enums;

namespace SapB1SL.Domain.SLs
{
    public static class SLHelper
    {
        public static string GetEntityNameBySQL(string b1ObjectCode) => GetEntityName(int.TryParse(b1ObjectCode, out int o) ? o : 0);
        public static string GetEntityName(int b1ObjectCode) => GetEntityName((B1ObjectEnum)b1ObjectCode);
        public static string GetEntityName(B1ObjectEnum b1ObjectEnum)
        {
            return b1ObjectEnum switch
            {
                B1ObjectEnum.Invoices => "Nota fiscal de saída",
                B1ObjectEnum.SaleOrders => "Pedidos de venda",
                B1ObjectEnum.PurchaseInvoices => "Nota fiscal de entrada",
                B1ObjectEnum.PurchaseOrders => "Pedidos de compra",
                B1ObjectEnum.DownPayments => "Adiantamento do cliente",
                B1ObjectEnum.PurchaseDownPayments => "Adiantamento ao fornecedor",
                B1ObjectEnum.JournalEntries => "Lançamento contábil",
                B1ObjectEnum.IncomingPayments => "Contas a receber",
                B1ObjectEnum.VendorPayments => "Contas a pagar",
                B1ObjectEnum.CreditNotes => "Notas de Crédito",
                _ => throw new ArgumentOutOfRangeException(nameof(b1ObjectEnum), $"Not expected B1ObjectEnum value: {b1ObjectEnum}"),
            };
        }
    }
}
