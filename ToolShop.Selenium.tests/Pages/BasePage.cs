using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ToolShop.Selenium.tests.Utilities;

namespace ToolShop.Selenium.tests.Pages
{
        public abstract class BasePage
        {
            protected readonly IWebDriver _driver;
            protected readonly WebDriverWait _wait;

            protected BasePage(IWebDriver driver)
            {
                _driver = driver;
                _wait = WaitHelper.Create(driver);
            }

            protected IWebElement WaitForVisibleElement(By locator)
            {
                return _wait.Until(driver =>
                {
                    var element = driver.FindElement(locator);
                    return element.Displayed ? element : null;
                });
            }

            protected IWebElement WaitForClickableElement(By locator)
            {
                return _wait.Until(driver =>
                {
                    var element = driver.FindElement(locator);

                    return element.Displayed && element.Enabled ? element : null;
                });
            }

            protected void EnterText(By locator, string? text)
            {
                var element = WaitForVisibleElement(locator);
                element.Clear();

                if (!string.IsNullOrEmpty(text))
                {
                    element.SendKeys(text);
                }
            }

            protected void Click(By locator)
            {
                WaitForClickableElement(locator).Click();
            }

            protected string GetText(By locator)
            {
                return WaitForVisibleElement(locator).Text.Trim();
            }
        }
    }


