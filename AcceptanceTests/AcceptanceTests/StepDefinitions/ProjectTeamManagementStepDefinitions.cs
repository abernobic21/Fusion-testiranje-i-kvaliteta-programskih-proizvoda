using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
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

        [Then(@"I should not see user (.*) in the Team members data grid")]
        public void ThenIShouldNotSeeUserRemoveUserInTheTeamMembersDataGrid(string user) {
            var driver = GuiDriver.GetDriver();
            var dgTeamMembers = driver.FindElementByAccessibilityId("dgTeamMembers");
            var rows = dgTeamMembers.FindElementsByClassName("DataGridRow");
            bool removedUserExists = false;
            foreach (var row in rows) {
                var rowUsername = row.FindElementsByClassName("DataGridCell")[1].Text;
                if (user == rowUsername) {
                    removedUserExists = true;
                }
            }
            Assert.IsFalse(removedUserExists);
        }

        private void ClickUserInTeamMembersGridByUsername(string username) {
            var driver = GuiDriver.GetOrCreateDriver();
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
