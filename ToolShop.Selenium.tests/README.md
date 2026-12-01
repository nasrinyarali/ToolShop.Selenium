# ToolShop Test Automation

A C# test automation project for the [ToolShop demo application] (https://practicesoftwaretesting.com/). It uses Selenium WebDriver for browser tests, NUnit for test cases and assertions, and `HttpClient` for REST API checks. Azure Pipelines runs the suite and publishes the results, and Azure Test Plans links regression scenarios to their automated tests.

## Test coverage

| Area | What the tests verify |
| --- | --- |
| Home page | The home page title contains ToolShop, and the sign-in link opens the sign-in page. |
| Product search | Searching for `Hammer` or `Pliers` returns at least one matching product. A separate test checks the message for a search with no results. |
| Shopping cart | Adding a product from its details page puts the expected product in the cart. |
| Products API | `GET /products` returns HTTP 200 and a non-empty product list. |
| UI and API consistency | Product names displayed in the UI are compared with product names returned by the API. |

## Test design

- **Page Object Model:** Page objects handle interactions with the browser. Test classes define the scenarios and assertions.
- **Parameterized search:** NUnit's `[TestCase("Hammer")]` and `[TestCase("Pliers")]` run the same search method with two inputs. Each input has its own result, making it easy to see which search failed.
- **Explicit waits:** `WaitHelper` creates Selenium waits with a shared timeout. Each page object specifies the condition it needs before continuing.
- **Failure screenshots:** If the shopping cart test fails, `ScreenshotHelper` saves a browser screenshot in the `Screenshots` folder under the test working directory. The test attaches the image before closing the browser, so it can be reviewed with the failure in Azure DevOps.

## Run locally

Install Google Chrome and the .NET SDK required by the test project. From the folder containing the test project's `.csproj` file, run:

```powershell
dotnet test
```

`TestSettings.cs` uses the public ToolShop UI and API URLs by default. To run against different URLs, set `TOOLSHOP_BASE_URL` and `TOOLSHOP_API_URL` in the same PowerShell session before running the tests. The test code stays the same.

## GitHub and Azure DevOps

1. **Git and GitHub:** Git tracks changes, and GitHub hosts the source code.
2. **Azure Pipelines:** The pipeline builds the project from the GitHub repository, runs the NUnit suite, and publishes individual test results in Azure DevOps.
3. **Azure Test Plans:** The `ToolShop_Regression` suite tracks regression scenarios and associates them with their automated tests. For example, **Add Product to Cart** is linked to `AddProductToCartTest`.

## Debugging a CI failure

The add-to-cart test failed in CI with `ElementClickInterceptedException`. The failure screenshot showed that the success notification was still visible near the cart link, giving me a clue about what might have blocked the click. I used an explicit wait to retry the click when it was intercepted, then reran the suite to verify the fix.

## Development workflow

I used GitHub Copilot Chat in Visual Studio to investigate test failures and explore changes to the Selenium test code. I checked proposed changes against local and pipeline test results.

