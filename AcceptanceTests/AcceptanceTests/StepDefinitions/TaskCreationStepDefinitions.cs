using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Win32;
using OpenQA.Selenium;
using System;
using System.Linq;
using System.Runtime.Serialization;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class TaskCreationStepDefinitions
    {
        [Given(@"I am on my project window")]
        public void GivenIAmOnMyProjectWindow()
        {
            var driver = GuiDriver.GetDriver();
            var projectsDataGrid = driver.FindElementByAccessibilityId("dgProjects");
            var firstRow = projectsDataGrid.FindElementsByClassName("DataGridRow")[0];
            firstRow.Click();
            var btnOpenProject = driver.FindElementByAccessibilityId("btnOpenProject");
            btnOpenProject.Click();
        }

        [When(@"I click Create task button")]
        public void WhenIClickCreateTaskButton() {

            var driver = GuiDriver.GetDriver();

            var btnAddTask = driver.FindElementByAccessibilityId("btnAddTask");
            btnAddTask.Click();

        }

        [Then(@"I should see the Task creation window")]
        public void ThenIShouldSeeTheTaskCreationWindow()
        {
            var driver = GuiDriver.GetDriver();

            bool isTaskCreationWindowOpened = driver.FindElementByClassName("AddTaskUserControl") != null;

            Assert.IsTrue(isTaskCreationWindowOpened);
        }

        [When(@"I click Cancel button")]
        public void WhenIClickCancelButton() {
            var driver = GuiDriver.GetDriver();

            var btnCancel = driver.FindElementByAccessibilityId("btnCancel");
            btnCancel.Click();
        }

        [Then(@"I should not see the Task creation window")]
        public void ThenIShouldNotSeeTheTaskCreationWindow() {
            var driver = GuiDriver.GetDriver();

            bool isTaskCreationWindowOpened;
            try {
                isTaskCreationWindowOpened = driver.FindElementByClassName("AddTaskUserControl") != null;
            } catch {
                isTaskCreationWindowOpened = false;
            }

            Assert.IsFalse(isTaskCreationWindowOpened);
        }





        [Given(@"Im on the Task Creation window")]
        public void GivenImOnTheTaskCreationWindow() {
            var driver = GuiDriver.GetDriver();

            var btnAddTask = driver.FindElementByAccessibilityId("btnAddTask");
            btnAddTask.Click();
        }

        [When(@"I input (.*) in the task name field")]
        public void WhenIInputNazivZadatkaInTheTaskNameField(string taskName) {
            var driver = GuiDriver.GetDriver();
            
            var txtTaskName = driver.FindElementByAccessibilityId("txtTaskName");

            txtTaskName.SendKeys(taskName);
        }

        [When(@"I select (.*) in the priority dropdown")]
        public void WhenISelectHighInThePriorityDropdown(string priority) {
            var driver = GuiDriver.GetDriver();

            var cmbPriority = driver.FindElementByAccessibilityId("cmbPriority");

            switch (priority) {
                case "Nizak":
                    cmbPriority.Click();
                    cmbPriority.SendKeys(Keys.ArrowDown);
                    cmbPriority.SendKeys(Keys.Enter);
                    break;
                case "Srednji":
                    cmbPriority.Click();
                    cmbPriority.SendKeys(Keys.ArrowDown);
                    cmbPriority.SendKeys(Keys.ArrowDown);
                    cmbPriority.SendKeys(Keys.Enter);
                    break;
                case "Visok":
                    cmbPriority.Click();
                    cmbPriority.SendKeys(Keys.ArrowDown);
                    cmbPriority.SendKeys(Keys.ArrowDown);
                    cmbPriority.SendKeys(Keys.ArrowDown);
                    cmbPriority.SendKeys(Keys.Enter);
                    break;
                case "":
                    break;
            }
        }

        [When(@"I input (.*) in the due date field")]
        public void WhenIInput_InTheDueDateField(string dueDate) {
            var driver = GuiDriver.GetDriver();

            var txtDueDate = driver.FindElementByAccessibilityId("PART_TextBox");
            txtDueDate.SendKeys(dueDate);
        }
        
        [When(@"I input (.*) in the description field")]
        public void WhenIInputOpisZadatkaInTheDescriptionField(string description) {
            var driver = GuiDriver.GetDriver();

            var txtDescription = driver.FindElementByAccessibilityId("txtDescription");
            txtDescription.SendKeys(description);
        }
        
        [When(@"I select (.*) in the task members field")]
        public void WhenISelectKorimeInTheTaskMembersField(string username) {
            var driver = GuiDriver.GetDriver();

            var ltvResponsibleMembers = driver.FindElementByAccessibilityId("ltvResponsibleMembers");
            var rows = ltvResponsibleMembers.FindElementsByClassName("ListBoxItem");

            bool selectAll = false;

            if (username == "*")
                selectAll = true;

            foreach(var row in rows) {
                if (row.FindElementByClassName("TextBlock").Text == username || selectAll) {
                    row.Click();
                }
            }
        }

        [Then(@"I should be on my project window")]
        public void ThenIShouldBeOnMyProjectWindow() {
            var driver = GuiDriver.GetDriver();

            bool isMyProjetWindowOpened = driver.FindElementByClassName("ProjectDetailsUserControl") != null;

            Assert.IsTrue(isMyProjetWindowOpened);

        }

        [Then(@"I should see a task with (.*) task name in the Task list")]
        public void ThenIShouldSeeATaskWithNayivYadatkaTaskNameInTheTaskList(string taskName) {
   
        var driver = GuiDriver.GetDriver();

            var dgTasks = driver.FindElementByAccessibilityId("dgTasks");
            var rows = dgTasks.FindElementsByClassName("DataGridRow");
            bool isTaskInList = false;

            foreach(var row in rows) {
                if (row.FindElementsByClassName("DataGridRow")[0].FindElementByClassName("DataGridCell").FindElementByClassName("TextBlock").Text == taskName)
                    isTaskInList = true;
            }

            Assert.IsTrue(isTaskInList);
        }


        [Then(@"I should see a (.*) Task creation message")]
        public void ThenIShouldSeeAKrivoUpisaniPodaciTaskCreationMessage(string expectedMessage) {
            var driver = GuiDriver.GetDriver();
     
                var lblWrongData = driver.FindElementByAccessibilityId("lblWrongData");
                string actualMessage = lblWrongData.Text;

                Assert.AreEqual(expectedMessage, actualMessage);
        }

        [AfterScenario("succesfullTaskCreation", Order = 0)]
        public void TaskCleanUp() {
            var driver = GuiDriver.GetDriver();

            var dgTasks = driver.FindElementByAccessibilityId("dgTasks");
            var rows = dgTasks.FindElementsByClassName("DataGridRow");
            var btnDeleteTask = driver.FindElementByAccessibilityId("btnDeleteTask");

            rows.Last().Click();
            btnDeleteTask.Click();
        }


        [Given(@"A task with a task with actual name (.*) and name (.*) exists")]
        public void GivenATaskWithATaskWithActualNameZadatakZaBrisanjeAndNameYadatakYaBrisanjeExists(string actualTaskName, string taskName) {
    
            var driver = GuiDriver.GetDriver();

            var dgTasks = driver.FindElementByAccessibilityId("dgTasks");
            var rows = dgTasks.FindElementsByClassName("DataGridRow");
            bool isTaskInList = false;

            foreach (var row in rows) {
                if (row.FindElementsByClassName("DataGridRow")[0].FindElementByClassName("DataGridCell").FindElementByClassName("TextBlock").Text == actualTaskName)
                    isTaskInList = true;
            }

            if (!isTaskInList) {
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
                txtDueDate.SendKeys("20. lipanj 2025. 12:00:00");

                var txtDescription = driver.FindElementByAccessibilityId("txtDescription");
                txtDescription.SendKeys(taskName);

                var ltvResponsibleMembers = driver.FindElementByAccessibilityId("ltvResponsibleMembers");
                ltvResponsibleMembers.FindElementByClassName("ListBoxItem").FindElementByClassName("TextBlock").Click();

                var btnCreateTask = driver.FindElementByAccessibilityId("btnAddTask");
                btnCreateTask.Click();



            }
        }

        [AfterScenario("takenTaskName", Order = 0)]
        public void DeleteTakenTask() {
            var driver = GuiDriver.GetDriver();

            bool isFailed = true;

            if (driver.FindElementByClassName("ProjectDetailsUserControl") == null) {
                var btnCancel = driver.FindElementByAccessibilityId("btnCancel");
                btnCancel.Click();
                isFailed = false;
            }

            var dgTasks = driver.FindElementByAccessibilityId("dgTasks");
            var rows = dgTasks.FindElementsByClassName("DataGridRow");
            var btnDeleteTask = driver.FindElementByAccessibilityId("btnDeleteTask");
            if (isFailed) {
                rows.Last().Click();
                btnDeleteTask.Click();
                rows = dgTasks.FindElementsByClassName("DataGridRow");
            }
            rows.Last().Click();
            btnDeleteTask.Click();
        }

        [Then(@"The due date field should be empty")]
        public void ThenTheDueDateFieldShouldBeEmpty() {
            var driver = GuiDriver.GetDriver();

            var txtDueDate = driver.FindElementByAccessibilityId("PART_TextBox");
            
            Assert.IsTrue(txtDueDate.Text == "");
        }

        [Then(@"The task name field should have a maximum of (.*) characters")]
        public void ThenTheTaskNameFieldShouldHaveAMaximumOfCharacters(int expectedLength) {
            var driver = GuiDriver.GetDriver();

            var txtTaskName = driver.FindElementByAccessibilityId("txtTaskName");

            int actualLength = txtTaskName.Text.Length;

            Assert.AreEqual(expectedLength, actualLength);
        }

        [When(@"I enter a (.*) characters long description in the description field")]
        public void WhenIEnterACharactersLongDescriptionInTheDescriptionField(int inputLength) {

            var longDescription = new string('x', inputLength);
            var driver = GuiDriver.GetDriver();
            var txtDescription = driver.FindElementByAccessibilityId("txtDescription");
            txtDescription.SendKeys(longDescription);
        }

        [Then(@"The description field should have a maximum of (.*) characters")]
        public void ThenTheDescriptionFieldShouldHaveAMaximumOfCharacters(int expectedLength) {
            var driver = GuiDriver.GetDriver();

            var txtDescription = driver.FindElementByAccessibilityId("txtDescription");

            int actualLength = txtDescription.Text.Length;

            Assert.AreEqual(actualLength, expectedLength);

        }
    }
}
