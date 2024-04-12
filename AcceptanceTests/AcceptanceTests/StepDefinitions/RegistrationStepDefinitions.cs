using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class RegistrationStepDefinitions
    {
        [Given(@"Im on the registration window")]
        public void GivenImOnTheRegistrationWindow()
        {
            var driver = GuiDriver.GetOrCreateDriver();

            var btnRegister = driver.FindElementByAccessibilityId("btnRegister");

            btnRegister.Click();
        }

        [When(@"I input username (.*)")]
        public void WhenIInputUsernameKorime(string username)
        {
            var driver = GuiDriver.GetDriver();

            var txtUsername = driver.FindElementByAccessibilityId("txtUsername");

            txtUsername.SendKeys(username);
        }

        [When(@"I input email (.*)")]
        public void WhenIInputEmailFusiontesteremailGmail_Com(string email)
        {
            var driver = GuiDriver.GetDriver();

            var txtEmail = driver.FindElementByAccessibilityId("txtEmail");

            txtEmail.SendKeys(email);
        }

        [When(@"I input password")]
        public void WhenIInputPassword()
        {
            var driver = GuiDriver.GetDriver();

            var txtPassword = driver.FindElementByAccessibilityId("txtPassword");

            txtPassword.SendKeys("password");
        }

        [When(@"I input repeatPassword")]
        public void WhenIInputRepeatPassword()
        {
            var driver = GuiDriver.GetDriver();

            var txtPassword2 = driver.FindElementByAccessibilityId("txtPassword2");

            txtPassword2.SendKeys("password");
        }

        [When(@"I click registration button")]
        public void WhenIClickRegistrationButton()
        {
            var driver = GuiDriver.GetDriver();

            var btnRegister = driver.FindElementByAccessibilityId("btnRegister");

            btnRegister.Click();
        }

        [Then(@"I should see Korisničko ime ili email već postoje error message")]
        public void ThenIShouldSeeKorisnickoImeIliEmailVecPostojeErrorMessage() {
            var driver = GuiDriver.GetDriver();

            var lblWarning = driver.FindElementByAccessibilityId("lblWarning");

            string actualMessage = lblWarning.Text;
            string expectedMessage = "Korisničko ime ili email već postoje";
            Console.WriteLine(actualMessage);
            Assert.AreEqual(actualMessage, expectedMessage);
        }

        [AfterScenario]
        public void CloseApplication() {
            GuiDriver.Dispose();
        }
    }
}
