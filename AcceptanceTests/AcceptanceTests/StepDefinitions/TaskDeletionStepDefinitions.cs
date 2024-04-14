using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TechTalk.SpecFlow;
using TechTalk.SpecFlow.Assist.ValueRetrievers;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class TaskDeletionStepDefinitions
    {
        [When(@"I click Delete button")]
        public void WhenIClickDeleteButton() {
            var driver = GuiDriver.GetDriver();

            var btnDeleteTask = driver.FindElementByAccessibilityId("btnDeleteTask");
            btnDeleteTask.Click();
        }

        [Then(@"I should not see a message box for deleting the task")]
        public void ThenIShouldNotSeeAMessageBoxForDeletingTheTask()
        {
            var driver = GuiDriver.GetDriver();

            bool isMessageBoxVisible = false;

            try {
                isMessageBoxVisible = driver.FindElementByClassName("32770") != null;

                Assert.IsFalse(isMessageBoxVisible);
            } catch {
                Assert.IsFalse(isMessageBoxVisible);
            }
        }

        [Then(@"I should see (.*) on the List of tasks")]
        public void ThenIShouldSeeZadatakZaBrisanjeOnTheListOfTasks(string taskName)
        {
            var driver = GuiDriver.GetDriver();

            var dgTasks = driver.FindElementByAccessibilityId("dgTasks");
            var rows = dgTasks.FindElementsByClassName("DataGridRow");
            bool isTaskInList = false;

            foreach (var row in rows) {
                if (row.FindElementByClassName("DataGridCell").FindElementByClassName("TextBlock").Text == taskName)
                    isTaskInList = true;
            }

            Assert.IsTrue(isTaskInList);
        }

        [When(@"I click (.*) in the List of tasks")]
        public void WhenIClickZadatakZaBrisanjeInTheListOfTasks(string taskName) {
            var driver = GuiDriver.GetDriver();

            var dgTasks = driver.FindElementByAccessibilityId("dgTasks");
            var rows = dgTasks.FindElementsByClassName("DataGridRow");

            foreach (var row in rows) {
                if (row.FindElementByClassName("DataGridCell").FindElementByClassName("TextBlock").Text == taskName) {
                    row.Click();
                    break;
                }
            }

        }

        [Then(@"I should see a message box for deleting the task")]
        public void ThenIShouldSeeAMessageBoxForDeletingTheTask() {
            var driver = GuiDriver.GetDriver();

            bool isMessageBoxVisible = false;

            try {
                isMessageBoxVisible = driver.FindElementByClassName("32770") != null;

                Assert.IsTrue(isMessageBoxVisible);
            } catch {
                Assert.IsTrue(isMessageBoxVisible);
            }
        }

        [When(@"I click Cancel button in the message box")]
        public void WhenIClickCancelButtonInTheMessageBox() {
            var driver = GuiDriver.GetDriver();

            var btnClose = driver.FindElementByAccessibilityId("Close");
            btnClose.Click();
        }

        [When(@"I click Delete button in the message box")]
        public void WhenIClickDeleteButtonInTheMessageBox() {
            var driver = GuiDriver.GetDriver();

            var btnDelete = driver.FindElementByAccessibilityId("2");
            btnDelete.Click();
        }

        [Then(@"I should not see (.*) on the List of tasks")]
        public void ThenIShouldNotSeeZadatakZaBrisanjeOnTheListOfTasks(string taskName) {
            var driver = GuiDriver.GetDriver();

            var dgTasks = driver.FindElementByAccessibilityId("dgTasks");
            var rows = dgTasks.FindElementsByClassName("DataGridRow");
            bool isTaskInList = false;

            foreach (var row in rows) {
                if (row.FindElementByClassName("DataGridCell").FindElementByClassName("TextBlock").Text == taskName)
                    isTaskInList = true;
            }

            Assert.IsFalse(isTaskInList);
        }


    }
}
