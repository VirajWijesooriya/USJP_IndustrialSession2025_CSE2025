using OpenQA.Selenium;
using System.Collections.Generic;
using USJP_IndustrialSesstion_2025_II.Learning.Util;

namespace USJP_IndustrialSesstion_2025_II.Learning.Pages
{
    internal class TextInputPage
    {
        private readonly IWebDriver _driver;

        private IWebElement TextBox => _driver.FindElement(By.Id("newButtonName"));
        private IWebElement UpdateButton => _driver.FindElement(By.Id("updatingButton"));

        public TextInputPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void EnterText(string text)
        {
            TextBox.Clear();
            TextBox.SendKeys(text);
        }

        public void ClickButton()
        {
            UpdateButton.Click();
        }

        public void EnterTextAndClickButton(string text)
        {
            EnterText(text);
            ClickButton();
        }

        public string GetButtonText()
        {
            return UpdateButton.Text;
        }

        public Dictionary<string, bool> GetElementVisibilityStatus()
        {
            var status = new Dictionary<string, bool>();

            status["TextBox"] = ElementUtil.IsElementDisplayed(TextBox);
            status["UpdateButton"] = ElementUtil.IsElementDisplayed(UpdateButton);

            return status;
        }
    }
}
