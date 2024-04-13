using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Support.UI;
using System;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class TaskFilteringStepDefinitions
    {
        [When(@"I choose (.*) status")]
        public void WhenIChooseStatusStatus(string status)
        {
            var driver = GuiDriver.GetDriver();
            var comboBox = driver.FindElementByAccessibilityId("cboTaskStatus");
            comboBox.Click();
            var statusOption = driver.FindElementByName(status);
            statusOption.Click();
        }

        [When(@"I click Filter button")]
        public void WhenIClickFilterButton()
        {
            var driver = GuiDriver.GetDriver();
            var btnFilter = driver.FindElementByName("Filtriraj");
            btnFilter.Click();
        }

        [Then(@"I should see (\d+) tasks")]
        public void ThenIShouldSeeNumberTasks(int nubmerOfTasks)
        {
            var driver = GuiDriver.GetDriver();
            var dgTasks = driver.FindElementByAccessibilityId("dgTasks");
            var rows = dgTasks.FindElementsByClassName("DataGridRow");

            bool correctAmount = rows.Count == nubmerOfTasks;

            Assert.IsTrue(correctAmount);


        }

        [When(@"I check the checkbox for filtering tasks by assignment")]
        public void WhenICheckTheCheckboxForFilteringTasksByAssignment()
        {
            var driver = GuiDriver.GetDriver();
            var checkbox = driver.FindElementByAccessibilityId("chbShowMyTasks");
            if(!checkbox.Selected)
                checkbox.Click();
        }

        [Given(@"the tasks are filtered by (.*) status")]
        public void GivenTheTasksAreFilteredByStatus(string status)
        {
            var driver = GuiDriver.GetDriver();
            var comboBox = driver.FindElementByAccessibilityId("cboTaskStatus");
            comboBox.Click();
            var statusOption = driver.FindElementByName(status);
            statusOption.Click();
            var btnFilter = driver.FindElementByName("Filtriraj");
            btnFilter.Click();
        }

        [When(@"I click the icon for removing filter")]
        public void WhenIClickTheIconForRemovingFilter()
        {
            var driver = GuiDriver.GetDriver();
            var icon = driver.FindElementByAccessibilityId("btnClearFilter");
            icon.Click();
        }


    }
}
