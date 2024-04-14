using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class MemberTaskManagingStepDefinitions
    {
        [Given(@"there is a task assigned to me")]
        public void GivenThereIsATaskAssignedToMe()
        {
            SharedStepDefinitions.Login("VoditeljProjekta", "Password123");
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

            SharedStepDefinitions.CloseApplication();

        }

        [Given(@"I am on the details screen of the task")]
        public void GivenIAmOnTheDetailsScreenOfTheTask()
        {

            var driver = GuiDriver.GetDriver();

            var btnMyProcjets = driver.FindElementByAccessibilityId("btnProjects");
            btnMyProcjets.Click();

            var projectsDataGrid = driver.FindElementByAccessibilityId("dgProjects");
            var firstRow = projectsDataGrid.FindElementsByClassName("DataGridRow")[0];
            firstRow.Click();
            var btnOpenProject = driver.FindElementByAccessibilityId("btnOpenProject");
            btnOpenProject.Click();


            var dgTasks = driver.FindElementByAccessibilityId("dgTasks");
            var row = dgTasks.FindElementsByClassName("DataGridRow")[0];

            row.Click();

            var btnOpenTask = driver.FindElementByAccessibilityId("btnOpenTask");
            btnOpenTask.Click();
        }


        [When(@"I click the button for starting a task")]
        [Given(@"the task is in progress")]
        public void WhenIClickTheButtonForStartingATask()
        {
            var driver = GuiDriver.GetDriver();

            var btnOpenTask = driver.FindElementByAccessibilityId("btnStartTask");
            btnOpenTask.Click();
        }

        [Then(@"the status of the task should be (.*)")]
        public void ThenTheStatusOfTheTaskShouldBeUTijeku(string expectedStatus)
        {
            var driver = GuiDriver.GetDriver();

            var txtTaskStatus = driver.FindElementByAccessibilityId("txtTaskStatus");

            bool isCorrect = txtTaskStatus.Text == expectedStatus;
            Assert.IsTrue(isCorrect);
        }

        [Then(@"I should see controls for making comments")]
        public void ThenIShouldSeeControlsForMakingComments()
        {
            var driver = GuiDriver.GetDriver();

            bool btnAddCommentIsVisible = true;
            bool txtCommentIsVisible = true;
            try
            {
                driver.FindElementByAccessibilityId("btnAddComment");
            }
            catch
            {
                btnAddCommentIsVisible = false;
            }
            try
            {
                driver.FindElementByAccessibilityId("txtComment");

            }
            catch
            {
                txtCommentIsVisible = false;
            }

            Assert.IsTrue(btnAddCommentIsVisible && txtCommentIsVisible);

        }

        [Then(@"I should see the button for giving the task for a review")]
        public void ThenIShouldSeeAButtonForGivingTheTaskForAReview()
        {
            var driver = GuiDriver.GetDriver();

            bool btnGiveForReviewIsVisible = true;

            try
            {
                driver.FindElementByAccessibilityId("btnGiveForReview");
            }
            catch
            {
                btnGiveForReviewIsVisible = false;
            }

            Assert.IsTrue(btnGiveForReviewIsVisible);

        }

        [When(@"I click the button for giving a task for a review")]
        public void WhenIClickTheButtonForGivingATaskForAReview()
        {
            var driver = GuiDriver.GetDriver();

            var btnOpenTask = driver.FindElementByAccessibilityId("btnGiveForReview");
            btnOpenTask.Click();
        }

        [Then(@"I should not be able to see the button for giving a task for a review anymore")]
        public void ThenIShouldNotBeAbleToSeeTheButtonForGivingATaskForAReviewAnymore()
        {
            var driver = GuiDriver.GetDriver();
            
            bool btnGiveForReviewIsInvisible = false;

            try
            {
                driver.FindElementByAccessibilityId("btnGiveForReview");
            }
            catch
            {
                btnGiveForReviewIsInvisible = true;
            }

            Assert.IsTrue(btnGiveForReviewIsInvisible);

        }


    }
}
