using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Threading;
using DotNetSelenium.Utilities;

namespace DotNetSelenium.PageObjects
{
    public class DoctorPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private JObject testData;

        public DoctorPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        }

        // Locators
        public By DoctorLink => By.CssSelector("a[href='#/Doctors']");
        public By InPatientTab => By.CssSelector("ul.page-breadcrumb a[href='#/Doctors/InPatientDepartment']");
        public By SearchBox => By.CssSelector("input#quickFilterInput");
        public By ActionsPreviewIcon => By.CssSelector("a[title='Preview']");
        public By PatientNameHeading => By.CssSelector("h1.pat-name-hd");
        public By NotesSection => By.CssSelector("a[href='#/Doctors/PatientOverviewMain/NotesSummary']");
        public By AddNotesButton => By.XPath("//a[text()='Add Notes']");
        public By TemplateDropdown => By.CssSelector("input[value-property-name='TemplateName']");
        public By SubjectiveNotesField => By.XPath("//label[text()='Subjective Notes']/../div/textarea");
        public By SuccessConfirmationPopup => By.XPath("//p[contains(text(),'Success')]/../p[contains(text(),'Progress Note Template added.')]");
        public By SaveNotesButton => By.XPath("//button[contains(text(),'Save')]");
        public By NoteType => By.CssSelector("input[placeholder='Select Note Type']");

        /**
        * @Test3
        * @description Searches for a specific patient in the In-Patient list and verifies that their overview page is displayed.
        *
        * Steps:
        * 1. Reads the patient name from a JSON test data file.
        * 2. Clicks on the Doctor module and navigates to the In-Patient tab.
        * 3. Locates the appropriate search box and enters the patient name.
        * 4. Waits briefly and clicks the preview icon from the Actions column.
        * 5. Retrieves and returns the patient name heading from the overview page for validation.
        *
        * @returns The patient name displayed on the overview page, converted to lowercase and trimmed.
        */
        public String VerifyPatientOverview()
        {
            JObject testData = TestDataReader.LoadJson("PatientName.json");
            string patientName = testData["PatientNames"][0]["Patient1"].ToString();
            wait.Until(ExpectedConditions.ElementToBeClickable(DoctorLink)).Click();
            wait.Until(ExpectedConditions.ElementToBeClickable(InPatientTab)).Click();

            // Search for the patient
            var searchBoxes = driver.FindElements(SearchBox);
            foreach (var searchBox in searchBoxes)
            {
                if (searchBox.Displayed)
                {
                    searchBox.SendKeys(patientName);
                    break;
                }
            }
            Thread.Sleep(2000); // Equivalent to Playwright's waitForTimeout(2000)

            // Click on the preview icon under Actions
            wait.Until(ExpectedConditions.ElementToBeClickable(ActionsPreviewIcon)).Click();

            // Verify patient name
            IWebElement patientHeading = wait.Until(ExpectedConditions.ElementIsVisible(PatientNameHeading));
            String actualPatientHeadingText = patientHeading.Text.ToLower().Trim();

            return actualPatientHeadingText;
        }
    }
}
