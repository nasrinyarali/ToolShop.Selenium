using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Runtime.CompilerServices;
using ToolShop.Selenium.tests.Pages;
using ToolShop.Selenium.tests.Utilities;
using ToolShop.Selenium.tests.Tests.Base;

namespace ToolShop.Selenium.tests.Tests.UI
{
    public class AddProductToCart : BaseTest
    {
        private HomePage _homepage = null!;
        
        [SetUp]
        public void ProductSetUp()
        {
            _homepage = new HomePage(_driver);
        }


        [Test]
        [Category("Smoke")]
        [Category("Regression")]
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
