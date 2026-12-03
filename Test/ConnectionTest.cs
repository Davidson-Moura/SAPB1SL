using SapB1SL.Domain.Exceptions;
using SapB1SL.Infra.SLs;

namespace Test
{
    [TestClass]
    public sealed class ConnectionTest
    {
        [AssemblyInitialize]
        public static void AssemblyInit(TestContext context)
        {
            // This method is called once for the test assembly, before any tests are run.
        }

        [AssemblyCleanup]
        public static void AssemblyCleanup()
        {
            // This method is called once for the test assembly, after all tests are run.
        }

        
        [ClassInitialize]
        public static void ClassInit(TestContext context)
        {
            // This method is called once for the test class, before any tests of the class are run.
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            // This method is called once for the test class, after all tests of the class are run.
        }

        [TestInitialize]
        public void TestInit()
        {
            // This method is called before each test method.
        }

        [TestCleanup]
        public void TestCleanup()
        {
            // This method is called after each test method.
        }

        private SapB1SL.Domain.SLs.Models.Connections.SLLoginParameters parameter = TestConfig.LoginParameters;
        private SapB1SL.Domain.SLs.Models.Connections.SLLoginParameters parameterInvalid = TestConfig.InvalidLoginParameters;

        [TestMethod]
        public async Task TestConnection()
        {
            SLConnection connection = new SLConnection(parameter);
            await connection.Test(parameter);
        }
        [TestMethod]
        public async Task TestConnectionWithError()
        {
            SLConnection connection = new SLConnection(parameterInvalid);
            Func<Task> func = () => connection.Test(parameterInvalid);
            var exceptions = await Assert.ThrowsAsync<SAP_B1_SLException>(func, "Não ocorreu erro em um login inválido.");
        }
    }
}