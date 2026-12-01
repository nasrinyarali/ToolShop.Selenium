using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;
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
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
            _homepage = new HomePage(_driver);

        }

        [TearDown]
        public void TearDown()
        {
            _driver?.Dispose();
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
            //TestContext.Out.WriteLine($"actualCartProductName is:'{actualCartProductName}'");
            //TestContext.Out.WriteLine($"expectedProductName is:'{expectedProductName}'");
            Assert.That(actualCartProductName, Is.EqualTo(expectedProductName), "The product name in the cart does not match the expected value.");
        }
    }
}
