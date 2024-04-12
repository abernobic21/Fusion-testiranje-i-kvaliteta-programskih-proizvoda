using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class UpdatingUsername
    {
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
            bool isCorrectMessage = lblError.Text == message;
            Assert.IsTrue(isCorrectMessage);
        }

        [Then(@"the controls for updating username should dissapear")]
        public void ThenTheControlsForUpdatingUsernameShouldDissapear()
        {
            var driver = GuiDriver.GetDriver();

            bool btnChangeUsernameIsInvisible=false;
            bool btnCancelIsInvisible = false;
            bool txtUsernameIsInvisible = false;
            try
            {
                 driver.FindElementByAccessibilityId("btnSaveUsername");
            }
            catch
            {
                btnChangeUsernameIsInvisible = true;
            }
            try
            {
                driver.FindElementByAccessibilityId("btnCancel");

            }
            catch
            {
                btnCancelIsInvisible = true;
            }
            try
            {
                driver.FindElementByAccessibilityId("txtUsername");
            }
            catch
            {
                txtUsernameIsInvisible = true;
            }


            Assert.IsTrue(btnChangeUsernameIsInvisible && btnCancelIsInvisible && txtUsernameIsInvisible);
        }

        [Then(@"the new username (.*) should be displayed")]
        public void ThenTheNewUsernameNovoImeShouldBeDisplayed(string newUsername)
        {
            var driver = GuiDriver.GetDriver();
            bool isDisplayed = driver.FindElementByAccessibilityId("lblUsername").Text == newUsername;
            Assert.IsTrue(isDisplayed);
        }


        [Then(@"I shouldn't be able to input more than (.*) characters")]
        public void ThenIShouldntBeAbleToInputMoreThanCharacter(int max)
        {
            var driver = GuiDriver.GetDriver();
            bool notOverMax = driver.FindElementByAccessibilityId("lblUsername").Text.Length <= max;
            Assert.IsTrue(notOverMax);
        }

        [AfterScenario("failedUsernameUpdating", "successfulUsernameUpdating", "longUsername", Order =0)]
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



    }
}
