using System;
using System.Collections.Generic;
using System.Text;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ToolShop.Selenium.tests.Utilities;

namespace ToolShop.Selenium.tests.Pages
{
    public class CartPage
    {
        private readonly IWebDriver _driver;
        private static readonly By productTitle = By.CssSelector("[data-test='product-title']");
    public CartPage(IWebDriver driver)
        {
            this._driver = driver;
        }

        public string GetProductTitle()
        {
            var wait = WaitHelper.Create(_driver);
            return wait.Until(driver =>
            {
                var titleElement = driver.FindElement(productTitle);
                var name = titleElement.Text.Trim();
                return titleElement.Displayed && name.Length > 0 ? name : null;
            });
        }
    }
}
