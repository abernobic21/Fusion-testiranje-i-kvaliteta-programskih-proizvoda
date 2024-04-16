using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class MeetingDetailsStepDefinitions
    {
        private string desc, rec;

        [When(@"I click on Meeting details button")]
        public void WhenIClickOnMeetingDetailsButton()
        {
            var driver = GuiDriver.GetDriver();
            var btnMeetingDetails = driver.FindElementByAccessibilityId("btnMeetingDetails");
            btnMeetingDetails.Click();
        }

        [Then(@"I should see the Meeting Details window")]
        public void ThenIShouldSeeTheMeetingDetailsWindow()
        {
            var driver = GuiDriver.GetDriver();
            driver.SwitchTo().Window(driver.WindowHandles.First());
            bool isMeetingDetailsWindowOpened = driver.FindElementByClassName("MeetingDetailsUserControl") != null;

            Assert.IsTrue(isMeetingDetailsWindowOpened);
        }

        [When(@"I write (.*) in meeting description field")]
        public void WhenIWriteDescriptionInMeetingDescriptionField(string description)
        {
            desc = description;
            var driver = GuiDriver.GetDriver();
            var txtMeetingDescription = driver.FindElementByAccessibilityId("txtMeetingDescription");
            txtMeetingDescription.Clear();
            txtMeetingDescription.SendKeys(description);
        }

        [When(@"I write (.*) to meeting record field")]
        public void WhenIWriteRecordToMeetingRecordField(string record)
        {
            rec = record;
            var driver = GuiDriver.GetDriver();
            var txtMeetingRecord = driver.FindElementByAccessibilityId("txtMeetingRecord");
            txtMeetingRecord.Clear();
            txtMeetingRecord.SendKeys(record);
        }

        [When(@"I save the changes")]
        public void WhenISaveTheChanges()
        {
            var driver = GuiDriver.GetDriver();
            var btnSaveChanges = driver.FindElementByAccessibilityId("btnSave");
            btnSaveChanges.Click();
        }

        [Then(@"the meeting should be successfully edited")]
        public void ThenTheMeetingShouldBeSuccessfullyEdited()
        {
            var driver = GuiDriver.GetDriver();
            var txtMeetingDescription = driver.FindElementByAccessibilityId("txtMeetingDescription");
            var txtMeetingRecord = driver.FindElementByAccessibilityId("txtMeetingRecord");
            var isChanged = (txtMeetingDescription.Text == desc && txtMeetingRecord.Text == rec);
            Assert.IsTrue(isChanged);
        }

        [Then(@"the attendance should be successfully recorded")]
        public void ThenTheAttendanceShouldBeSuccessfullyRecorded()
        {
            var driver = GuiDriver.GetDriver();
            var listView = driver.FindElementByAccessibilityId("ltvAttendees");
            var rows = listView.FindElementsByClassName("ListBoxItem");
            bool recorded = rows.Count == 0;
            Assert.IsTrue(recorded);
        }

        [When(@"I click on End Meeting button")]
        public void WhenIClickOnEndMeetingButton()
        {
            var driver = GuiDriver.GetDriver();
            var btnFinishMeeting = driver.FindElementByAccessibilityId("btnFinishMeeting");
            btnFinishMeeting.Click();
        }

        [When(@"I fill out meeting record field")]
        public void WhenAndFillOutMeetingRecordField()
        {
            var driver = GuiDriver.GetDriver();
            var txtMeetingRecord = driver.FindElementByAccessibilityId("txtMeetingRecord");
            txtMeetingRecord.SendKeys("Sastanak yavrsen.");
        }

        [When(@"I record attendees")]
        public void WhenIRecordAttendees()
        {
            var driver = GuiDriver.GetDriver();
            var listView = driver.FindElementByAccessibilityId("ltvAttendees");
            var rows = listView.FindElementsByClassName("ListBoxItem");

            foreach (var row in rows)
            {
                row.Click();
            }
        }

        [Then(@"the meeting should be moved to the finished meetings data grid")]
        public void ThenTheMeetingShouldBeMovedToTheFinishedMeetingsDataGrid()
        {
            var driver = GuiDriver.GetDriver();
            var dgFinishedMeetings = driver.FindElementByAccessibilityId("dgFinishedMeetings");
            var firstRowExists = dgFinishedMeetings.FindElementsByClassName("DataGridRow")[0] != null;
            Assert.IsTrue(firstRowExists == true);
        }

        [Then(@"I should see (.*) warning")]
        public void ThenIShouldSeeWarning(string warning)
        {
            var driver = GuiDriver.GetDriver();
            var lblWarningMessage = driver.FindElementByAccessibilityId("lblWarningMessage");
            var actualMessage = lblWarningMessage.Text;
            Assert.AreEqual(actualMessage, warning);
        }
    }
}
