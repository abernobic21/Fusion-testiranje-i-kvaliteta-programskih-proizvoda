using AcceptanceTests.Support;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{

    [Binding]
    public class SharedStepDefinitions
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


        [AfterScenario(Order = 1000)]
        public void CloseApplication()
        {
            GuiDriver.Dispose();
        }


        [When(@"I click the My profile option in the main menu")]
        [Given(@"I am on the My profile window")]
        public void WhenIClickTheMyProfileOptionInTheMainMenu()
        {
            var driver = GuiDriver.GetDriver();
            var btnProfile = driver.FindElementByAccessibilityId("btnProfile");
            btnProfile.Click();
        }

    }

}
