ToolShop Selenium Test Automation Framework

A C# test automation framework for the ToolShop demo application, designed to demonstrate scalable, reusable, and maintainable UI and API testing with Azure DevOps CI/CD integration.

Technology Stack

* C# / .NET 10
* Selenium WebDriver
* NUnit
* HttpClient
* Azure DevOps Pipelines & Test Plans
* Git / GitHub
* GitHub Copilot

Framework Features

* Page Object Model (POM)
* BasePage and BaseTest for reusable functionality
* DriverFactory with Chrome, Firefox, and Edge support
* Configurable browser and headless execution
* Centralized configuration and environment variables
* Explicit waits and reusable utilities
* Data-driven testing using NUnit TestCase
* Smoke, Regression, and API test categories
* Automatic screenshot capture on UI test failures
* CI/CD integration and automated test reporting

Project Structure

Folder Purpose
Pages Page objects, locators, and reusable actions
Tests/Base Browser setup, teardown, and failure handling
Tests/UI UI automation tests
Tests/API API automation tests
Config Centralized test configuration
Utilities DriverFactory, wait and screenshot helpers
TestData Shared test data

Test Coverage

* Homepage validation
* Sign-in navigation
* Positive and negative product search
* Login validation with multiple data sets
* Add-to-cart functionality
* API response validation
* UI and API data consistency

Run Tests Locally

Prerequisites: .NET 10 SDK and Google Chrome.

Run all tests:

dotnet test

Run smoke tests:

dotnet test --filter "TestCategory=Smoke"

Run regression tests:

dotnet test --filter "TestCategory=Regression"

Run standalone API tests:

dotnet test --filter "TestCategory=API"

Configuration

The framework supports environment variables for flexible execution without code changes.

Variable Purpose
BROWSER Browser selection
HEADLESS Headless or headed execution
TOOLSHOP_BASE_URL Application URL
TOOLSHOP_API_URL API URL

Azure DevOps Integration

* Automated test execution through YAML pipelines
* Build and release pipeline integration
* Test result publishing and reporting
* Failure screenshots attached to test results
* Build artifact publishing
* Azure Test Plans and automated test case association
* On-demand test execution through Test Plans

