using AcceptanceTests.Support;
using FluentAssertions.Common;
using Microsoft.SqlServer.Server;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System;
using System.Drawing;
using System.Linq;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class TaskManagementfeatureStepDefinitions
    {
        [Given(@"A task with status (.*) exists")]
        public void GivenATaskWithStatusNijeZapocetExists(string status)
        {
            var driver = GuiDriver.GetDriver();

            var dgTasks = driver.FindElementByAccessibilityId("dgTasks");
            var rows = dgTasks.FindElementsByClassName("DataGridRow");

            bool taskExists = false;

            foreach (var row in rows) {
                if (row.FindElementsByClassName("DataGridCell")[7].FindElementByClassName("TextBlock").Text == status) {
                    taskExists = true;
                    break;
                }
            }

            if(!taskExists) {
                var btnAddTask = driver.FindElementByAccessibilityId("btnAddTask");
                btnAddTask.Click();

                var txtTaskName = driver.FindElementByAccessibilityId("txtTaskName");
                txtTaskName.SendKeys(status);

                var cmbPriority = driver.FindElementByAccessibilityId("cmbPriority");
                cmbPriority.Click();
                cmbPriority.SendKeys(Keys.ArrowDown);
                cmbPriority.SendKeys(Keys.ArrowDown);
                cmbPriority.SendKeys(Keys.Enter);

                var txtDueDate = driver.FindElementByAccessibilityId("PART_TextBox");
                txtDueDate.SendKeys("20. lipanj 2025. 12:00:00");

                var txtTaskDescription = driver.FindElementByAccessibilityId("txtDescription");
                txtTaskDescription.SendKeys(status);

                var ltvResponsibleMembers = driver.FindElementByAccessibilityId("ltvResponsibleMembers");
                ltvResponsibleMembers.FindElementByClassName("ListBoxItem").FindElementByClassName("TextBlock").Click();

                var btnCreateTask = driver.FindElementByAccessibilityId("btnAddTask");
                btnCreateTask.Click();

                switch (status) {
                    case "Nije započet":
                        break;
                    case "U tijeku":
                        SharedStepDefinitions.CloseApplication();
                        SharedStepDefinitions.Login("abernobic21", "abernobic21");
                        OpenFirstProject();
                        OpenTaskWithStatus("Nije započet");
                        StartTask();
                        SharedStepDefinitions.CloseApplication();
                        SharedStepDefinitions.Login("korime1", "loyinka1");
                        OpenFirstProject();
                        break;
                    case "Čeka pregled":
                        SharedStepDefinitions.CloseApplication();
                        SharedStepDefinitions.Login("abernobic21", "abernobic21");
                        OpenFirstProject();
                        OpenTaskWithStatus("Nije započet");
                        StartTask();
                        GiveForReview();
                        SharedStepDefinitions.CloseApplication();
                        SharedStepDefinitions.Login("korime1", "loyinka1");
                        OpenFirstProject();
                        break;
                }
            }
        }

        [When(@"I select a task with status (.*) in the List of tasks")]
        public void WhenISelectATaskWithStatusNijeZapocetInTheListOfTasks(string status)
        {
            var driver = GuiDriver.GetDriver();

            var dgTasks = driver.FindElementByAccessibilityId("dgTasks");
            var rows = dgTasks.FindElementsByClassName("DataGridRow");

            foreach (var row in rows) {
                if (row.FindElementsByClassName("DataGridCell")[7].FindElementByClassName("TextBlock").Text == status) {
                    row.Click();
                    break;
                }
            }
        }

        [When(@"I click OpenTask")]
        public void WhenIClickOpenTask()
        {
            var driver = GuiDriver.GetDriver();

            var btnOpenTask = driver.FindElementByAccessibilityId("btnOpenTask");

            btnOpenTask.Click();
        }

        [When(@"I click FinishTask")]
        public void WhenIClickFinishTask()
        {
            var driver = GuiDriver.GetDriver();

            var btnFinishTask = driver.FindElementByAccessibilityId("btnFinishTask");

            btnFinishTask.Click();
        }

        [When(@"I click ReturnForRework")]
        public void WhenIClickReturnForRework() {
            var driver = GuiDriver.GetDriver();

            var btnReturnForRework = driver.FindElementByAccessibilityId("btnReturnForRework");
            btnReturnForRework.Click();
        }


        [Then(@"I should see (.*) status in the status field")]
        public void ThenIShouldSeeUTijekuStatusInTheStatusField(string expectedStatus)
        {
            var driver = GuiDriver.GetDriver();

            var txtTaskStatus = driver.FindElementByAccessibilityId("txtTaskStatus");
            string actualStatus = txtTaskStatus.Text;

            Assert.AreEqual(expectedStatus, actualStatus);
        }

        public void OpenFirstProject() {
            var driver = GuiDriver.GetDriver();

            var dgProjects = driver.FindElementByAccessibilityId("dgProjects");
            dgProjects.FindElementByClassName("DataGridRow").Click();

            var btnOpenProject = driver.FindElementByAccessibilityId("btnOpenProject");
            btnOpenProject.Click();
        }

        public void OpenTaskWithStatus(string status) {
            var driver = GuiDriver.GetDriver();

            var dgTasks = driver.FindElementByAccessibilityId("dgTasks");
            var rows = dgTasks.FindElementsByClassName("DataGridRow");

            foreach (var row in rows) {
                if (row.FindElementsByClassName("DataGridCell")[7].FindElementByClassName("TextBlock").Text == status) {
                    row.Click();
                    break;
                }
            }

            var btnOpenTask = driver.FindElementByAccessibilityId("btnOpenTask");
            btnOpenTask.Click();
        }

        public void StartTask() {
            var driver = GuiDriver.GetDriver();

            var btnStartTask = driver.FindElementByAccessibilityId("btnStartTask");
            btnStartTask.Click();
        }

        public void GiveForReview() {
            var driver = GuiDriver.GetDriver();

            var btnGiveForReview = driver.FindElementByAccessibilityId("btnGiveForReview");
            btnGiveForReview.Click();
        }

        [When(@"I input (.*) in the Comment field")]
        public void WhenIInputKomentarInTheCommentField(string comment) {
            var driver = GuiDriver.GetDriver();

            var txtComment = driver.FindElementByAccessibilityId("txtComment");
            txtComment.SendKeys(comment);
        }

        [When(@"I click AddComment")]
        public void WhenIClickAddComment() {
            var driver = GuiDriver.GetDriver();

            var btnAddComment = driver.FindElementByAccessibilityId("btnAddComment");
            btnAddComment.Click();
        }

        [Then(@"I should see (.*) in the List of comments")]
        public void ThenIShouldSeeKomentarInTheListOfComments(string comment) {
            var driver = GuiDriver.GetDriver();

            var dgComments = driver.FindElementByAccessibilityId("dgComments");
            var rows = dgComments.FindElementsByClassName("DataGridRow");

            bool commentExists = false;

            foreach(var row in rows) {
                if (row.FindElementsByClassName("DataGridCell")[0].FindElementByClassName("TextBlock").Text == comment) {
                    commentExists = true;
                    break;
                }
            }

            Assert.IsTrue(commentExists);
        }

        [When(@"I create a task with (.*) task name")]
        public void WhenICreateATaskWithTroskoviNulaTaskName(string taskName) {
            var driver = GuiDriver.GetDriver();

            var btnAddTask = driver.FindElementByAccessibilityId("btnAddTask");
            btnAddTask.Click();


            var txtTaskName = driver.FindElementByAccessibilityId("txtTaskName");
            txtTaskName.SendKeys(taskName);

            var cmbPriority = driver.FindElementByAccessibilityId("cmbPriority");
            cmbPriority.Click();
            cmbPriority.SendKeys(Keys.ArrowDown);
            cmbPriority.SendKeys(Keys.ArrowDown);
            cmbPriority.SendKeys(Keys.Enter);

            var txtDueDate = driver.FindElementByAccessibilityId("PART_TextBox");
            txtDueDate.SendKeys("20. lipnja 2025. 12:00:00");

            var txtDescription = driver.FindElementByAccessibilityId("txtDescription");
            txtDescription.SendKeys(taskName);

            var ltvResponsibleMembers = driver.FindElementByAccessibilityId("ltvResponsibleMembers");
            ltvResponsibleMembers.FindElementByClassName("ListBoxItem").FindElementByClassName("TextBlock").Click();

            var btnCreateTask = driver.FindElementByAccessibilityId("btnAddTask");
            btnCreateTask.Click();
        }

        [When(@"I input (.*) in the Expenses field")]
        public void WhenIInputInTheExpensesField(string expenses) {
            var driver = GuiDriver.GetDriver();

            var txtExpenses = driver.FindElementByAccessibilityId("PART_TextBox");
            txtExpenses.SendKeys(expenses);
        }

        [When(@"I click Exit task")]
        public void WhenIClickExitTask() {
            var driver = GuiDriver.GetDriver();

            var btnExitTask = driver.FindElementByClassName("BackButton");
            btnExitTask.Click();
        }

        [Then(@"I should see a task with (.*) task name and (.*) expenses in the Task list")]
        public void ThenIShouldSeeATaskWithTroskoviNulaTaskNameAndExpensesInTheTaskList(string taskName, string expenses) {
            var driver = GuiDriver.GetDriver();

            var dgTasks = driver.FindElementByAccessibilityId("dgTasks");
            var rows = dgTasks.FindElementsByClassName("DataGridRow");
            bool isTaskInList = false;


            foreach (var row in rows) {
                if (row.FindElementsByClassName("DataGridCell")[0].FindElementByClassName("TextBlock").Text == taskName && row.FindElementsByClassName("DataGridCell")[3].FindElementByClassName("TextBlock").Text == expenses)
                    isTaskInList = true;
            }

            Assert.IsTrue(isTaskInList);
        }

        [AfterScenario("finishTaskWithExpenses", Order = 0)]
        public void LastTaskCleanup() {
            var driver = GuiDriver.GetDriver();

            var dgTasks = driver.FindElementByAccessibilityId("dgTasks");
            var rows = dgTasks.FindElementsByClassName("DataGridRow");

            rows.Last().Click();

            var btnDeleteTask = driver.FindElementByAccessibilityId("btnDeleteTask");
            btnDeleteTask.Click();
        }

        [AfterScenario("finishTask", Order = 0)]
        public void TaskCleanup() {
            var driver = GuiDriver.GetDriver();

            var btnBack = driver.FindElementByClassName("BackButton");
            btnBack.Click();

            var dgTasks = driver.FindElementByAccessibilityId("dgTasks");
            var rows = dgTasks.FindElementsByClassName("DataGridRow");

            rows.Last().Click();

            var btnDeleteTask = driver.FindElementByAccessibilityId("btnDeleteTask");
            btnDeleteTask.Click();
        }
    }
}
