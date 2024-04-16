using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class MeetingCreationStepDefinitions
    {
        [Given(@"I click on Meetings button")]
        public void GivenIClickOnMeetingsButton()
        {
            var driver = GuiDriver.GetDriver();
            var btnMeetings = driver.FindElementByName("Sastanci");
            btnMeetings.Click();
        }

        [When(@"I click Add meeting button")]
        public void WhenIClickAddMeetingButton()
        {
            var driver = GuiDriver.GetDriver();
            var btnMeetings = driver.FindElementByAccessibilityId("btnAddMeeting");
            btnMeetings.Click();
        }

        [Then(@"I should see the Meeting Creation window")]
        public void ThenIShouldSeeTheMeetingCreationWindow()
        {
            var driver = GuiDriver.GetDriver();
            driver.SwitchTo().Window(driver.WindowHandles.First());
            bool isMeetingCreationWindowOpened = driver.FindElementByClassName("CreateMeetingUserControl") != null;

            Assert.IsTrue(isMeetingCreationWindowOpened);
        }

        [Then(@"I should see an (.*) exception message")]
        public void ThenIShouldSeeExceptionMessage(string expectedMessage)
        {
            var driver = GuiDriver.GetDriver();
            var lblErrorMessage = driver.FindElementByAccessibilityId("lblExceptionMessage");
            var actualMessage = lblErrorMessage.Text;
            Assert.AreEqual(actualMessage, expectedMessage);
        }

        [When(@"I enter parameters: meeting name (.*), start time (.*), description (.*)")]
        public void WhenIEnterParametersMeetingNameStartTimeMeetingDescription(string name, string time, string description)
        {
            var driver = GuiDriver.GetDriver();
            var txtMeetingName = driver.FindElementByAccessibilityId("txtMeetingName");
            var txtStartTime = driver.FindElementByAccessibilityId("PART_TextBox");
            var txtDescription = driver.FindElementByAccessibilityId("txtMeetingDescription");

            txtMeetingName.SendKeys(name);
            txtStartTime.SendKeys(time);
            txtDescription.SendKeys(description);
        }

        [When(@"I select attendees (.*)")]
        public void WhenISelectAttendees(string attendees)
        {
            var driver = GuiDriver.GetDriver();
            var listView = driver.FindElementByAccessibilityId("ltvAttendees");

            var rows = listView.FindElementsByClassName("ListBoxItem");

            bool selectAll = false;

            if (attendees == "*")
                selectAll = true;

            foreach (var row in rows)
            {
                if (row.FindElementByClassName("TextBlock").Text == attendees || selectAll)
                {
                    row.Click();
                }
            }
        }

        [Then(@"I should see the Meetings window")]
        public void ThenIShouldSeeTheMeetingsWindow()
        {
            var driver = GuiDriver.GetDriver();
            driver.SwitchTo().Window(driver.WindowHandles.First());
            bool isMeetingsPageOpened = driver.FindElementByClassName("MeetingsManagementUserControl") != null;

            Assert.IsTrue(isMeetingsPageOpened);
        }

        [Then(@"the created meeting should be visible in the data grid")]
        public void ThenTheCreatedMeetingShouldBeVisibleInTheDataGrid()
        {
            var driver = GuiDriver.GetDriver();
            var dgScheaduledMeetings = driver.FindElementByAccessibilityId("dgScheaduledMeetings");
            var firstRowExists = dgScheaduledMeetings.FindElementsByClassName("DataGridRow")[0] != null;
            Assert.IsTrue(firstRowExists == true);
        }


    }
}

