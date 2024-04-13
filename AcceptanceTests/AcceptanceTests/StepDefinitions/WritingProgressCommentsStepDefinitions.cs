using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{

    [Binding]
    public class WritingProgressCommentsStepDefinitions
    {
        int initalNumberOfComments;

        [Given(@"I am on the details screen of a task assigned to me")]
        public void GivenIAmOnTheDetailsScreenOfATaskAssignedToMe()
        {
            var driver = GuiDriver.GetDriver();
            var btnMyProcjets = driver.FindElementByAccessibilityId("btnProjects");
            btnMyProcjets.Click();

            var projectsDataGrid = driver.FindElementByAccessibilityId("dgProjects");
            var firstRow = projectsDataGrid.FindElementsByClassName("DataGridRow")[0];
            firstRow.Click();
            var btnOpenProject = driver.FindElementByAccessibilityId("btnOpenProject");
            btnOpenProject.Click();

            var comboBox = driver.FindElementByAccessibilityId("cboTaskStatus");
            comboBox.Click();

            var statusOption = driver.FindElementByName("U tijeku");
            statusOption.Click();

            var btnFilter = driver.FindElementByName("Filtriraj");
            btnFilter.Click();

            var dgTasks = driver.FindElementByAccessibilityId("dgTasks");
            var row = dgTasks.FindElementsByClassName("DataGridRow")[0];
            
            row.Click();

            var btnOpenTask = driver.FindElementByAccessibilityId("btnOpenTask");
            btnOpenTask.Click();
        }

        [When(@"I input (.*) into the comment textbox")]
        public void WhenIInputTextIntoTheCommentTextbox(string commmentText)
        {
            var driver = GuiDriver.GetDriver();
            var textbox = driver.FindElementByAccessibilityId("txtComment");
            textbox.SendKeys(commmentText);
        }

        [When(@"I click the button for commenting")]
        public void WhenIClickTheButtonForCommenting()
        {
            var driver = GuiDriver.GetDriver();
            var btnAddComment = driver.FindElementByAccessibilityId("btnAddComment");
            btnAddComment.Click();
        }

        [Then(@"the number of comments should be increased by (\d+)")]
        public void ThenTheNumberOfCommentsShouldBeIncreasedBy(int increaseAmount)
        {
            var driver = GuiDriver.GetDriver();
            var dgComment = driver.FindElementByAccessibilityId("dgComments");
            var currentNumberOfrows = dgComment.FindElementsByClassName("DataGridRow").Count;

            Assert.IsTrue(currentNumberOfrows == initalNumberOfComments+ increaseAmount);
        }

        [BeforeStep("AddingAProgressComment")]
        public void SaveNumberOfComment()
        {
            var currentStep = ScenarioContext.Current.StepContext.StepInfo.Text;
            if(currentStep.Contains("I click the button for commenting"))
            {
               var driver = GuiDriver.GetDriver();
                var dgComment = driver.FindElementByAccessibilityId("dgComments");
                var rows = dgComment.FindElementsByClassName("DataGridRow");
                initalNumberOfComments = rows.Count;
            }
        }
    }
}
