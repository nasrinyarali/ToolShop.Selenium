using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ToolShop.Selenium.tests.Config;
using ToolShop.Selenium.tests.Utilities;

namespace ToolShop.Selenium.tests.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver _driver;
        private static readonly By userNameLoc = By.CssSelector("input[data-test='email']");
        private static readonly By passwordLoc = By.CssSelector("input[data-test='password']");
        private static readonly By logInButtonLoc = By.CssSelector("input[data-test='login-submit']");
        private static readonly By emailError = By.CssSelector("[data-test='email-error']");
        private static readonly By pwdError = By.CssSelector("[data-test='password-error']"); 
        private static readonly By emailAndpwdError = By.CssSelector("[data-test='login-error']");

        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public bool AreLoginControlsVisible()
        {
            var wait = WaitHelper.Create(_driver);
            return wait.Until(currentDriver =>
                 (currentDriver.FindElement(userNameLoc).Displayed && currentDriver.FindElement(passwordLoc).Displayed && currentDriver.FindElement(logInButtonLoc).Displayed));
        }

        public void SubmitLogin(string? email, string? password)
        {
            var wait = WaitHelper.Create(_driver);
            IWebElement emailInput = wait.Until(currentDriver => currentDriver.FindElement(userNameLoc));
            emailInput.Clear();
            if (!string.IsNullOrEmpty(email))
            {
                emailInput.SendKeys(email);

            }

            IWebElement passwordInput = wait.Until(d => d.FindElement(passwordLoc));
            passwordInput.Clear();
            if (!string.IsNullOrEmpty(password))
            {
                passwordInput.SendKeys(password);
            }

            IWebElement loginButton = wait.Until(driver =>
            {
                var button = driver.FindElement(logInButtonLoc);
                return button.Displayed && button.Enabled ? button : null;
            });
            loginButton.Click();
        }

        public string ReadEmailError()
        {
            var wait = WaitHelper.Create(_driver);
            var error = wait.Until(driver =>
            {
                var element = driver.FindElement(emailError);
                return element.Displayed ? element : null;
            });
            return error.Text.Trim();
        }

        public string ReadPasswordError()
        {
            var wait = WaitHelper.Create(_driver);
            var error = wait.Until(driver =>
            {
                var element = driver.FindElement(pwdError);
                return element.Displayed ? element : null;
            });
            return error.Text.Trim();
        }

        public string ReadEmailAndPasswordError()
        {
            var wait = WaitHelper.Create(_driver);
            var error = wait.Until(driver =>
            {
                var element = driver.FindElement(emailAndpwdError);
                return element.Displayed ? element : null;
            });
            return error.Text.Trim();
        }


    }
}
