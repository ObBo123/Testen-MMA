using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC7_2 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC7_2()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 7.2.1 | Alle voorgeschreven medicatie van een patiënt wordt correct weergegeven")]
        public void AllPrescribedMedicines_AreDisplayedCorrectly()
        {
            Log.Logger.Information("=== START: TC 7.2.1 | Alle voorgeschreven medicatie van een patiënt wordt correct weergegeven ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_17", "test_password", 5);

            Log.Logger.Information("Setup: Creating test patient in database");
            DatabaseHelper.CreateUser("test_patient_18", "test_password", 4);

            Log.Logger.Information("Setup: Creating prescription with multiple medicines for patient");
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                patientUsername: "test_patient_18",
                doctorUsername: "test_doctor_17",
                medicineTradeName: "Panadol",
                quantity: 3,
                instructions: "3x daags 500mg"
            );
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                patientUsername: "test_patient_18",
                doctorUsername: "test_doctor_17",
                medicineTradeName: "Ibuprofen",
                quantity: 2,
                instructions: "2x daags 200mg"
            );

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_17", baseUrl);

            Log.Logger.Information("Setup: Navigating to edit dosage and intake time page");
            driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen");

            try
            {
                Log.Logger.Information("Asserting that the medicine list is visible");
                var medicineList = driver.FindElement(By.Id("prescribed-medicine-list"));
                Assert.True(medicineList.Displayed, "Medicine list should be visible.");

                Log.Logger.Information("Asserting that all prescribed medicines are displayed");
                var medicineRows = driver.FindElements(By.CssSelector(".medicine-row"));
                Assert.True(medicineRows.Count >= 2);

                Log.Logger.Information("Checking displayed medicine details");
                var pageSource = driver.PageSource.ToLower();
                Assert.Contains("Panadol", pageSource);
                Assert.Contains("ibuprofen", pageSource);
                Assert.Contains("500", pageSource);
                Assert.Contains("200", pageSource);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting prescriptions and test users from database");
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_18");
                DatabaseHelper.DeleteUser("test_doctor_17");
                DatabaseHelper.DeleteUser("test_patient_18");

                Log.Logger.Information("=== END: TC 7.2.1 ===");
            }
        }

        [Fact(DisplayName = "TC 7.2.2 | Geen medicatie zichtbaar – foutmelding bij ontbreken van gegevens")]
        public void NoPrescribedMedicines_ShowsErrorMessage()
        {
            Log.Logger.Information("=== START: TC 7.2.2 | Geen medicatie zichtbaar – foutmelding bij ontbreken van gegevens ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_18", "test_password", 5);

            Log.Logger.Information("Setup: Creating test patient in database");
            DatabaseHelper.CreateUser("test_patient_19", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_18", baseUrl);

            Log.Logger.Information("Setup: Navigating to edit dosage and intake time page");
            driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen");

            try
            {
                Log.Logger.Information("Asserting that no prescribed medicine list is shown");
                var medicineRows = driver.FindElements(By.CssSelector(".medicine-row"));
                Assert.True(medicineRows.Count == 0);

                Log.Logger.Information("Asserting that error message is displayed");
                var errorMessage = driver.FindElement(By.Id("error-message")).Text;
                Assert.Equal("Geen voorgeschreven medicijnen gevonden.", errorMessage);

                Log.Logger.Information("Asserting that user remains on the same page");
                Assert.Contains("/patient/medicatie/wijzigen", driver.Url.ToLower());

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting test users from database");
                DatabaseHelper.DeleteUser("test_doctor_18");
                DatabaseHelper.DeleteUser("test_patient_19");

                Log.Logger.Information("=== END: TC 7.2.2 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}