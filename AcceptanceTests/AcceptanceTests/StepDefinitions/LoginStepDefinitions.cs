using System;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions
    {
        [Given(@"I am on the login form")]
        public void GivenIAmOnTheLoginForm()
        {
            throw new PendingStepException();
        }

        [When(@"I enter username ")]
        public void WhenIEnterUsername()
        {
            throw new PendingStepException();
        }

        [When(@"I enter password ")]
        public void WhenIEnterPassword()
        {
            throw new PendingStepException();
        }

        [When(@"I click Login button")]
        public void WhenIClickLoginButton()
        {
            throw new PendingStepException();
        }

        [Then(@"I should see Oba polja moraju biti popunjena\. error message")]
        public void ThenIShouldSeeObaPoljaMorajuBitiPopunjena_ErrorMessage()
        {
            throw new PendingStepException();
        }

        [When(@"I enter username tester")]
        public void WhenIEnterUsernameTester()
        {
            throw new PendingStepException();
        }

        [When(@"I enter password tester")]
        public void WhenIEnterPasswordTester()
        {
            throw new PendingStepException();
        }

        [Then(@"I should be redirected to the main application form")]
        public void ThenIShouldBeRedirectedToTheMainApplicationForm()
        {
            throw new PendingStepException();
        }
    }
}
