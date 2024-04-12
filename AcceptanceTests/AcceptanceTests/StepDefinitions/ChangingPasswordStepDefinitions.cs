using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data.SqlClient;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class ChangingPasswordStepDefinitions
    {
        [When(@"I input (.*) into the text box for password")]
        public void WhenIInputIntoTheTextBoxForPassword(string password)
        {
            var driver = GuiDriver.GetDriver();
            var passwordTextBox = driver.FindElementByAccessibilityId("txtNewPassword");
            passwordTextBox.SendKeys(password);
        }

        [When(@"I input (.*) into the text box for confirming password")]
        public void WhenInputIntoTheTextBoxForConfirmingPassword(string password)
        {
            var driver = GuiDriver.GetDriver();
            var confirmPasswordTextBox = driver.FindElementByAccessibilityId("txtConfirmNewPassword");
            confirmPasswordTextBox.SendKeys(password);
        }

        [When(@"I press the button for saving password")]
        public void WhenIPressTheButtonForSavingPassword()
        {
            var driver = GuiDriver.GetDriver();
            var btnSaveUsername = driver.FindElementByAccessibilityId("btnSavePassword");
            btnSaveUsername.Click();
        }

        [Then(@"I should see (.*) (error|success) message for password changing")]
        public void ThenIShouldSeePopuniteMessageForPasswordChanging(string message, string messageType)
        {
            var driver = GuiDriver.GetDriver();
            var lblError = driver.FindElementByAccessibilityId("lblSavePassword");
            bool isCorrectMessage = lblError.Text == message;
            Assert.IsTrue(isCorrectMessage);
        }


        [AfterScenario("failedPasswordChanging", "successfulPasswordChanging", Order = 0)]
        public void RessetPassword()
        {
            var driver = GuiDriver.GetDriver();
            var btnProfile = driver.FindElementByAccessibilityId("btnProfile");

            btnProfile.Click();

            var passwordTextBox = driver.FindElementByAccessibilityId("txtNewPassword");
            passwordTextBox.SendKeys("Password123");

            var confirmPasswordTextBox = driver.FindElementByAccessibilityId("txtConfirmNewPassword");
            confirmPasswordTextBox.SendKeys("Password123");

            var btnSaveUsername = driver.FindElementByAccessibilityId("btnSavePassword");
            btnSaveUsername.Click();
        }
    }
}
