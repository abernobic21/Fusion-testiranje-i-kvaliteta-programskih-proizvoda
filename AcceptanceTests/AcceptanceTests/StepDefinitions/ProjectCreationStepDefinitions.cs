using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class ProjectCreationStepDefinitions
    {
        [Given(@"I am logged in with username (.*) and password (.*)")]
        public void GivenIAmLoggedInWithUsernameAndPassword(string username, string password)
        {
            var driver = GuiDriver.GetOrCreateDriver();
            var txtUsername = driver.FindElementByAccessibilityId("txtUsername");
            var txtPassword = driver.FindElementByAccessibilityId("txtPassword");
            txtUsername.SendKeys(username);
            txtPassword.SendKeys(password);
            var btnLogin = driver.FindElementByAccessibilityId("btnLogin");
            btnLogin.Click();
        }

        [Given(@"I am on My Projects window")]
        public void GivenIAmOnMyProjectsWindow()
        {
            var driver = GuiDriver.GetDriver();
            bool isMyProjectWindowOpened = driver.FindElementByClassName("ProjectManagementUserControl") != null;
            Assert.IsTrue(isMyProjectWindowOpened == true);
        }

        [When(@"I click Create project button")]
        public void WhenIClickCreateProjectButton()
        {
            var driver = GuiDriver.GetDriver();
            var btnCreateProject = driver.FindElementByAccessibilityId("btnCreateProject");
            btnCreateProject.Click();
        }

        [Then(@"I should see the Project Creation window")]
        public void ThenIShouldSeeTheProjectCreationWindow()
        {
            var driver = GuiDriver.GetDriver();
            bool isProjectCreatingWindowOpened = driver.FindElementByClassName("CreateProjectUserControl") != null;
            Assert.IsTrue(isProjectCreatingWindowOpened == true);
        }

        [When(@"I do not enter one of the following: project name ""([^""]*)"", budget ""([^""]*)"", or deadline ""([^""]*)""")]
        public void WhenIDoNotEnterOneOfTheFollowingProjectNameBudgetOrDeadline(string name, string budget, string date)
        {
            var driver = GuiDriver.GetDriver();
            var txtProjectName = driver.FindElementByAccessibilityId("txtName");
            var PART_TextBoxes = driver.FindElementsByAccessibilityId("PART_TextBox");
            var counter = 0;
            foreach (var element in PART_TextBoxes) {
                if (counter == 0) {
                    element.Clear();
                    element.SendKeys(budget);
                    counter++;
                } else {
                    element.Click();
                    element.SendKeys(date);
                }
            }
            txtProjectName.SendKeys(name);
        }

        [Then(@"I should see an error message")]
        public void ThenIShouldSeeAnErrorMessage()
        {
            var driver = GuiDriver.GetDriver();
            bool isMessageDisplayed = driver.FindElementByAccessibilityId("lblExceptionMessage") != null;
            Assert.IsTrue(isMessageDisplayed == true);
            
        }

        [When(@"I enter one the following: project name (.*), budget (.*), deadline (.*) and description (.*)")]
        public void WhenIEnterOneTheFollowingProjectNameTKPP_ProjektBudgetOrDeadline_(string name, string budget, string date, string description) {
            var driver = GuiDriver.GetDriver();
            var txtProjectName = driver.FindElementByAccessibilityId("txtName");
            var txtProjectDescription = driver.FindElementByAccessibilityId("txtDescription");
            var PART_TextBoxes = driver.FindElementsByAccessibilityId("PART_TextBox");
            var counter = 0;
            foreach (var element in PART_TextBoxes) {
                if (counter == 0) {
                    element.Clear();
                    element.SendKeys(budget);
                    counter++;
                } else {
                    element.Click();
                    element.SendKeys(date);
                }
            }
            txtProjectName.SendKeys(name);
            txtProjectDescription.SendKeys(description);
        }

        [Then(@"I should see the My projects window")]
        public void ThenIShouldSeeTheMyProjectsWindow() {
            var driver = GuiDriver.GetDriver();
            bool isMyProjectWindowOpened = driver.FindElementByClassName("ProjectManagementUserControl") != null;
            Assert.IsTrue(isMyProjectWindowOpened == true);
        }


        [AfterScenario]
        public void CloseApplication() {
            GuiDriver.Dispose();
        }
    }
}
