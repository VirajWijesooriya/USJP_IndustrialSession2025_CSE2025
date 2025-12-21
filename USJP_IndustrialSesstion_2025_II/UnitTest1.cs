using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;

namespace USJP_IndustrialSesstion_2025_II
{
    [TestFixture]
    public class Tests
    {
        private ChromeDriver driver;


        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        [Test]
        public void Test_OpenBrowserAndPlayAround()
        {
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

        [TestCase("WrongUserName1", "WrongPassword1", TestName = "PracticeParameterizingWithDifferentInputs1")]
        [TestCase("WrongUserName2", "WrongPassword2", TestName = "PracticeParameterizingWithDifferentInputs2")]
        [TestCase("WrongUserName3", "WrongPassword3", TestName = "PracticeParameterizingWithDifferentInputs3")]
        [TestCase("standard_user", "secret_sauce", TestName = "PracticeParameterizingWithDifferentInputs4")]
        public void PracticeParameterizing(string userName, string password)
        {
            var txtUserName = driver.FindElements(By.Id("user-name")).FirstOrDefault();
            txtUserName.Clear();
            txtUserName.SendKeys(userName);

            var txtPassword = driver.FindElement(By.CssSelector("input[data-test='password']"));
            txtPassword.Clear();
            txtPassword.SendKeys(password);

            var btnLogin = driver.FindElement(By.Id("login-button"));
            Actions actions = new Actions(driver);
            actions.Click(btnLogin).Perform();

            if (userName != "standard_user")
            {
                var eleErrorMessage = driver.FindElement(By.CssSelector("h3[data-test='error']"));
                var errMessage = eleErrorMessage.Text;

                StringAssert.Contains("Username and password do not match any user in this service", errMessage, "Error message didn't match");
            }
            else
            {
                Thread.Sleep(1000);
                Assert.True(driver.Url.Contains("inventory.html"), "Login was not successful");
            }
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