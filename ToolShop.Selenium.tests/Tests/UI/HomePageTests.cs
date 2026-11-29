
using NUnit.Framework;
using ToolShop.Selenium.tests.Pages;
using OpenQA.Selenium.Chrome;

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

	[Test]
	public void SearchForHammer_ShowsMatchingProducts()
	{
        _homepage.OpenAppUrl();
        _homepage.searchTools("Hammer");
		string[] resultTexts = _homepage.GetSearchResult();
		Assert.That(resultTexts, Has.Some.Contains("Hammer"));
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
		_homepage.OpenAppUrl();
		_homepage.ClickSignIn();
	}
}
