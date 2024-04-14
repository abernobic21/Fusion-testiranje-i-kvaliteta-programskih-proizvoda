using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class ProjectFinishingStepDefinitions
    {
        private int numberOfFinishedProjects;


        [When(@"I click Finish project button")]
        public void WhenIClickFinishProjectButton() {
            var driver = GuiDriver.GetOrCreateDriver();
            var btnDelete = driver.FindElementByAccessibilityId("btnFinishProject");
            btnDelete.Click();
        }

        [Then(@"I should see a confirmation window for finishing a project")]
        public void ThenIShouldSeeAConfirmationWindowForFinishingAProject() {
            var driver = GuiDriver.GetDriver();
            var confirmationWindow = driver.FindElementByClassName("#32770") != null;
            Assert.IsTrue(confirmationWindow == true);
            var btnYes = driver.FindElementByAccessibilityId("7");
            btnYes.Click();
        }

        [When(@"I click My finished projects button")]
        public void WhenIClickMyFinishedProjects() {
            var driver = GuiDriver.GetDriver();
            var btnFinishedProjects = driver.FindElementByAccessibilityId("btnFinishedProjects");
            btnFinishedProjects.Click();
        }

        [Then(@"I should see a data grid that contains my finished projects")]
        public void ThenIShouldSeeADataGridThatContainsMyFinishedProjects() {
            var driver = GuiDriver.GetDriver();
            bool isMyFinishedProjectsWindowOpened = driver.FindElementByClassName("FinishedProjectsUserControl") != null;
            Assert.IsTrue(isMyFinishedProjectsWindowOpened == true);
        }

        [When(@"I click Open finished project button")]
        public void WhenIClickOpenFinishedProjectButton() {
            var driver = GuiDriver.GetDriver();
            var btnFinishedProjects = driver.FindElementByAccessibilityId("btnOpenFinishedProject");
            btnFinishedProjects.Click();
        }

        [Then(@"I should see Finished project details window")]
        public void ThenIShouldSeeFinishedProjectDetailsWindow() {
            var driver = GuiDriver.GetDriver();
            bool isMyFinishedProjectsWindowOpened = driver.FindElementByClassName("FinishedProjectDetailsUserControl") != null;
            Assert.IsTrue(isMyFinishedProjectsWindowOpened == true);
        }

        [When(@"I select the finished project")]
        public void WhenISelectTheFinishedProject() {
            var driver = GuiDriver.GetDriver();
            var projectsDataGrid = driver.FindElementByAccessibilityId("dgFinishedProjects");
            var firstRow = projectsDataGrid.FindElementsByClassName("DataGridRow")[1];
            firstRow.Click();
        }
    }
}
