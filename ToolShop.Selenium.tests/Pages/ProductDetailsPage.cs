using System;
using System.Collections.Generic;
using System.Text;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ToolShop.Selenium.tests.Utilities;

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
            var wait = WaitHelper.Create(_driver);
            var button = wait.Until(driver => driver.FindElement(addToCartButton));
            button!.Click();
        }
        public string GetProductName()
        {
            var wait = WaitHelper.Create(_driver);
            var nameElement = wait.Until(driver => driver.FindElement(productName));
            return nameElement.Text.Trim();
        }

        public void openCart()
        {
            var wait = WaitHelper.Create(_driver);
            wait.IgnoreExceptionTypes(typeof(ElementClickInterceptedException),typeof(StaleElementReferenceException));
            wait.Until(driver =>
            {
                var link = driver.FindElement(cartLink);
                if (!link.Displayed || !link.Enabled)
                    return false;

                link.Click();
                return true;
            });
        }
    }
}
