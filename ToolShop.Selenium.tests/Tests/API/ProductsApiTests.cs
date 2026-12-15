using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using NUnit.Framework;
using ToolShop.Selenium.tests.Config;

namespace ToolShop.Selenium.tests.Tests.API
{
    public class ProductsApiTests
    {
        private static readonly HttpClient Client = new HttpClient();

        [OneTimeTearDown]
        public static void Cleanup()
        {
            Client.Dispose();
        }

        [Test]
        [Category("Smoke")]
        [Category("Regression")]
        [Category("API")]
        public async Task Getproducts_ReturnsOkAndNonEmpltyList()
        {
            string productsApiUrl = $"{TestSettings.ApiUrl.TrimEnd('/')}/products";
            using var response = await Client.GetAsync(productsApiUrl);

            //Check the status
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "GEt/products should return HTTP 200.");

            //Read the JSON body
            var body = await response.Content.ReadAsStringAsync();
            using var json = JsonDocument.Parse(body);

            //Check that data is a non-empty array
            Assert.That(json.RootElement.TryGetProperty("data", out var products), Is.True, "The response should contain a 'data' field.");
            Assert.That(products.ValueKind, Is.EqualTo(JsonValueKind.Array), "'data' should be an array.");
            Assert.That(products.GetArrayLength(), Is.GreaterThan(0), "The product list should not be empty.");
        }
    }
}
