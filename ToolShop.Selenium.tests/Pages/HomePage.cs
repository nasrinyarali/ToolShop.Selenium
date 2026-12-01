using System;
using System.Collections.Generic;
using System.Text;
using OpenQA.Selenium;
using ToolShop.Selenium.tests.Config;
using OpenQA.Selenium.Support.UI;
using System.Linq;

namespace ToolShop.Selenium.tests.Pages
{
    public class HomePage
    {
        private readonly IWebDriver _driver;
        private readonly static By searchInput = By.CssSelector("[data-test='search-query']");
        private readonly static By searchButton = By.CssSelector("[data-test='search-submit']");
        private static readonly By searchResultcards = By.CssSelector("div>a[data-test^='product-']");
        private static readonly By searchResultCount = By.CssSelector("[data-test='search-result-count']");

        //private static readonly By signInlink = By.LinkText("Sign in"); 
        private static readonly By signInlink = By.CssSelector("[data-test='nav-sign-in']");

        private static readonly By productName = By.CssSelector("[data-test='product-name']");


        public HomePage(IWebDriver driver)
        {
            this._driver = driver;
        }

        public void OpenAppUrl()
        {
            _driver.Navigate().GoToUrl(TestSettings.BaseUrl);
        }

        public string GetTitle()
        {
            return _driver.Title;
        }


        public void searchTools(string toolsName)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            var input = wait.Until(driver => driver.FindElement(searchInput));
            input.Clear();
            input.SendKeys(toolsName);
            _driver.FindElement(searchButton).Click();
        }

        public string[] GetSearchResult(string expectedSearchItem)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));

            return wait.Until(driver =>
            {
                var cards = driver.FindElements(searchResultcards);
                var texts = cards.Select(card => card.Text.Trim()).ToArray();

                return texts.Any(text =>
                    text.Contains(expectedSearchItem, StringComparison.OrdinalIgnoreCase))
                    ? texts
                    : null;
            })!;
        }

        public string ReadSearchResultMessage()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            var message = _driver.FindElements(searchResultCount);
            return message.Count == 0 ? string.Empty : message[0].Text.Trim();
        }


        public void ClickSignIn()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            var link = wait.Until(driver =>
            {
                var element = driver.FindElement(signInlink);
                return element.Displayed && element.Enabled ? element : null;
            })!;
            link.Click();
        }

        public string[] GetProductName()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));

            var elements = wait.Until(driver =>
            {
                var matches = driver.FindElements(productName);
                return matches.Count > 0 ? matches : null;
            });

            return elements.Select(element => element.Text.Trim()).ToArray();
        }

    public void openProductDetails(string name)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            var productLink = wait.Until(driver =>
            {
                return driver.FindElements(productName).FirstOrDefault(element => element.Displayed && element.Text.Trim() == name);
            });
                productLink!.Click();
        }

    }
}


