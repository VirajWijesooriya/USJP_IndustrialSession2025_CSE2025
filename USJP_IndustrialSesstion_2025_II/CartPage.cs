using OpenQA.Selenium;

namespace USJP_IndustrialSesstion_2025_II
{
    internal class CartPage
    {
        private readonly IWebDriver _driver;

        public IWebElement btnCheckout => _driver.FindElement(By.CssSelector("button[data-test='checkout']"));

        public CartPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void ClickCheckout()
        {
            btnCheckout.Click();
        }
    }
}
