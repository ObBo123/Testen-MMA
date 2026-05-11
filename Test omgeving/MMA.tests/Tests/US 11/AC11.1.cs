using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC11_1 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC11_1()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 11.1.1 | De voorgeschreven medicatie overzicht pagina wordt succesvol geladen")]
        public void PrescribedMedicationOverviewPage_LoadsSuccessfully_ForPharmacist()
        {
            Log.Logger.Information("=== START: TC 11.1.1 | De voorgeschreven medicatie overzicht pagina wordt succesvol geladen ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating test pharmacist and patient");
            DatabaseHelper.CreateUser("test_pharmacist_1", "test_password", 1);
            DatabaseHelper.CreateUser("john_doe", "test_password", 4);

            Log.Logger.Information("Setup: Adding existing prescription for John Doe");
            DatabaseHelper.AddExistingPrescriptionWithMedicine("john_doe", "test_pharmacist_1", "Panadol", 1, "500mg - 08:00");

            Log.Logger.Information("Setup: Authenticating pharmacist via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_pharmacist_1", baseUrl);

            POM.NavigateTo(baseUrl + "/patient/john_doe");

            try
            {
                POM.ClickButton("View medication", "btn-view-meds-john_doe");

                Log.Logger.Information("Asserting that medication overview page loads successfully");
                Assert.Contains("/patient/medicatie", driver.Url.ToLower());

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Removing created users and prescriptions");
                DatabaseHelper.DeletePrescriptionsForPatient("john_doe");
                DatabaseHelper.DeleteUser("test_pharmacist_1");
                DatabaseHelper.DeleteUser("john_doe");

                Log.Logger.Information("=== END: TC 11.1.1 ===");
            }
        }

        [Fact(DisplayName = "TC 11.1.2 | De voorgeschreven medicatie overzicht pagina kan niet worden geladen")]
        public void PrescribedMedicationOverviewPage_FailsToLoad_WhenRouteBlocked()
        {
            Log.Logger.Information("=== START: TC 11.1.2 | De voorgeschreven medicatie overzicht pagina kan niet worden geladen ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating test pharmacist and patient");
            DatabaseHelper.CreateUser("test_pharmacist_2", "test_password", 1);
            DatabaseHelper.CreateUser("jane_unknown", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating pharmacist via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_pharmacist_2", baseUrl);

            POM.NavigateTo(baseUrl + "/patient/jane_unknown");

            try
            {
                POM.ClickButton("View medication", "btn-view-meds-jane_unknown");

                Log.Logger.Information("Asserting that 404 page is displayed");
                Assert.Contains("/404", driver.Url.ToLower());

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Removing created users");
                DatabaseHelper.DeleteUser("test_pharmacist_2");
                DatabaseHelper.DeleteUser("jane_unknown");

                Log.Logger.Information("=== END: TC 11.1.2 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}