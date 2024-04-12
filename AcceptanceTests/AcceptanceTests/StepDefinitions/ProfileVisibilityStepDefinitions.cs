using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class ProfileVisibilityStepDefinitions
    {
        [When(@"I (check|uncheck) the checkbox for profile visibility")]
        public void WhenICheckTheCheckboxForProfileVisibility(string action)
        {
            var driver = GuiDriver.GetDriver();

            var checkBox = driver.FindElementByAccessibilityId("cbxOpenProfile");
            bool isChecked = checkBox.Selected;

            if(!isChecked && action=="check" )
            {
                checkBox.Click();
            }
            else if(isChecked && action == "uncheck")
            {
                checkBox.Click();
            }
        }

        [Then(@"other users should see the (.*) message when trying to invite me to their project")]
        public void ThenOtherUsersShouldBeAbleToInviteMeToTheirProjects(string message)
        {
            SharedStepDefinitions.CloseApplication();
            SharedStepDefinitions.Login("Korisnik2", "Password123");

            var driver = GuiDriver.GetDriver();

            var dgProjects = driver.FindElementByAccessibilityId("dgProjects");
            var firstRow = dgProjects.FindElementsByClassName("DataGridRow")[0];
            firstRow.Click();

            var btnOpentProject = driver.FindElementByAccessibilityId("btnOpenProject");
            btnOpentProject.Click();

            var btnAddMember = driver.FindElementByAccessibilityId("btnAddMember");
            btnAddMember.Click();

            var txtUsername = driver.FindElementByAccessibilityId("txtUsername");
            txtUsername.SendKeys("Korisnik");

            btnAddMember = driver.FindElementByAccessibilityId("btnAddMember");
            btnAddMember.Click();

            var lblMessage = driver.FindElementByAccessibilityId("lblMessage");
            bool isInvited = lblMessage.Text == message;
            Assert.IsTrue(isInvited);
        }

        [Then(@"I should have (\d+) new pending invites in my Pending invites window")]
        public void ThenIShouldBeAbleToSeeTheInvitesInMyPendingInvitesWindow(int numberOfInvites)
        {
            SharedStepDefinitions.CloseApplication();
            SharedStepDefinitions.Login("Korisnik", "Password123");

            var driver = GuiDriver.GetDriver();
            var btnPendingInvites = driver.FindElementByAccessibilityId("btnCalls");
            btnPendingInvites.Click();

            var dgInvitations = driver.FindElementByAccessibilityId("dgInvitations");
            var rows = dgInvitations.FindElementsByClassName("DataGridRow");

            bool hasInvite = rows.Count == numberOfInvites;

            Assert.IsTrue(hasInvite);
        }




    }
}
