using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using ToolShop.Selenium.tests.Config;

namespace ToolShop.Selenium.tests.Utilities
{
    public static class WaitHelper
    {
        public static WebDriverWait Create(IWebDriver driver)
        {
            return new WebDriverWait(driver, TestSettings.ExplicitWaitTimeout);
        }
    }
}
