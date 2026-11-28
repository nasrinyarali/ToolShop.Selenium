using Nunit.Framework;
using OpenQA.Selenium.Chrome;

namespace Toolshop.Selenium.tests.

public class HomePageTests
{
	[test]
	public void HomePage_TitleContainToolshop()
	{
		var driver = new ChromeDriver;
		driver.Navigate().GoToUrl(https://practicesoftwaretesting.com/);
			Assert.That(driver.Title, Does.Contain("Toolshop"));
    }
}
