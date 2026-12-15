using System;
using static System.Net.WebRequestMethods;

namespace ToolShop.Selenium.tests.Config
{
    public static class TestSettings
    {
        public static string BaseUrl => Environment.GetEnvironmentVariable("TOOLSHOP_BASE_URL") ?? "https://practicesoftwaretesting.com/";
        public static string ApiUrl => Environment.GetEnvironmentVariable("TOOLSHOP_API_URL") ?? "https://api.practicesoftwaretesting.com/";

        public static TimeSpan ExplicitWaitTimeout => TimeSpan.FromSeconds(10);

        public static string Browser => Environment.GetEnvironmentVariable("BROWSER") ?? "chrome";
        public static bool Headless => bool.TryParse(Environment.GetEnvironmentVariable("HEADLESS"), out bool headless) && headless;
    }

}
