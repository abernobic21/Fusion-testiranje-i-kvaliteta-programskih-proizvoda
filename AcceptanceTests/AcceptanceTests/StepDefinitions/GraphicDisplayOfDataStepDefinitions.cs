using AcceptanceTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using TechTalk.SpecFlow;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class GraphicDisplayOfDataStepDefinitions
    {
        [When(@"I click Statistics button")]
        public void WhenIClickStatisticsButton()
        {
            var driver = GuiDriver.GetDriver();
            var btnStatistics = driver.FindElementByAccessibilityId("btnProjectStatistics");
            btnStatistics.Click();
        }

        [Then(@"I should see the statistics form")]
        public void ThenIShouldSeeTheStatisticsForm()
        {
            var driver = GuiDriver.GetDriver();
            driver.SwitchTo().Window(driver.WindowHandles.First());
            bool isStatisticsPageOpened = driver.FindElementByClassName("ProjectStatisticsUserControl") != null;

            Assert.IsTrue(isStatisticsPageOpened);
        }
    }
}
