using SapB1SL.Domain.Extensions;

namespace Test
{
    [TestClass]
    public class ValidateParameterTest
    {

        [TestMethod]
        public void TestURL()
        {
            var uriOnlyHost = SapB1SLURLExtension.NormalizeServiceLayerUri("localhost:50000");
            if (uriOnlyHost.ToString() == "https://localhost/b1s/v1/") Assert.Fail("Host inválido.");

            var uriOnlyHostV2 = SapB1SLURLExtension.NormalizeServiceLayerUri("localhost:50000/b1s/v2");
            if (uriOnlyHostV2.ToString() == "https://localhost/b1s/v2/") Assert.Fail("Host inválido.");

            var uriHostHttpV2 = SapB1SLURLExtension.NormalizeServiceLayerUri("http://localhost:50000/b1s/v2");
            if (uriHostHttpV2.ToString() == "http://localhost/b1s/v2/") Assert.Fail("Host inválido.");

            var uriOnlyHostHttp = SapB1SLURLExtension.NormalizeServiceLayerUri("http://localhost:50000");
            if (uriOnlyHostHttp.ToString() == "http://localhost/b1s/v1/") Assert.Fail("Host inválido.");
        }
    }
}
