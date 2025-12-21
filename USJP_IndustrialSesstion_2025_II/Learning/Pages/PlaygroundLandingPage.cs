using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USJP_IndustrialSesstion_2025_II.Learning.Pages
{
    internal class PlaygroundLandingPage
    {
        private readonly IWebDriver _driver;

        public IWebElement btnCart => _driver.FindElement(By.CssSelector("a[href='/textinput']"));

        public PlaygroundLandingPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public TextInputPage ClickOnTextInput()
        {
            btnCart.Click();
            return new TextInputPage(_driver);
        }
    }
}
