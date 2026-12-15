# ToolShop Selenium Test Automation Framework

A C# test automation framework for the ToolShop demo application, designed for reusable and maintainable UI and API testing with Azure DevOps CI/CD integration.

## Technology Stack

- C# / .NET 10
- Selenium WebDriver
- NUnit
- HttpClient
- Azure DevOps Pipelines & Test Plans
- Git / GitHub
- GitHub Copilot

## Framework Features

- Page Object Model (POM)
- BasePage and BaseTest for reusable functionality
- DriverFactory with Chrome, Firefox, and Edge options
- Configurable browser and headless execution
- Centralized configuration and environment variables
- Explicit waits and reusable utilities
- Data-driven testing using NUnit TestCase
- Smoke, Regression, and API test categories
- Automatic screenshot capture on UI test failures
- CI/CD integration and automated reporting

## Project Structure

| Folder | Purpose |
|---|---|
| Pages | Page objects and reusable actions |
| Tests/Base | Browser setup and teardown |
| Tests/UI | UI automation tests |
| Tests/API | API automation tests |
| Config | Centralized configuration |
| Utilities | DriverFactory, wait and screenshot helpers |
| TestData | Shared test data |

## Test Coverage

- Homepage validation
- Sign-in navigation
- Positive and negative product search
- Negative login validation with multiple data sets
- Add-to-cart functionality
- API response validation
- UI and API data consistency

## Run Tests Locally

**Prerequisites:** .NET 10 SDK and Google Chrome.

```bash
# All tests
dotnet test

# Smoke tests
dotnet test --filter "TestCategory=Smoke"

# Regression tests
dotnet test --filter "TestCategory=Regression"

# Standalone API tests
dotnet test --filter "TestCategory=API"
```

## Configuration

| Environment Variable | Purpose |
|---|---|
| BROWSER | Browser selection |
| HEADLESS | Headless or headed execution |
| TOOLSHOP_BASE_URL | Application URL |
| TOOLSHOP_API_URL | API URL |

Chrome execution has been verified.

## Azure DevOps Integration

- YAML pipeline configuration
- Build and release pipeline integration
- Automated test execution
- Test result publishing and reporting
- Failure screenshot attachments
- Build artifact publishing
- Azure Test Plans and automated test case association
- On-demand execution through Test Plans



Maximize compose field
Attach an image to your conversation with Majid Baghaeipour
