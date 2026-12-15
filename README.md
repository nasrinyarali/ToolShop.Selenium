# ToolShop Selenium Test Automation

A C# test automation project for the [ToolShop demo application](https://practicesoftwaretesting.com/). It uses Selenium WebDriver for browser automation, NUnit for test execution and assertions, and `HttpClient` for API checks. Azure Pipelines runs the suite and publishes the results.

## Test Coverage

| Area | What the tests verify |
| --- | --- |
| Homepage | The page title contains `Toolshop`. |
| Sign-in navigation | The sign-in link opens the sign-in page. |
| Product search | Each search for `Hammer` or `Pliers` returns at least one matching product. A separate test verifies the message for a search with no results. |
| Shopping cart | A product added from its details page appears in the cart. |
| Products API | `GET /products` returns HTTP 200 and a non-empty product list. |
| UI and API comparison | Product names, count, and order on the homepage match the API response for the same page and filters. |

## Project Structure

| Path | Purpose |
| --- | --- |
| `ToolShop.Selenium.tests/Pages/` | Page objects that contain element locators and browser interactions. |
| `ToolShop.Selenium.tests/Tests/UI/` | Selenium browser tests, including the homepage UI and API comparison. |
| `ToolShop.Selenium.tests/Tests/API/` | API tests that run without opening a browser. |
| `ToolShop.Selenium.tests/Config/` | Shared test settings, including base URLs and the explicit wait timeout. |
| `ToolShop.Selenium.tests/Utilities/` | Shared helpers for explicit waits and failure screenshots. |
| `ToolShop.Selenium.tests/TestData/` | Reserved for future file-based test data. Current search inputs are defined in NUnit test cases. |
| `azure-pipelines.yml` | Azure Pipelines configuration for building the project and running the tests. |

## Test Design

- **Page Object Model:** Page objects handle browser interactions. Test methods define the scenarios and assertions.
- **Parameterized tests:** `[TestCase("Hammer")]` and `[TestCase("Pliers")]` run the same search test with different inputs. NUnit reports each input as a separate result.
- **Explicit waits:** `WaitHelper` uses the shared timeout in `TestSettings.cs`. Each page object specifies what to wait for, such as product titles appearing before the test reads them.

## Run Locally

**Prerequisites:** .NET 10 SDK and Google Chrome.

From the repository root, run in PowerShell:

```powershell
dotnet test
```

You can also open `ToolShop.Selenium.slnx` in Visual Studio and select **Run All** in Test Explorer.

`Config/TestSettings.cs` uses the public ToolShop URLs by default. To target different endpoints, set `TOOLSHOP_BASE_URL` for the browser and `TOOLSHOP_API_URL` for API requests. Set both in the same PowerShell session before running the tests. The example below explicitly sets the public demo URLs; replace them with your target URLs as needed.

```powershell
$env:TOOLSHOP_BASE_URL = "https://practicesoftwaretesting.com/"
$env:TOOLSHOP_API_URL = "https://api.practicesoftwaretesting.com/"
dotnet test
```

## Azure DevOps

- **Azure Pipelines** builds the project from GitHub, runs the NUnit suite, and publishes the results in the **Tests** tab of the pipeline run.
- **Azure Test Plans** tracks regression scenarios in the `ToolShop_Regression` suite and links them to automated tests. For example, **Add Product to Cart** is associated with `AddProductToCartTest`.

## Failure Screenshots

If the add-to-cart test fails, its NUnit teardown calls `ScreenshotHelper` before closing the browser. The helper saves a timestamped image in the `Screenshots` folder under the test working directory. The teardown attaches the image to the test result so it can be reviewed in Azure DevOps.

In one CI run, Selenium reported an intercepted click on the cart link. The screenshot showed a success notification still visible near the link, which suggested it might have blocked the click. I used an explicit wait to retry the intercepted click and reran the suite to check the fix.

## Development Workflow

I used Git for version control and GitHub to host the source. I used GitHub Copilot Chat in Visual Studio to investigate test failures and explore changes, then checked the proposed changes by running the tests.

Seen by Majid Baghaeipour at 5:37 PM.


Maximize compose field
Attach an image to your conversation with Majid Baghaeipour
