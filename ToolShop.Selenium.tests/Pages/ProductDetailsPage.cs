using System;
using System.Collections.Generic;
using System.Text;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ToolShop.Selenium.tests.Utilities;

namespace ToolShop.Selenium.tests.Pages
{
    public class ProductDetailsPage : BasePage
    {
        private static readonly By addToCartButton = By.CssSelector("[data-test='add-to-cart']");
        private static readonly By productName = By.CssSelector("[data-test='product-name']");
        private static readonly By cartLink = By.CssSelector("[data-test='nav-cart']");

        public ProductDetailsPage(IWebDriver driver): base(driver)
        {
        }
        public void AddToCart()
        {
           Click(addToCartButton);
        }
        public string GetProductName()
        {
            return GetText(productName);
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
