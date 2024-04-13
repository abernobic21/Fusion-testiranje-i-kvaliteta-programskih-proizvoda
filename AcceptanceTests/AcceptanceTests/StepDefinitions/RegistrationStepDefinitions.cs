using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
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
            Assert.AreEqual(actualMessage, expectedMessage);
        }

        [When(@"I input password (.*)")]
        public void WhenIInputPasswordLozinka(string password) {
            var driver = GuiDriver.GetDriver();
            
            var txtPassword = driver.FindElementByAccessibilityId("txtPassword");
            txtPassword.SendKeys(password);
        }

        [When(@"I input repeatPassword (.*)")]
        public void WhenIInputRepeatPasswordLozinka(string repeatPassword) {
            var driver = GuiDriver.GetDriver();
            var txtRepeatPassword = driver.FindElementByAccessibilityId("txtPassword2");
            txtRepeatPassword.SendKeys(repeatPassword);
        }

        [Then(@"I should see error message (.*)")]
        public void ThenIShouldSeeErrorMessageIspuniteSvaPolja(string expectedMessage) {
            var driver = GuiDriver.GetDriver();

            try {
                var lblWarning = driver.FindElementByAccessibilityId("lblWarning");

                string actualMessage = lblWarning.Text;
                Assert.AreEqual(actualMessage, expectedMessage);

            } catch (NoSuchElementException) {
                Assert.Fail();
            }
            
        }
        

        [AfterScenario("failedRegistration", Order = 0)]
        public void CloseErrorMessage() {
            var driver = GuiDriver.GetDriver();

            try {
                var btnWarningOk = driver.FindElementByAccessibilityId("2");
                btnWarningOk.Click();
            } catch (Exception) {
                return;
            }
        }




        [Given(@"I am on the confirmation code window")]
        public void GivenIAmOnTheConfirmationCodeWindow() {
            var driver = GuiDriver.GetOrCreateDriver();

            var btnRegister = driver.FindElementByAccessibilityId("btnRegister");
            btnRegister.Click();

            var txtUsername = driver.FindElementByAccessibilityId("txtUsername");
            var txtEmail = driver.FindElementByAccessibilityId("txtEmail");
            var txtPassword = driver.FindElementByAccessibilityId("txtPassword");
            var txtRepeatPassword = driver.FindElementByAccessibilityId("txtPassword2");
            var btnRegisterRegistrationWindow = driver.FindElementByAccessibilityId("btnRegister");

            txtUsername.SendKeys("korime2");
            txtEmail.SendKeys("fusiontesteremail2@gmail.com");
            txtPassword.SendKeys("lozinka2");
            txtRepeatPassword.SendKeys("lozinka2");
            btnRegisterRegistrationWindow.Click();
        }

        [When(@"I input confirmation code (.*)")]
        public void WhenIInputConfirmationCode(string code) {
            var driver = GuiDriver.GetDriver();

            var txtConfirmationCode = driver.FindElementByAccessibilityId("txtConfirmationCode");
            var btnSubmitConfirmationCode = driver.FindElementByAccessibilityId("btnSubmitConfirmationCode");

            txtConfirmationCode.SendKeys(code);
            btnSubmitConfirmationCode.Click();
        }

        [Then(@"I should see Kod nije ispravan error message")]
        public void ThenIShouldSeeKodNijeIspravanErrorMessage() {
            var driver = GuiDriver.GetDriver();

            var lblWarning = driver.FindElementByAccessibilityId("lblWarning");

            string errorMassage = lblWarning.Text;
            Assert.AreEqual("Kod nije ispravan", errorMassage);
        }






        [AfterScenario(Order = 1)]
        public void CloseApplication() {
            GuiDriver.Dispose();
        }
    }
}
