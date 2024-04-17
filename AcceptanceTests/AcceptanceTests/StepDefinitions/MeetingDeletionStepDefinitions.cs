using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class MeetingDeletionStepDefinitions
    {
        [Given(@"I have one created meeting")]
        public void GivenIHaveOneCreatedMeeting()
        {
            var driver = GuiDriver.GetDriver();
            var dgScheaduledMeetings = driver.FindElementByAccessibilityId("dgScheaduledMeetings");
            bool meetingExists = true;

            try
            {
                var firstRow = dgScheaduledMeetings.FindElementsByClassName("DataGridRow")[0];
            }
            catch
            {
                meetingExists = false;
            }

            if (!meetingExists)
            {
                var btnAddMeeting = driver.FindElementByAccessibilityId("btnAddMeeting");
                btnAddMeeting.Click();

                var txtMeetingName = driver.FindElementByAccessibilityId("txtMeetingName");
                var txtStartTime = driver.FindElementByAccessibilityId("PART_TextBox");
                var txtDescription = driver.FindElementByAccessibilityId("txtMeetingDescription");
                var listView = driver.FindElementByAccessibilityId("ltvAttendees");

                txtMeetingName.SendKeys("sastanak");
                txtStartTime.SendKeys("16.12.2024.");
                txtDescription.SendKeys("");


                var rows = listView.FindElementsByClassName("ListBoxItem");

                foreach (var row in rows)
                {
                    row.Click();
                }

                var btnMeetings = driver.FindElementByAccessibilityId("btnAddMeeting");
                btnMeetings.Click();
            }
        }

        [When(@"I select one of the future meetings")]
        public void WhenISelectOneOfTheFutureMeetings()
        {
            var driver = GuiDriver.GetDriver();
            var dgScheaduledMeetings = driver.FindElementByAccessibilityId("dgScheaduledMeetings");
            var firstRow = dgScheaduledMeetings.FindElementsByClassName("DataGridRow")[0];
            firstRow.Click();
        }

        [When(@"I click Delete meeting button")]
        public void WhenIClickDeleteMeetingButton()
        {
            var driver = GuiDriver.GetDriver();
            var btnDeleteMeeting = driver.FindElementByAccessibilityId("btnDeleteMeeting");
            btnDeleteMeeting.Click();
        }

        [Then(@"the selected meeting should be removed from data grid")]
        public void ThenTheSelectedMeetingShouldBeRemovedFromDataGrid()
        {
            var driver = GuiDriver.GetDriver();
            var dgScheaduledMeetings = driver.FindElementByAccessibilityId("dgScheaduledMeetings");
            var rows = dgScheaduledMeetings.FindElementsByClassName("DataGridRow");
            bool deleted = rows.Count == 0;
            Assert.IsTrue(deleted);
        }

        [When(@"I select one of the finished meetings")]
        public void WhenISelectOneOfTheFinishedMeetings()
        {
            var driver = GuiDriver.GetDriver();
            var dgFinishedMeetings = driver.FindElementByAccessibilityId("dgFinishedMeetings");
            var firstRow = dgFinishedMeetings.FindElementsByClassName("DataGridRow")[0];
            firstRow.Click();
        }

        [Then(@"data grid with finished meetings should stay the same")]
        public void ThenDataGridWithFinishedMeetingsShouldStayTheSame()
        {
            var driver = GuiDriver.GetDriver();
            var dgFinishedMeetings = driver.FindElementByAccessibilityId("dgFinishedMeetings");
            var firstRowExists = dgFinishedMeetings.FindElementsByClassName("DataGridRow")[0] != null;
            Assert.IsTrue(firstRowExists == true);
        }

    }
}
