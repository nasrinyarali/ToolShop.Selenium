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
    public class LoginPage : BasePage
    {
        private static readonly By userNameLoc = By.CssSelector("input[data-test='email']");
        private static readonly By passwordLoc = By.CssSelector("input[data-test='password']");
        private static readonly By logInButtonLoc = By.CssSelector("input[data-test='login-submit']");
        private static readonly By emailError = By.CssSelector("[data-test='email-error']");
        private static readonly By pwdError = By.CssSelector("[data-test='password-error']"); 
        private static readonly By emailAndpwdError = By.CssSelector("[data-test='login-error']");

        public LoginPage(IWebDriver driver) : base(driver)
        {
        }

        public bool AreLoginControlsVisible()
        {
            return _wait.Until(driver =>
            driver.FindElement(userNameLoc).Displayed &&
            driver.FindElement(passwordLoc).Displayed &&
            driver.FindElement(logInButtonLoc).Displayed);
        }

        public void SubmitLogin(string? email, string? password)
        {
            EnterText(userNameLoc, email);
            EnterText(passwordLoc, password);
            Click(logInButtonLoc);

            }

        public string ReadEmailError()
        {
            return GetText(emailError);
        }

        public string ReadPasswordError()
        {
            return GetText(pwdError);
        }

        public string ReadEmailAndPasswordError()
        {
            return GetText(emailAndpwdError);
        }


    }
}
