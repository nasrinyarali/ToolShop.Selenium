
using ToolShop.Selenium.tests.Pages;
using OpenQA.Selenium.Chrome;
using System.Text;
using System.Text.Json;
using ToolShop.Selenium.tests.Config;

namespace ToolShop.Selenium.tests.Tests.UI;

public class HomePageTests
{
	private ChromeDriver? _driver ;

	private HomePage _homepage = null!;

	[SetUp]
	public void SetUp()
	{
        _driver = new ChromeDriver();
		_driver.Manage().Window.Maximize();
		_homepage = new HomePage(_driver);

    }

	[TearDown]
	public void TearDown()
	{
		_driver?.Dispose();
	}


	[Test]
	public void HomePage_TitleContainToolshop()
	{
        _homepage.OpenAppUrl();
		string actualTitle = _homepage.GetTitle();
		Assert.That(actualTitle, Does.Contain("Toolshop"));
    }

	[TestCase("Hammer")]
	[TestCase("Pliers")]
	public void SearchForProduct_ShowsMatchingProducts(string searchItem)
	{
        _homepage.OpenAppUrl();
        _homepage.searchTools(searchItem);
		string[] resultTexts = _homepage.GetSearchResult(searchItem);
		Assert.That(resultTexts, Has.Some.Contains(searchItem));
	}

	[Test]
	public void SearchForUnknownProduct_ShowsZeroResult()
	{
		const string searchItem = "zzzz-no";
		_homepage.OpenAppUrl();
		_homepage.searchTools(searchItem);
		Assert.That(()=>_homepage.ReadSearchResultMessage(), Is.EqualTo($"0 products found for '{searchItem}'").After(10_000, 200));
    }

	[Test]
	public void ClickSignIn_FromHomePage()
	{
		var driver = _driver ?? throw new InvalidOperationException("WebDriver was not initialized in SetUp");
		_homepage.OpenAppUrl();
		_homepage.ClickSignIn();
		Assert.That(() => driver.Url, Does.Contain("/auth/login").After(10_000, 200));
		var loginPage = new LoginPage(driver);
		Assert.That(() => loginPage.AreLoginControlsVisible(), Is.True.After(10_000,200), "Email, Password, and Login button should be Visible!"); 
	}

	[Test]
	public async Task HomePage_ProductNamesMatchApi()
	{
		_homepage.OpenAppUrl();
		string[] uiProductNames  = _homepage.GetProductName();
		Assert.That(uiProductNames, Is.Not.Empty, "UI product names should not be empty.");
		
        using var client = new HttpClient();
		string productsApiUrl = $"{TestSettings.ApiUrl.TrimEnd('/')}/products";
		using var request = new HttpRequestMessage(HttpMethod.Query, productsApiUrl);

        //// Use the same filters as the homepage so both lists represent the same page.
        string payload = """{"page": "1", "between": "price,1,100", "is_rental": "false" }""";
		request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
		using var response = await client.SendAsync(request);

		response.EnsureSuccessStatusCode();
		string body = await response.Content.ReadAsStringAsync();
		using var json = JsonDocument.Parse(body);
		var apiProductNames = json.RootElement.GetProperty("data").EnumerateArray().Select(x => x.GetProperty("name").GetString()).ToArray();
        Assert.That(uiProductNames, Is.EqualTo(apiProductNames), "Product names from UI and API should match.");
    }
}
