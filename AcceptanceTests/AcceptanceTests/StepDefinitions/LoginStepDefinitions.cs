using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions
    {
        [Given(@"I am on the login form")]
        public void GivenIAmOnTheLoginForm()
        {
            var driver = GuiDriver.GetOrCreateDriver();
        }

        [When(@"I enter username (.*)")]
        public void WhenIEnterUsername(string username)
        {
            var driver = GuiDriver.GetDriver();
            var txtUsername = driver.FindElementByAccessibilityId("txtUsername");
            txtUsername.SendKeys(username);
        }

        [When(@"I enter password (.*)")]
        public void WhenIEnterPassword(string password)
        {
            var driver = GuiDriver.GetDriver();
            var txtPassword = driver.FindElementByAccessibilityId("txtPassword");
            txtPassword.SendKeys(password);
        }

        [When(@"I click Login button")]
        public void WhenIClickLoginButton()
        {
            var driver = GuiDriver.GetDriver();
            var btnLogin = driver.FindElementByAccessibilityId("btnLogin");
            btnLogin.Click();
        }

        [Then(@"I should see (.*) error message")]
        public void ThenIShouldSeeLoginErrorMessage(string expectedMessage)
        {
            var driver = GuiDriver.GetDriver();
            var lblErrorMessage = driver.FindElementByAccessibilityId("lblMessage");
            var actualMessage = lblErrorMessage.Text;
            Assert.AreEqual(actualMessage, expectedMessage);
        }

        [Then(@"I should be redirected to the main application form")]
        public void ThenIShouldBeRedirectedToTheMainApplicationForm()
        {
            var driver = GuiDriver.GetDriver();
            driver.SwitchTo().Window(driver.WindowHandles.First());
            bool isMainPageOpened = driver.FindElementByClassName("ProjectManagementUserControl") != null;

            Assert.IsTrue(isMainPageOpened);
        }
    }
}
