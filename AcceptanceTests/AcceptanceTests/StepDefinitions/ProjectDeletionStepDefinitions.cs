using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class ProjectDeletionStepDefinitions
    {
        [When(@"I select the project")]
        public void WhenIClickOnTheProject() {
            var driver = GuiDriver.GetDriver();
            var projectsDataGrid = driver.FindElementByAccessibilityId("dgProjects");
            var firstRow = projectsDataGrid.FindElementsByClassName("DataGridRow")[0];
            firstRow.Click();
        }

        [When(@"I click Open project button")]
        public void WhenIClickOpenProjectButton()
        {
            var driver = GuiDriver.GetDriver();
            var btnOpenProject = driver.FindElementByAccessibilityId("btnOpenProject");
            btnOpenProject.Click();
        }

        [Then(@"Project data window should open")]
        public void ThenProjectDataWindowOpens()
        {
            var driver = GuiDriver.GetDriver();
            var openedProjectDataWindow = driver.FindElementByClassName("ProjectDetailsUserControl") != null;
            Assert.IsTrue(openedProjectDataWindow == true);
        }

        [Then(@"I click icon Delete project")]
        public void ThenIClickIconDeleteProject()
        {
            var driver = GuiDriver.GetDriver();
            var icons = driver.FindElementsByClassName("Image");
            icons.ElementAt(2).Click();
        }

        [Then(@"I should see a confirmation window for deleting a project")]
        public void ThenIShouldSeeAnConfirmationWindowForDeletingAProject()
        {
            var driver = GuiDriver.GetDriver();
            var confirmationWindow = driver.FindElementByClassName("#32770") != null;
            Assert.IsTrue(confirmationWindow == true);
            var yesButton = driver.FindElementByAccessibilityId("6");
            yesButton.Click();
        }

        [When(@"I click icon Delete project")]
        public void WhenIClickIconDeleteProject() {
            var driver = GuiDriver.GetDriver();
            var icons = driver.FindElementsByClassName("Image");
            icons.ElementAt(2).Click();
        }

        [When(@"I click option No")]
        public void ThenIClickOptionNo() {
            var driver = GuiDriver.GetDriver();
            var noButton = driver.FindElementByAccessibilityId("7");
            noButton.Click();
       }

        [When(@"I click option Yes")]
        public void ThenIClickOptionYes() {
            var driver = GuiDriver.GetDriver();
            var yesButton = driver.FindElementByAccessibilityId("6");
            yesButton.Click();
        }

        [Then(@"the project should not exist in the data grid")]
        public void ThenTheProjectShouldNotExistInTheDataGrid() {
            var driver = GuiDriver.GetDriver();
            var projectsDataGrid = driver.FindElementByAccessibilityId("dgProjects");
            var rows = projectsDataGrid.FindElementsByClassName("DataGridRow");
            bool gridIsEmpty = rows.Count == 0;
            Assert.IsTrue(gridIsEmpty);
        }

        [Then(@"I should be back on the Project details window")]
        public void ThenIShouldBeBack() {
            var driver = GuiDriver.GetDriver();
            var openedProjectDataWindow = driver.FindElementByClassName("ProjectDetailsUserControl") != null;
            Assert.IsTrue(openedProjectDataWindow);
        }

    }
}
