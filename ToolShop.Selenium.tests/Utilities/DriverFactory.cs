using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Edge;

namespace ToolShop.Selenium.tests.Utilities
{
    public static class DriverFactory
    {
        public static IWebDriver CreateDriver (string browser, bool headless = false)
        {
            switch (browser.ToLowerInvariant())
            {
                case "chrome":
                    var chromeOptions = new ChromeOptions();

                    if (headless)
                        chromeOptions.AddArgument("--headless=new");

                    return new ChromeDriver(chromeOptions);

                case "firefox":
                    var firefoxOptions = new FirefoxOptions();

                    if (headless)
                        firefoxOptions.AddArgument("-headless");

                    return new FirefoxDriver(firefoxOptions);

                case "edge":
                    var edgeOptions = new EdgeOptions();

                    if (headless)
                        edgeOptions.AddArgument("--headless=new");

                    return new EdgeDriver(edgeOptions);

                default:
                    throw new ArgumentException($"Unsupported browser: {browser}");
            }
        }
    }
}

