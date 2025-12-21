using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USJP_IndustrialSesstion_2025_II
{
    internal class LandingPage
    {
        private readonly IWebDriver _driver;

        public IWebElement btnCart => _driver.FindElement(By.CssSelector("a[data-test='shopping-cart-link']"));


        public LandingPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public CartPage ClickOnCart()
        {
            btnCart.Click();

            return new CartPage(_driver);
        }
    }
}
