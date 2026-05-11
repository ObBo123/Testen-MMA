using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC11_2 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC11_2()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 11.2.1 | Alle voorgeschreven medicatie van de patiënt wordt correct weergegeven")]
        public void PrescribedMedicationOverview_ShowsAllMedicines_ForPatient()
        {
            Log.Logger.Information("=== START: TC 11.2.1 | Alle voorgeschreven medicatie van de patiënt wordt correct weergegeven ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating pharmacist and patient in database");
            DatabaseHelper.CreateUser("test_pharmacist_3", "test_password", 1);
            DatabaseHelper.CreateUser("john_doe", "test_password", 4);

            Log.Logger.Information("Setup: Adding multiple prescriptions for patient 'John Doe'");
            DatabaseHelper.AddExistingPrescriptionWithMedicine("john_doe", "test_pharmacist_3", "Panadol", 1, "500mg - 08:00");
            DatabaseHelper.AddExistingPrescriptionWithMedicine("john_doe", "test_pharmacist_3", "Ibuprofen", 2, "200mg - 14:00");

            Log.Logger.Information("Setup: Authenticating pharmacist via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_pharmacist_3", baseUrl);

            POM.NavigateTo(baseUrl + "/patient/john_doe/medicatie");

            try
            {
                Log.Logger.Information("Asserting that the medication list is visible");
                var medicationList = driver.FindElement(By.Id("prescribed-medicine-list"));
                Assert.True(medicationList.Displayed);

                Log.Logger.Information("Asserting multiple medications are displayed");
                var meds = driver.FindElements(By.ClassName("medication-row"));
                Assert.True(meds.Count >= 2);

                Log.Logger.Information("Asserting that correct medicine names are displayed");
                var pageSource = driver.PageSource.ToLower();
                Assert.Contains("panadol", pageSource);
                Assert.Contains("ibuprofen", pageSource);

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
                DatabaseHelper.DeletePrescriptionsForPatient("john_doe");
                DatabaseHelper.DeleteUser("test_pharmacist_3");
                DatabaseHelper.DeleteUser("john_doe");

                Log.Logger.Information("=== END: TC 11.2.1 ===");
            }
        }

        [Fact(DisplayName = "TC 11.2.2 | Er verschijnt een melding wanneer er geen voorgeschreven medicatie is gevonden")]
        public void PrescribedMedicationOverview_ShowsNoDataMessage_WhenNoMedsFound()
        {
            Log.Logger.Information("=== START: TC 11.2.2 | Er verschijnt een melding wanneer er geen voorgeschreven medicatie is gevonden ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating pharmacist and patient in database");
            DatabaseHelper.CreateUser("test_pharmacist_4", "test_password", 1);
            DatabaseHelper.CreateUser("jane_doe", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating pharmacist via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_pharmacist_4", baseUrl);

            POM.NavigateTo(baseUrl + "/patient/jane_doe/medicatie");

            try
            {
                Log.Logger.Information("Asserting that 'no medication' message is displayed");
                var message = driver.FindElement(By.Id("no-medication-message")).Text;
                Assert.Equal("Er zijn geen voorgeschreven medicijnen gevonden voor deze patiënt.", message);

                Log.Logger.Information("Asserting that no medication rows are present");
                var meds = driver.FindElements(By.ClassName("medication-row"));
                Assert.True(meds.Count == 0);

                Log.Logger.Information("Asserting URL contains 'medicatie'");
                Assert.Contains("/medicatie", driver.Url.ToLower());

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
                DatabaseHelper.DeleteUser("test_pharmacist_4");
                DatabaseHelper.DeleteUser("jane_doe");

                Log.Logger.Information("=== END: TC 11.2.2 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}