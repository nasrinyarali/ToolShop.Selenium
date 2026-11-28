using System;
using static System.Net.WebRequestMethods;

namespace ToolShop.Selenium.tests.Config
{
    public static class TestSettings
    {
        public static string BaseUrl =>
            Environment.GetEnvironmentVariable("TOOLSHOP_BASE_URL") ?? "https://practicesoftwaretesting.com/";
    }
}
