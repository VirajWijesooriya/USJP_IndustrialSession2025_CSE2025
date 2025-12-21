using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USJP_IndustrialSesstion_2025_II
{
    internal class UnitTest3
    {
        [Test]
        public void PracticePom()
        {
            var driver = new ChromeDriver();
            //driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");

            var loginPage = new LoginPage(driver);
            loginPage.EnterUserName("standard_user");
            loginPage.EnterPassword("secret_sauce");
            
            var landingPage = loginPage.ClickLoginButton();
            var cartPage = landingPage.ClickOnCart();
        }
    }
}
