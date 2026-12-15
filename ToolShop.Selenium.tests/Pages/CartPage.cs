using System;
using System.Collections.Generic;
using System.Text;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ToolShop.Selenium.tests.Utilities;

namespace ToolShop.Selenium.tests.Pages
{
    public class CartPage : BasePage
    {
        private static readonly By productTitle = By.CssSelector("[data-test='product-title']");
    public CartPage(IWebDriver driver) : base(driver)
        {
        }

        public string GetProductTitle()
        {
            return _wait.Until(driver =>
            {
                var titleElement = driver.FindElement(productTitle);
                var name = titleElement.Text.Trim();
                return titleElement.Displayed && name.Length > 0 ? name : null;
            });
        }
    }
}
