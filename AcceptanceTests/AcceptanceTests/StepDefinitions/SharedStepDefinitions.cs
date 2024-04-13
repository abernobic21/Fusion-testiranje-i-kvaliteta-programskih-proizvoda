using AcceptanceTests.Support;
using FluentAssertions;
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
        public static void Login(string username, string password)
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
        public static void CloseApplication()
        {
            var driver = GuiDriver.GetDriver();
            if (driver != null)
            {
                GuiDriver.Dispose();
            }

        }


        [When(@"I click the My profile option in the main menu")]
        [Given(@"I am on the My profile window")]
        public void WhenIClickTheMyProfileOptionInTheMainMenu()
        {
            var driver = GuiDriver.GetDriver();
            var btnProfile = driver.FindElementByAccessibilityId("btnProfile");
            btnProfile.Click();
        }

        [AfterScenario("publicVisibility", "privateVisibility", Order = 0)]
        public void DeleteAllUsersInvites()
        {
            var driver = GuiDriver.GetDriver();
            var btnPendingInvites = driver.FindElementByAccessibilityId("btnCalls");
            btnPendingInvites.Click();

            var dgInvitations = driver.FindElementByAccessibilityId("dgInvitations");
            var rows = dgInvitations.FindElementsByClassName("DataGridRow");

            var btnDenyInvite = driver.FindElementByAccessibilityId("btnRejectInvitation");

            foreach ( var row in rows )
            {
                row.Click();
                btnDenyInvite.Click();
            }

        }

    }

}
