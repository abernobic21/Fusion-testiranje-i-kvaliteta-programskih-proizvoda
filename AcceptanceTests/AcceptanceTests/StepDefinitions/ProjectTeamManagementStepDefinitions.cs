using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class ProjectTeamManagementStepDefinitions
    {
        [When(@"I select myself in the Team members data grid")]
        public void WhenISelectMyselfInTheTeamMembersDataGrid() {
            ClickUserInTeamMembersGridByUsername("leader");
        }


        [When(@"I click Remove member button")]
        public void WhenIClickRemoveMemberButton() {
            var driver = GuiDriver.GetDriver();
            var btnDeleteMember = driver.FindElementByAccessibilityId("btnDeleteMember");
            btnDeleteMember.Click();
        }

        [Then(@"I should see the ""([^""]*)"" error message")]
        public void ThenIShouldSeeTheErrorMessage(string errorMessage) {
            var driver = GuiDriver.GetDriver();
            var label = driver.FindElementByAccessibilityId("lblMemberDeletionWarning");
            Assert.AreEqual(errorMessage, label.Text);
        }

        [When(@"I select user (.*) in the Team members data grid")]
        public void WhenISelectUserRemoveUserInTheTeamMembersDataGrid(string user) {
            ClickUserInTeamMembersGridByUsername("removeUser");
        }

        [Then(@"I (.*) see user (.*) in the Team members data grid")]
        public void ThenIShouldNotSeeUserRemoveUserInTheTeamMembersDataGrid(string effect, string user) {
            var driver = GuiDriver.GetDriver();
            var dgTeamMembers = driver.FindElementByAccessibilityId("dgTeamMembers");
            var rows = dgTeamMembers.FindElementsByClassName("DataGridRow");
            bool userExists = false;
            foreach (var row in rows) {
                var rowUsername = row.FindElementsByClassName("DataGridCell")[1].Text;
                if (user == rowUsername) {
                    userExists = true;
                    row.Click();
                }
            }
            if (effect == "shouldn't")
                Assert.IsFalse(userExists);
            else {
                Assert.IsTrue(userExists);
                var btnDeleteMember = driver.FindElementByAccessibilityId("btnDeleteMember");
                btnDeleteMember.Click();
            }

        }

        [When(@"I click Add team member button")]
        public void WhenIClickAddTeamMemberButton() {
            var driver = GuiDriver.GetDriver();
            var btnAddMember = driver.FindElementByAccessibilityId("btnAddMember");
            btnAddMember.Click();
        }
        
        [When(@"I write username ""([^""]*)""")]
        public void WhenIWriteUsername(string username) {
            var driver = GuiDriver.GetDriver();
            var txtUsername = driver.FindElementByAccessibilityId("txtUsername");
            txtUsername.SendKeys(username);
        }

        [Then(@"I should see Team member adding window")]
        public void ThenIShouldSeeTeamMemberAddingWindow() {
            var driver = GuiDriver.GetDriver();
            bool isAddMemberUCOpened = driver.FindElementByClassName("AddMemberUserControl") != null;
            Assert.IsTrue(isAddMemberUCOpened == true);
        }

        [Then(@"I should see a message: ""([^""]*)""")]
        public void ThenIShouldSeeAMessage(string errorMessage) {
            var driver = GuiDriver.GetDriver();
            var label = driver.FindElementByAccessibilityId("lblMessage");
            Assert.AreEqual(errorMessage, label.Text);
        }
        
        [When(@"I write the username (.*)")]
        public void WhenIWriteTheUsernameAddUser(string username) {
            var driver = GuiDriver.GetDriver();
            var txtUsername = driver.FindElementByAccessibilityId("txtUsername");
            txtUsername.SendKeys(username);
        }

        [When(@"the user (.*) (.*) to join the project")]
        public void WhenTheUserAddUserRefusesToJoinTheProject(string username, string decision) {
            SharedStepDefinitions.CloseApplication();
            SharedStepDefinitions.Login(username, "pass");
            var driver = GuiDriver.GetDriver();

            var btnInvites = driver.FindElementByAccessibilityId("btnCalls");
            btnInvites.Click();
            var dgInvitations = driver.FindElementByAccessibilityId("dgInvitations");
            var inviteRow = dgInvitations.FindElementsByClassName("DataGridRow")[0];
            inviteRow.Click();
            if (decision == "refuses") {
                var btnRejectInvitation = driver.FindElementByAccessibilityId("btnRejectInvitation");
                btnRejectInvitation.Click();

            } else {
                var btnAcceptInvitation = driver.FindElementByAccessibilityId("btnAcceptInvitation");
                btnAcceptInvitation.Click();
            }
        }

        [Then(@"the user (.*) (.*) see the project in his projects data grid")]
        public void ThenTheUserAddUserShouldntTheProjectInHisProjectsDataGrid(string username, string effect) {
            var driver = GuiDriver.GetDriver();
            var btnProjects = driver.FindElementByAccessibilityId("btnProjects");
            btnProjects.Click();

            var dgProjects = driver.FindElementByAccessibilityId("dgProjects");
            var rowsCount = dgProjects.FindElementsByClassName("DataGridRow").Count;

            if (effect == "should") {
                Assert.IsTrue(rowsCount == 1);
            } else {
                Assert.IsTrue(rowsCount == 0);
            }

            SharedStepDefinitions.CloseApplication();
            SharedStepDefinitions.Login("leader", "pass");
            driver = GuiDriver.GetDriver();
            dgProjects = driver.FindElementByAccessibilityId("dgProjects");
            var projectRow = dgProjects.FindElementsByClassName("DataGridRow")[0];
            projectRow.Click();
            var btnOpenProject = driver.FindElementByAccessibilityId("btnOpenProject");
            btnOpenProject.Click();
        }

        private void ClickUserInTeamMembersGridByUsername(string username) {
            var driver = GuiDriver.GetDriver();
            var dgTeamMembers = driver.FindElementByAccessibilityId("dgTeamMembers");
            var rows = dgTeamMembers.FindElementsByClassName("DataGridRow");

            foreach (var row in rows) {
                var rowUsername = row.FindElementsByClassName("DataGridCell")[1].Text;
                if (username == rowUsername) {
                    row.Click();
                    break;
                }
            }
        }
    }
}
