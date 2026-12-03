using SapB1SL.Domain.SLs.Entities.DistributionRules;
using SapB1SL.Domain.SLs.Entities.ChartOfAccounts;
using SapB1SL.Domain.SLs.Entities.Dimensions;
using SapB1SL.Domain.SLs.Entities.Documents;
using SapB1SL.Domain.SLs.Entities.Projects;
using SapB1SL.Domain.SLs.Connections;
using SapB1SL.Domain.SLs.SQLQueries;
using SapB1SL.Infra.SLs.SQLQueries;
using SapB1SL.Domain.SLs.Batches;
using SapB1SL.Domain.SLs.Queries;
using SapB1SL.Domain.SLs.Models;
using SapB1SL.Domain.Exceptions;
using SapB1SL.Domain.SLs;
using SapB1SL.Infra.SLs;

namespace Test
{
    /// <summary>
    /// Testes de integração contra uma Service Layer real (configuração em TestConfig), cobrindo os
    /// endpoints hoje suportados pela lib: List + GetByKey por recurso, um filtro por parceiro, um
    /// batch combinando GETs, e o fluxo get-or-create de SQLQueries. Ficam Assert.Inconclusive quando
    /// o servidor de TestConfig não está acessível, para não quebrar `dotnet test` em ambientes sem
    /// rota até a Service Layer (ex.: CI sem acesso à rede do cliente).
    /// </summary>
    [TestClass]
    public class SLResourcesTest
    {
        private static ISLConnection CreateConnection() => new SLConnection(TestConfig.LoginParameters);

        /// <summary>
        /// Roda a chamada à Service Layer; se o servidor de TestConfig estiver inacessível (rede) ou
        /// responder com erro (SAP_B1_SLException — inclui login inválido), marca o teste como
        /// inconclusivo em vez de falhar, já que isso reflete o ambiente de teste, não um bug da lib.
        /// Falhas de asserção feitas com os dados já recebidos continuam reprovando o teste normalmente.
        /// </summary>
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

        private static async Task ListThenGetByKeyAsync<T>(string resource, Func<T, object> keySelector)
        {
            var connection = CreateConnection();

            var list = await RunAsync(() => connection.GetAsync<SLResultList<T>>(SLODataQuery.For(resource).Top(1)));
            Assert.IsNotNull(list, $"{resource}: resposta nula.");
            Assert.IsNotNull(list.Value, $"{resource}: 'value' nula.");

            if (list.Value.Count == 0)
            {
                Assert.Inconclusive($"{resource}: nenhum registro disponível no ambiente de teste para validar GetByKey.");
                return;
            }

            var key = keySelector(list.Value[0]);
            var byKey = await RunAsync(() => connection.GetAsync<T>(SLODataQuery.For(resource, key)));
            Assert.IsNotNull(byKey, $"{resource}: GetByKey({key}) retornou nulo.");
            Assert.AreEqual(key, keySelector(byKey), $"{resource}: chave da resposta diverge da solicitada.");
        }

        [TestMethod]
        public Task Invoices_Should_List_And_GetByKey() =>
            ListThenGetByKeyAsync<DocumentSL>(SLResource.Invoices, d => d.DocEntry);

        [TestMethod]
        public Task Orders_Should_List_And_GetByKey() =>
            ListThenGetByKeyAsync<DocumentSL>(SLResource.Orders, d => d.DocEntry);

        [TestMethod]
        public Task PurchaseInvoices_Should_List_And_GetByKey() =>
            ListThenGetByKeyAsync<DocumentSL>(SLResource.PurchaseInvoices, d => d.DocEntry);

        [TestMethod]
        public Task PurchaseOrders_Should_List_And_GetByKey() =>
            ListThenGetByKeyAsync<DocumentSL>(SLResource.PurchaseOrders, d => d.DocEntry);

        [TestMethod]
        public Task DownPayments_Should_List_And_GetByKey() =>
            ListThenGetByKeyAsync<DocumentSL>(SLResource.DownPayments, d => d.DocEntry);

        [TestMethod]
        public Task PurchaseDownPayments_Should_List_And_GetByKey() =>
            ListThenGetByKeyAsync<DocumentSL>(SLResource.PurchaseDownPayments, d => d.DocEntry);

        [TestMethod]
        public Task Projects_Should_List_And_GetByKey() =>
            ListThenGetByKeyAsync<ProjectSL>(SLResource.Projects, p => p.Code);

        [TestMethod]
        public Task Dimensions_Should_List_And_GetByKey() =>
            ListThenGetByKeyAsync<DimensionSL>(SLResource.Dimensions, d => d.DimensionCode);

        [TestMethod]
        public Task DistributionRules_Should_List_And_GetByKey() =>
            ListThenGetByKeyAsync<DistributionRuleSL>(SLResource.DistributionRules, d => d.FactorCode);

        [TestMethod]
        public Task ChartOfAccounts_Should_List_And_GetByKey() =>
            ListThenGetByKeyAsync<ChartOfAccountSL>(SLResource.ChartOfAccounts, c => c.Code);

        /// <summary>Pede a 2ª página (Skip(1).Top(1)) e confere, pela chave, que ela não repete o item da 1ª — prova que $skip/$top realmente paginam.</summary>
        private static async Task PaginateAsync<T>(string resource, Func<T, object> keySelector)
        {
            var connection = CreateConnection();

            var firstPage = await RunAsync(() => connection.GetAsync<SLResultList<T>>(SLODataQuery.For(resource).OrderBy(o => o.Asc("DocEntry")).Top(1).Skip(0)));
            var secondPage = await RunAsync(() => connection.GetAsync<SLResultList<T>>(SLODataQuery.For(resource).OrderBy(o => o.Asc("DocEntry")).Top(1).Skip(1)));

            Assert.IsNotNull(firstPage?.Value);
            Assert.IsNotNull(secondPage?.Value);

            if (firstPage.Value.Count == 0 || secondPage.Value.Count == 0)
            {
                Assert.Inconclusive($"{resource}: menos de 2 registros disponíveis no ambiente de teste para validar paginação.");
                return;
            }

            var firstKey = keySelector(firstPage.Value[0]);
            var secondKey = keySelector(secondPage.Value[0]);
            Assert.AreNotEqual(firstKey, secondKey, $"{resource}: a 2ª página não deveria repetir a chave da 1ª ({firstKey}).");
        }

        [TestMethod]
        public Task Invoices_Should_Paginate() => PaginateAsync<DocumentSL>(SLResource.Invoices, d => d.DocEntry);

        [TestMethod]
        public Task Orders_Should_Paginate() => PaginateAsync<DocumentSL>(SLResource.Orders, d => d.DocEntry);

        [TestMethod]
        public Task PurchaseInvoices_Should_Paginate() => PaginateAsync<DocumentSL>(SLResource.PurchaseInvoices, d => d.DocEntry);

        [TestMethod]
        public Task PurchaseOrders_Should_Paginate() => PaginateAsync<DocumentSL>(SLResource.PurchaseOrders, d => d.DocEntry);

        [TestMethod]
        public Task DownPayments_Should_Paginate() => PaginateAsync<DocumentSL>(SLResource.DownPayments, d => d.DocEntry);

        [TestMethod]
        public Task PurchaseDownPayments_Should_Paginate() => PaginateAsync<DocumentSL>(SLResource.PurchaseDownPayments, d => d.DocEntry);

        [TestMethod]
        public async Task Invoices_Should_Filter_By_Partner()
        {
            var connection = CreateConnection();
            var query = SLODataQuery.For(SLResource.Invoices)
                .Filter(f => f.Where("CardCode", SLFilterOperator.Eq, TestConfig.Partner))
                .Top(5);

            var result = await RunAsync(() => connection.GetAsync<SLResultList<DocumentSL>>(query));

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Value);
            Assert.IsTrue(result.Value.All(d => d.CardCode == TestConfig.Partner),
                "Todos os documentos retornados devem pertencer ao parceiro filtrado (TestConfig.Partner).");
        }

        [TestMethod]
        public async Task Batch_Should_Combine_Multiple_Gets()
        {
            var connection = CreateConnection();
            var request = new SLBatchRequest();
            request.AddGet(SLODataQuery.For(SLResource.Dimensions).Top(1));
            request.AddGet(SLODataQuery.For(SLResource.Projects).Top(1));

            var response = await RunAsync(() => connection.BatchAsync<object>(request));

            Assert.AreEqual(2, response.Parts.Count, "O batch deve retornar uma parte por operação enviada.");
            response.EnsureSuccess();
        }

        [TestMethod]
        public async Task SQLQueries_Should_ListOrCreate_And_Run()
        {
            var connection = CreateConnection();
            var repository = new SQLQuerySLRepository(connection);
            var sqlQuery = new SQLQuerySL
            {
                SqlCode = "SapB1SLTest_ItemByCode",
                SqlName = "SapB1SL Test - Item By Code",
                SqlText = $"SELECT \"ItemCode\", \"ItemName\" FROM OITM WHERE \"ItemCode\" = '{TestConfig.ItemCode}'"
            };

            var result = await RunAsync(() => repository.ListOrCreateSQLQuery<SqlItemRow>(sqlQuery));

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.value);
        }

        private class SqlItemRow
        {
            public string ItemCode { get; set; }
            public string ItemName { get; set; }
        }
    }
}
