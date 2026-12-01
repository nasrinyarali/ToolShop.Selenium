using System;
using static System.Net.WebRequestMethods;

namespace ToolShop.Selenium.tests.Config
{
    public static class TestSettings
    {
        public static string BaseUrl => Environment.GetEnvironmentVariable("TOOLSHOP_BASE_URL") ?? "https://practicesoftwaretesting.com/";
        public static string ApiUrl => Environment.GetEnvironmentVariable("TOOLSHOP_API_URL") ?? "https://api.practicesoftwaretesting.com/";

        public static TimeSpan ExplicitWaitTimeout => TimeSpan.FromSeconds(10);
    }

}
