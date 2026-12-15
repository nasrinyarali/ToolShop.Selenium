using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using NUnit.Framework.Interfaces;
using ToolShop.Selenium.tests.Utilities;

namespace ToolShop.Selenium.tests.Tests.Base
{
    public abstract class BaseTest
    {
        protected IWebDriver _driver = null!;

        [SetUp]
        public void SetUp()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed && _driver is ITakesScreenshot browser)
                {
                    String path = ScreenshotHelper.save(browser, TestContext.CurrentContext.WorkDirectory);
                    TestContext.AddTestAttachment(path, "Browser at the time of failure");
                }
            }
            catch (Exception ex)
            {
                TestContext.Out.WriteLine($"Could not capture screenshot: {ex.Message}");
            }
            finally
            {
                _driver?.Dispose();
            }
        }
    }

    }
 
