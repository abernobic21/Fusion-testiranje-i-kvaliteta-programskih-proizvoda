using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class UpdatingUserDataStepDefinitions
    {

        [Given(@"I have logged in using my (.*) username and (.*) password")]
        public void GivenIHaveLoggedInUsingMyUsernameAndPassword(string username, string password)
        {
            var driver = GuiDriver.GetOrCreateDriver();
            var txtUsername = driver.FindElementByAccessibilityId("txtUsername");
            var txtPassword = driver.FindElementByAccessibilityId("txtPassword");
            var loginButton = driver.FindElementByAccessibilityId("btnLogin");
            txtUsername.SendKeys(username);
            txtPassword.SendKeys(password);

            loginButton.Click();
        }

        [When(@"I click the My profile option in the main menu")]
        [Given(@"I am on the My profile window")]
        public void WhenIClickTheMyProfileOptionInTheMainMenu()
        {
            var driver = GuiDriver.GetDriver();
            var btnProfile = driver.FindElementByAccessibilityId("btnProfile");
            btnProfile.Click();
        }

        [Then(@"I should see my profile")]
        public void ThenIShouldSeeMyProfile()
        {
            var driver = GuiDriver.GetDriver();
            bool isProfileOpen = driver.FindElementByClassName("ProfileUserControl")!=null;
            bool isMyProfile = driver.FindElementByAccessibilityId("lblUsername").Text == "Korisnik";
            Assert.IsTrue(isProfileOpen && isMyProfile);
        }


        [When(@"I click the button for changing username")]
        public void WhenIClickTheButtonForChangingUsername()
        {
            var driver = GuiDriver.GetDriver();
            var btnChangeUsername = driver.FindElementByAccessibilityId("btnChangeUsername");
            btnChangeUsername.Click();
        }


        [When(@"I input (.*) into the text box for changing username")]
        public void WhenIInputUsernameIntoTheTextBoxForChangingUsername(string username)
        {
            var driver = GuiDriver.GetDriver();
            username = username.Replace("z", "y");
            var textBox = driver.FindElementByAccessibilityId("txtUsername");
            textBox.Clear();
            textBox.SendKeys(username);


        }


        [When(@"I click the button for saving username")]
        public void WhenIClickTheSaveButton()
        {
            var driver = GuiDriver.GetDriver();
            var btnSaveUsername = driver.FindElementByAccessibilityId("btnSaveUsername");
            btnSaveUsername.Click();
        }

        [Then(@"I should see (.*) error message")]
        public void ThenIShouldSeePopunitePoljaErrorMessage(string message)
        {
            var driver = GuiDriver.GetDriver();
            var lblError = driver.FindElementByAccessibilityId("lblSaveUsername");
            string givenMessage = lblError.Text;
            bool isCorrectMessage = lblError.Text == message;
            Assert.IsTrue(isCorrectMessage);
        }


        [AfterScenario("failedUsernameUpdating")]
        public void ResetUsername()
        {
            var driver = GuiDriver.GetDriver();
            var btnProfile = driver.FindElementByAccessibilityId("btnProfile");

            btnProfile.Click();

            var btnChangeUsername = driver.FindElementByAccessibilityId("btnChangeUsername");
            btnChangeUsername.Click();

            var textBox = driver.FindElementByAccessibilityId("txtUsername");
            textBox.Clear();
            textBox.SendKeys("Korisnik");

            var btnSaveUsername = driver.FindElementByAccessibilityId("btnSaveUsername");
            btnSaveUsername.Click();
        }
        [AfterScenario]
        public void CloseApplication()
        {
            GuiDriver.Dispose();
        }
    }
}
