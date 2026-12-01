using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace ToolShop.Selenium.tests.Utilities
{
    public static class ScreenshotHelper
    {
        public static string save(ITakesScreenshot browser, string workDirectory)
        {
            string folder = Path.Combine(workDirectory, "Screenshots");
            Directory.CreateDirectory(folder);

            string path = Path.Combine(folder, $"Failure-{DateTime.Now:yyyyMMdd-HHmmss-fff}.png");
            browser.GetScreenshot().SaveAsFile(path);
            return path;
        }
    }
}
