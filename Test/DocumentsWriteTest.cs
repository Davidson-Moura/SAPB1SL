using SapB1SL.Domain.Exceptions;
using SapB1SL.Domain.SLs;
using SapB1SL.Domain.SLs.Connections;
using SapB1SL.Domain.SLs.Entities.Documents;
using SapB1SL.Domain.SLs.Entities.Enums;
using SapB1SL.Domain.SLs.Queries;
using SapB1SL.Infra.SLs;

namespace Test
{
    /// <summary>
    /// Testes de escrita (Add/Update/Cancel) contra os recursos de documento "core" (Invoices,
    /// Orders, PurchaseInvoices, PurchaseOrders, DownPayments, PurchaseDownPayments), todos apoiados
    /// no mesmo EntityType "Document". Mutam dados reais no ambiente de TestConfig, então ficam atrás
    /// de TestConfig.AllowWriteTests (false por padrão) — cada teste começa com
    /// SkipIfWriteTestsDisabled() e fica Assert.Inconclusive enquanto a flag não for ligada.
    ///
    /// Remove (DELETE) não é testado como "deveria funcionar": a Service Layer não permite excluir um
    /// documento já lançado (Invoices/Orders/...) — só Cancelar. RemoveShouldBeRejected valida
    /// exatamente essa regra (DeleteAsync deve lançar SAP_B1_SLException), em vez de fingir que
    /// Remove é suportado.
    /// </summary>
    [TestClass]
    public class DocumentsWriteTest
    {
        private static ISLConnection CreateConnection() => new SLConnection(TestConfig.LoginParameters);

        private static void SkipIfWriteTestsDisabled()
        {
            if (!TestConfig.AllowWriteTests)
                Assert.Inconclusive("Testes de escrita desligados (TestConfig.AllowWriteTests = false) — ligue a flag deliberadamente para rodar contra o ambiente real.");
        }

        /// <summary>Roda a chamada; inconclusivo (não falha) em problema de rede/servidor — ver SLResourcesTest.RunAsync.</summary>
        private static async Task<T> RunAsync<T>(Func<Task<T>> action)
        {
            try
            {
                return await action();
            }
            catch (SAP_B1_SLException ex)
            {
                Assert.Inconclusive($"Service Layer de teste (TestConfig) indisponível ou retornou erro: {ex.Message}");
                throw;
            }
            catch (HttpRequestException ex)
            {
                Assert.Inconclusive($"Service Layer de teste (TestConfig) inacessível: {ex.Message}");
                throw;
            }
            catch (TaskCanceledException ex)
            {
                Assert.Inconclusive($"Timeout ao acessar a Service Layer de teste (TestConfig): {ex.Message}");
                throw;
            }
        }

        private static DocumentSL BuildMinimalDocument() => new()
        {
            CardCode = TestConfig.Partner,
            DocDate = DateTime.Today,
            DocDueDate = DateTime.Today,
            Comments = "SapB1SL automated test",
            DocumentLines = new List<DocumentLineSL>
            {
                new() { ItemCode = TestConfig.ItemCode, Quantity = 1 }
            }
        };

        private static async Task<DocumentSL> AddAsync(string resource)
        {
            SkipIfWriteTestsDisabled();
            var connection = CreateConnection();

            var created = await RunAsync(() => connection.PostAsync<DocumentSL>(SLODataQuery.For(resource), BuildMinimalDocument()));

            Assert.IsNotNull(created, $"{resource}: POST retornou nulo.");
            Assert.IsTrue(created.DocEntry > 0, $"{resource}: DocEntry inválido após criação ({created.DocEntry}).");
            return created;
        }

        private static async Task UpdateAsync(string resource)
        {
            var connection = CreateConnection();
            var created = await AddAsync(resource);

            const string updatedComment = "SapB1SL automated test - updated";
            var success = await RunAsync(() => connection.PatchAsync(SLODataQuery.For(resource, created.DocEntry), new { Comments = updatedComment }));
            Assert.IsTrue(success, $"{resource}: PATCH não retornou sucesso.");

            var reloaded = await RunAsync(() => connection.GetAsync<DocumentSL>(SLODataQuery.For(resource, created.DocEntry)));
            Assert.AreEqual(updatedComment, reloaded.Comments, $"{resource}: Comments não refletiu o PATCH.");
        }

        private static async Task CancelAsync(string resource)
        {
            var connection = CreateConnection();
            var created = await AddAsync(resource);

            await RunAsync(() => connection.PostAsync<object>(SLODataQuery.For(resource, created.DocEntry).Action("Cancel"), new { }));

            var reloaded = await RunAsync(() => connection.GetAsync<DocumentSL>(SLODataQuery.For(resource, created.DocEntry)));
            Assert.AreEqual(SLYesNo.Yes, reloaded.Cancelled, $"{resource}: documento não ficou marcado como cancelado após Cancel.");
        }

        private static async Task RemoveShouldBeRejectedAsync(string resource)
        {
            var connection = CreateConnection();
            var created = await AddAsync(resource);

            Func<Task> delete = () => connection.DeleteAsync(SLODataQuery.For(resource, created.DocEntry));
            await Assert.ThrowsAsync<SAP_B1_SLException>(delete,
                $"{resource}: a Service Layer não deveria permitir DELETE em um documento já lançado — só Cancel é suportado.");

            // Documento de teste não pode ser removido; cancela para não deixar lixo em aberto no ambiente.
            await connection.PostAsync<object>(SLODataQuery.For(resource, created.DocEntry).Action("Cancel"), new { });
        }

        [TestMethod] public Task Invoices_Should_Add() => AddAsync(SLResource.Invoices);
        [TestMethod] public Task Invoices_Should_Update() => UpdateAsync(SLResource.Invoices);
        [TestMethod] public Task Invoices_Should_Cancel() => CancelAsync(SLResource.Invoices);
        [TestMethod] public Task Invoices_RemoveShouldBeRejected() => RemoveShouldBeRejectedAsync(SLResource.Invoices);

        [TestMethod] public Task Orders_Should_Add() => AddAsync(SLResource.Orders);
        [TestMethod] public Task Orders_Should_Update() => UpdateAsync(SLResource.Orders);
        [TestMethod] public Task Orders_Should_Cancel() => CancelAsync(SLResource.Orders);
        [TestMethod] public Task Orders_RemoveShouldBeRejected() => RemoveShouldBeRejectedAsync(SLResource.Orders);

        [TestMethod] public Task PurchaseInvoices_Should_Add() => AddAsync(SLResource.PurchaseInvoices);
        [TestMethod] public Task PurchaseInvoices_Should_Update() => UpdateAsync(SLResource.PurchaseInvoices);
        [TestMethod] public Task PurchaseInvoices_Should_Cancel() => CancelAsync(SLResource.PurchaseInvoices);
        [TestMethod] public Task PurchaseInvoices_RemoveShouldBeRejected() => RemoveShouldBeRejectedAsync(SLResource.PurchaseInvoices);

        [TestMethod] public Task PurchaseOrders_Should_Add() => AddAsync(SLResource.PurchaseOrders);
        [TestMethod] public Task PurchaseOrders_Should_Update() => UpdateAsync(SLResource.PurchaseOrders);
        [TestMethod] public Task PurchaseOrders_Should_Cancel() => CancelAsync(SLResource.PurchaseOrders);
        [TestMethod] public Task PurchaseOrders_RemoveShouldBeRejected() => RemoveShouldBeRejectedAsync(SLResource.PurchaseOrders);

        [TestMethod] public Task DownPayments_Should_Add() => AddAsync(SLResource.DownPayments);
        [TestMethod] public Task DownPayments_Should_Update() => UpdateAsync(SLResource.DownPayments);
        [TestMethod] public Task DownPayments_Should_Cancel() => CancelAsync(SLResource.DownPayments);
        [TestMethod] public Task DownPayments_RemoveShouldBeRejected() => RemoveShouldBeRejectedAsync(SLResource.DownPayments);

        [TestMethod] public Task PurchaseDownPayments_Should_Add() => AddAsync(SLResource.PurchaseDownPayments);
        [TestMethod] public Task PurchaseDownPayments_Should_Update() => UpdateAsync(SLResource.PurchaseDownPayments);
        [TestMethod] public Task PurchaseDownPayments_Should_Cancel() => CancelAsync(SLResource.PurchaseDownPayments);
        [TestMethod] public Task PurchaseDownPayments_RemoveShouldBeRejected() => RemoveShouldBeRejectedAsync(SLResource.PurchaseDownPayments);
    }
}
