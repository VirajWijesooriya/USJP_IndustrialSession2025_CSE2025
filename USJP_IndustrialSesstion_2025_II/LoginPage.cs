using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USJP_IndustrialSesstion_2025_II
{
    internal class LoginPage
    {
        private readonly IWebDriver _driver;

        public IWebElement txtUserName => _driver.FindElement(By.Id("user-name"));
        public IWebElement txtPassword => _driver.FindElement(By.Id("password"));
        public IWebElement btnLogin => _driver.FindElement(By.Id("login-button"));


        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void EnterUserName(string userName)
        {
            txtUserName.Clear();
            txtUserName.SendKeys(userName);
        }

        public void EnterPassword(string password)
        {
            txtPassword.Clear();
            txtPassword.SendKeys(password);
        }

        public LandingPage ClickLoginButton()
        {
            btnLogin.Click();

            return new LandingPage(_driver);
        }
    }
}
