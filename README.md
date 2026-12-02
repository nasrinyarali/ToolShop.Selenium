# ToolShop Test Automation

A C# test automation project for the [ToolShop practice website](https://practicesoftwaretesting.com/). It uses Selenium WebDriver for browser tests, `HttpClient` for API requests, and NUnit for test execution and assertions.

The project includes a UI and API comparison test that verifies the homepage displays the same product names, in the same order, as the API returns for the same page and filters.

## Test Coverage

| Area | What the tests verify |
| --- | --- |
| Homepage | The page title contains `Toolshop`. |
| Product search | Searching for `hammer` returns matching products. An unknown search term returns no results. |
| Sign-in navigation | The **Sign in** link on the homepage is clickable. |
| Products API | `GET /products` returns HTTP 200 and a non-empty product list. |
| UI and API comparison | The homepage product names, count, and order match the response from `QUERY /products` for the same page and filters. |

The comparison test uses `WebDriverWait` to wait for product titles to appear before reading them. The expected product names come from the API response.

## Project Structure

| Path | Purpose |
| --- | --- |
| `ToolShop.Selenium.tests/Pages/` | Page objects that contain locators and browser interactions. |
| `ToolShop.Selenium.tests/Tests/UI/` | Selenium tests, including the homepage UI and API comparison. |
| `ToolShop.Selenium.tests/Tests/API/` | Tests that call the API directly without opening a browser. |
| `ToolShop.Selenium.tests/Config/` | Test settings. |
| `azure-pipelines.yml` | Azure Pipelines configuration. |

## Run Locally


**Prerequisites:** .NET 10 SDK and Google Chrome.

From the repository root, run:

```bash
dotnet test
```

You can also open `ToolShop.Selenium.slnx` in Visual Studio and select **Run All** in **Test Explorer**.

## Azure DevOps

- **Azure Pipelines:** Runs the full NUnit test suite and publishes individual results in the **Tests** tab of each pipeline run.
- **Azure Test Plans:** Automated tests are linked to their corresponding test cases. Users with the required project access can select and run individual associated tests from the test plan.

