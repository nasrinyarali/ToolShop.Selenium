using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Runtime.CompilerServices;
using ToolShop.Selenium.tests.Pages;
using ToolShop.Selenium.tests.Utilities;


namespace ToolShop.Selenium.tests.Tests.UI
{
    public class AddProductToCart
    {
        private ChromeDriver? _driver;
        private HomePage _homepage = null!;
        
        [SetUp]
        public void SetUp()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
            _homepage = new HomePage(_driver);

        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed && _driver is ITakesScreenshot browser)
                {
                    String path = ScreenshotHelper.save(browser, TestContext.CurrentContext.WorkDirectory);
                    TestContext.AddTestAttachment(path, "Browser at the time of failure");
                }
            }
            catch (Exception ex)
            {
                TestContext.Out.WriteLine($"Could not capture screenshot: {ex.Message}");
            }
            finally
            {
                _driver?.Dispose();
            }
        }

        [Test]
        public void AddProductToCartTest()
        {
            _homepage.OpenAppUrl();
            string expectedProductName = "Ppliers";
            _homepage.openProductDetails("Pliers");
            var ProductPage = new ProductDetailsPage(_driver!);
            string actualProductName = ProductPage.GetProductName();
            Assert.That(actualProductName, Is.EqualTo(expectedProductName), "The product name does not match the expected value.");
            ProductPage.AddToCart();
            ProductPage.openCart();
            var CartPage = new CartPage(_driver!);
            string actualCartProductName = CartPage.GetProductTitle();
            TestContext.Out.WriteLine($"actualCartProductName is:'{actualCartProductName}'");
            TestContext.Out.WriteLine($"expectedProductName is:'{expectedProductName}'");
            Assert.That(actualCartProductName, Is.EqualTo(expectedProductName), "The product name in the cart does not match the expected value.");
        }
    }
}
