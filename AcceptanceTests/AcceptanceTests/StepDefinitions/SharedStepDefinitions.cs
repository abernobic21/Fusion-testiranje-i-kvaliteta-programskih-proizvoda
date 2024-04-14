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

        [AfterScenario("SuccessfulProjectCreation", "UpdateProjectWindow", "FailedProjectUpdate", "SuccessfulProjectUpdate", "DeleteProjectWindow", "ConfirmDeletion", "CancelDeletion", "FinishingConfirmationBoxVisibility", "CancelFinishing", Order = 0)]
        public void DeleteAllUserProjects() 
        {
            var driver = GuiDriver.GetDriver();
            var myProjectsButton = driver.FindElementByAccessibilityId("btnProjects");
            myProjectsButton.Click();
            var dataGrid = driver.FindElementByAccessibilityId("dgProjects");
            var rows = dataGrid.FindElementsByClassName("DataGridRow");
            var openProjectButton = driver.FindElementByAccessibilityId("btnOpenProject");
            foreach (var row in rows) {
                row.Click();
                openProjectButton.Click();
                var icons = driver.FindElementsByClassName("Image");
                icons.ElementAt(2).Click();
                var yesButton = driver.FindElementByAccessibilityId("6");
                yesButton.Click();
            }
        }

        [AfterScenario("RemoveTeamMember", Order = 0)]
        public void InviteRemovedUser() 
        {
            var driver = GuiDriver.GetOrCreateDriver();
            var btnProjects = driver.FindElementByAccessibilityId("btnProjects");
            btnProjects.Click();

            var dgProjects = driver.FindElementByAccessibilityId("dgProjects");
            var projectRow = dgProjects.FindElementsByClassName("DataGridRow")[0];
            projectRow.Click();
            var btnOpenProject = driver.FindElementByAccessibilityId("btnOpenProject");
            btnOpenProject.Click();

            var btnAddMember = driver.FindElementByAccessibilityId("btnAddMember");
            btnAddMember.Click();
            var txtUsername = driver.FindElementByAccessibilityId("txtUsername");
            txtUsername.SendKeys("removeUser");
            var btnAddNewMember = driver.FindElementByAccessibilityId("btnAddMember");
            btnAddNewMember.Click();

            CloseApplication();
            Login("removeUser", "pass");
            driver = GuiDriver.GetDriver();
            var btnInvites = driver.FindElementByAccessibilityId("btnCalls");
            btnInvites.Click();
            var dgInvitations = driver.FindElementByAccessibilityId("dgInvitations");
            var inviteRow = dgInvitations.FindElementsByClassName("DataGridRow")[0];
            inviteRow.Click();
            var btnAcceptInvitation = driver.FindElementByAccessibilityId("btnAcceptInvitation");
            btnAcceptInvitation.Click();
            CloseApplication();
        }


        [Given(@"there is a task assigned to me")]
        public void GivenThereIsATaskAssignedToMe()
        {
            Login("VoditeljProjekta", "Password123");
            var driver = GuiDriver.GetDriver();

            var btnMyProcjets = driver.FindElementByAccessibilityId("btnProjects");
            btnMyProcjets.Click();

            var projectsDataGrid = driver.FindElementByAccessibilityId("dgProjects");
            var firstRow = projectsDataGrid.FindElementsByClassName("DataGridRow")[0];
            firstRow.Click();
            var btnOpenProject = driver.FindElementByAccessibilityId("btnOpenProject");
            btnOpenProject.Click();

            var btnDeleteTask = driver.FindElementByAccessibilityId("btnDeleteTask");
            var dgTasks = driver.FindElementByAccessibilityId("dgTasks");
            var rows = dgTasks.FindElementsByClassName("DataGridRow");

            foreach (var row in rows)
            {
                row.Click();
                btnDeleteTask.Click();
            }
            var btnAddTask = driver.FindElementByAccessibilityId("btnAddTask");
            btnAddTask.Click();

            var txtTaskName = driver.FindElementByAccessibilityId("txtTaskName");
            txtTaskName.SendKeys("Zadatak");

            var cmbPriority = driver.FindElementByAccessibilityId("cmbPriority");
            cmbPriority.Click();

            var prioritiyOption = driver.FindElementByName("Nizak");
            prioritiyOption.Click();

            var txtDueDate = driver.FindElementByAccessibilityId("PART_TextBox");
            txtDueDate.SendKeys("30. prosinca 2025. 0:00:00");

            var txtDescription = driver.FindElementByAccessibilityId("txtDescription");
            txtDescription.SendKeys("Opis");


            var ltvResponsibleMembers = driver.FindElementByAccessibilityId("ltvResponsibleMembers");
            rows = ltvResponsibleMembers.FindElementsByClassName("ListBoxItem");

            foreach (var row in rows)
            {
                row.Click();
            }

            btnAddTask = driver.FindElementByAccessibilityId("btnAddTask");
            btnAddTask.Click();

            CloseApplication();

        }

    }

}
