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
            GuiDriver.Dispose();
        }
    }
}
