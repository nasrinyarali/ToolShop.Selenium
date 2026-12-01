using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.IO;
using ToolShop.Selenium.tests.Pages;


namespace ToolShop.Selenium.tests.Tests.UI
{
    public class AddProductToCart
    {
        private ChromeDriver? _driver;
        private HomePage _homepage = null!;
        
        [SetUp]
        public void SetUp()
        {
            var options = new ChromeOptions();
            options.AddArgument("--window-size=1920,1080");
            bool headless = string.Equals(Environment.GetEnvironmentVariable("HEADLESS"), "true", StringComparison.OrdinalIgnoreCase);
            if (headless)
                options.AddArgument("--headless=new");

            _driver = new ChromeDriver(options);
            if (!headless)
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
                    string path = Path.Combine(
                    TestContext.CurrentContext.WorkDirectory, $"CartFail-{DateTime.Now:yyyyMMdd-HHmmss-fff}.png");
                    browser.GetScreenshot().SaveAsFile(path);
                    TestContext.AddTestAttachment(path, "Browser at the time of failure");
                    TestContext.Out.WriteLine($"Screenshot: {path}");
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
            string expectedProductName = "Pliers";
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
