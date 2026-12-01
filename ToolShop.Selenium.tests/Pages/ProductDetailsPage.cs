using System;
using System.Collections.Generic;
using System.Text;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace ToolShop.Selenium.tests.Pages
{
    public class ProductDetailsPage
    {
        private readonly IWebDriver _driver;
        private static readonly By addToCartButton = By.CssSelector("[data-test='add-to-cart']");
        private static readonly By productName = By.CssSelector("[data-test='product-name']");
        private static readonly By cartLink = By.CssSelector("[data-test='nav-cart']");

        public ProductDetailsPage(IWebDriver driver)
        {
            this._driver = driver;
        }
        public void AddToCart()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            var button = wait.Until(driver => driver.FindElement(addToCartButton));
            button!.Click();
        }
        public string GetProductName()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            var nameElement = wait.Until(driver => driver.FindElement(productName));
            return nameElement.Text.Trim();
        }

        public void openCart()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            var link = wait.Until(driver =>
            { 
             var element = driver.FindElement(cartLink);
             return element.Displayed && element.Enabled ? element : null;
            });
            link.Click();
        }
    }
}
