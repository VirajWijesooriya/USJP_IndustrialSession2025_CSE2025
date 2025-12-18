using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;

namespace USJP_IndustrialSesstion_2025_II
{
    public class Tests
    {
        private ChromeDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
        }

        [Test]
        public void Test_OpenBrowserAndPlayAround()
        {
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");
            Thread.Sleep(500);
            driver.Navigate().Back();
            Thread.Sleep(500);
            driver.Navigate().Forward();
            Thread.Sleep(500);

            driver.Manage().Window.Maximize();
            Thread.Sleep(500);
            driver.Manage().Window.Minimize();
            Thread.Sleep(500);
        }

        [Test]
        public void OPenBrowserAndManipulateElements()
        {
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");

            var txtUserName = driver.FindElements(By.Id("user-name")).FirstOrDefault();
            txtUserName.Clear();
            txtUserName.SendKeys("standard_user");

            var txtPassword = driver.FindElement(By.CssSelector("input[data-test='password']"));
            txtPassword.Clear();
            txtPassword.SendKeys("secret_sauce");

            var btnLogin = driver.FindElement(By.Id("login-button"));
            Actions actions = new Actions(driver);
            actions.Click(btnLogin).Perform();
        }

        [Test]
        public void PracticingWaits()
        {
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);

            // This line will fail the test as the element does not exist
            var txtUserName = driver.FindElement(By.Id("user-name123"));
        }

        [TestCase(TestName = "PracticingAlerts")]
        public void PracticingAlerts()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/javascript_alerts");

            var btnAlert = driver.FindElement(By.CssSelector("button[onclick='jsAlert()']"));
            btnAlert.Click();

            var alert = driver.SwitchTo().Alert();
            var alertText = alert.Text;

            Assert.That(alertText, Is.EqualTo("I am a JS Alert"), "The Alert text did not match");
            StringAssert.AreEqualIgnoringCase("i am a js alert", alertText, "The Alert text did not match - ignoring case");

            // This line will fail the test
            // StringAssert.AreNotEqualIgnoringCase("i am a js alert", alertText, "The Alert text did not match - ignoring case");

            Thread.Sleep(2000);
            alert.Accept();
        }

        [TearDown]
        public void TearDown()
        {
            // Properly dispose driver in TearDown for NUnit1032
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
                driver = null;
            }
        }
    }
}