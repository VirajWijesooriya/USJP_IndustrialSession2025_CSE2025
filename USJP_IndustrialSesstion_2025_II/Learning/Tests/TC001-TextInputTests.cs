using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Linq;
using USJP_IndustrialSesstion_2025_II.Learning.Pages;
using USJP_IndustrialSesstion_2025_II.Learning.Util;

namespace USJP_IndustrialSesstion_2025_II.Learning.Tests
{
    [TestFixture]
    internal class TC001_TextInputTests
    {
        private static IWebDriver _driver;
        private static string BaseUrl = "https://uitestingplayground.com/";

        [SetUp]
        public void OneTimeSetUp()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
            _driver.Navigate().GoToUrl(BaseUrl);
        }

        [TearDown]
        public void OneTimeTearDown()
        {
            _driver?.Dispose();
        }

        [TestCase(TestName = "TC001_1 - Text Input - Verificaiton of the page")]
        public void AllTextInputPageElementsShouldBeVisible()
        {
            // Navigate to TextInput page
            var landingPage = new PlaygroundLandingPage(_driver);
            var textInputPage = landingPage.ClickOnTextInput();

            // Verify all elements are visible
            var elementVisibility = textInputPage.GetElementVisibilityStatus();
            var isAllElementsPresent = elementVisibility.All(x => x.Value == true);
            var isNotVisibleElement = elementVisibility.FirstOrDefault(x => x.Value == false).Key;

            Assert.True(isAllElementsPresent, $"Element {isNotVisibleElement} was not visible.");

            // Generate a random string and input it
            string randomString = RandomGenerator.GetRandomString(10);
            textInputPage.EnterTextAndClickButton(randomString);

            // Get the button text and assert it matches the random string
            string buttonText = textInputPage.GetButtonText();
            Assert.That(randomString, Is.EqualTo(buttonText), $"Button text '{buttonText}' did not match the input '{randomString}'.");
        }
    }
}
