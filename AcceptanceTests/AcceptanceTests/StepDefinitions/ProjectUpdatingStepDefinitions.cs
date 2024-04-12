using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using System.Xml.Linq;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class ProjectUpdatingStepDefinitions
    {
        [Given(@"I am leading a project")]
        public void GivenIAmAProjectLeaderOfAnExistingProject() {
            var driver = GuiDriver.GetDriver();
            var projectsDataGrid = driver.FindElementByAccessibilityId("dgProjects");
            bool projectExists = true;
            
            try {
                var firstRow = projectsDataGrid.FindElementsByClassName("DataGridRow")[0];
            } catch {
                projectExists = false;
            }

            if (!projectExists) {
                var btnCreateProject = driver.FindElementByAccessibilityId("btnCreateProject");
                btnCreateProject.Click();
                var txtProjectName = driver.FindElementByAccessibilityId("txtName");
                var PART_TextBoxes = driver.FindElementsByAccessibilityId("PART_TextBox");
                var counter = 0;
                foreach (var element in PART_TextBoxes) {
                    if (counter == 0) {
                        element.Clear();
                        element.SendKeys("500");
                        counter++;
                    } else {
                        element.Click();
                        element.SendKeys("1.1.2029.");
                    }
                }
                txtProjectName.SendKeys("TKPPprojekt");
                btnCreateProject = driver.FindElementByAccessibilityId("btnCreateProject");
                btnCreateProject.Click();
            }
        }

        [Given(@"I am on a Project details screen")]
        public void GivenIAmOnAProjectDetailsScreen() {
            var driver = GuiDriver.GetDriver();
            var projectsDataGrid = driver.FindElementByAccessibilityId("dgProjects");
            var firstRow = projectsDataGrid.FindElementsByClassName("DataGridRow")[0];
            firstRow.Click();
            var btnOpenProject = driver.FindElementByAccessibilityId("btnOpenProject");
            btnOpenProject.Click();
        }

        [When(@"I click icon Update project")]
        public void WhenIClickIconUpdateProject() {
            var driver = GuiDriver.GetDriver();
            var icons = driver.FindElementsByClassName("Image");
            icons.ElementAt(1).Click();
        }
       

        [Then(@"I should see Project Updating window")]
        public void ThenIShouldSeeProjectUpdatingWindow()
        {
            var driver = GuiDriver.GetDriver();
            bool isProjectCreatingWindowOpened = driver.FindElementByClassName("UpdateProjectUserControl") != null;
            Assert.IsTrue(isProjectCreatingWindowOpened == true);
        }

        [When(@"I edit the following: project name ""([^""]*)"", budget ""([^""]*)"", or description ""([^""]*)""")]
        public void ThenIEditTheFollowingProjectNameBudgetOrDescription(string name, string budget, string description) {
            var driver = GuiDriver.GetDriver();
            var txtProjectName = driver.FindElementByAccessibilityId("txtName");
            var txtProjectDescription = driver.FindElementByAccessibilityId("txtDescription");
            var txtBudget = driver.FindElementByAccessibilityId("PART_TextBox");

            txtProjectName.Clear();
            txtProjectDescription.Clear();
            txtBudget.Clear();

            txtProjectName.SendKeys(name);
            txtProjectDescription.SendKeys(description);
            txtBudget.SendKeys(budget);
        }

        [When(@"I click Save changes button")]
        public void ThenIClickSaveChangesButton() {
            var driver = GuiDriver.GetDriver();
            var updateButton = driver.FindElementByAccessibilityId("btnUpdateProject");
            updateButton.Click();
        }

        [When(@"I edit the following: project name (.*), budget (.*) and description (.*)")]
        public void ThenIEditTheFollowingProjectNameNPKprojektBudgetAndDescriptionProject(string name, string budget, string description) {
            var driver = GuiDriver.GetDriver();
            var txtProjectName = driver.FindElementByAccessibilityId("txtName");
            var txtProjectDescription = driver.FindElementByAccessibilityId("txtDescription");
            var txtBudget = driver.FindElementByAccessibilityId("PART_TextBox");

            txtProjectName.Clear();
            txtProjectDescription.Clear();
            txtBudget.Clear();

            txtProjectName.SendKeys(name);
            txtProjectDescription.SendKeys(description);
            txtBudget.SendKeys(budget);
        }
    }
}
