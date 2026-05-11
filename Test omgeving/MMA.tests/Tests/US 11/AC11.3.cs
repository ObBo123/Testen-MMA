using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC11_3 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC11_3()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 11.3.1 | Waarschuwing verschijnt bij gevaarlijke combinatie van medicijnen")]
        public void DangerousDrugCombinationWarning_Shown_ForPatientMeds()
        {
            Log.Logger.Information("=== START: TC 11.3.1 | Waarschuwing verschijnt bij gevaarlijke combinatie van medicijnen ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating pharmacist and patient in database");
            DatabaseHelper.CreateUser("test_pharmacist_5", "test_password", 1);
            DatabaseHelper.CreateUser("john_doe_2", "test_password", 4);

            Log.Logger.Information("Setup: Adding prescriptions with known dangerous combination (Ibuprofen + Prednison)");
            DatabaseHelper.AddExistingPrescriptionWithMedicine("john_doe_2", "test_pharmacist_5", "Ibuprofen", 2, "400mg - 08:00");
            DatabaseHelper.AddExistingPrescriptionWithMedicine("john_doe_2", "test_pharmacist_5", "Prednisone", 1, "20mg - 14:00");

            Log.Logger.Information("Setup: Authenticating pharmacist via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_pharmacist_5", baseUrl);

            POM.NavigateTo(baseUrl + "/patient/john_doe_2/medicatie");

            try
            {
                Log.Logger.Information("Asserting that dangerous combination warning is displayed");
                var warning = driver.FindElement(By.Id("danger-warning")).Text;
                Assert.Equal("Waarschuwing: combinatie van Ibuprofen en Prednison is gevaarlijk.", warning);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Removing prescriptions and test users from database");
                DatabaseHelper.DeletePrescriptionsForPatient("john_doe_2");
                DatabaseHelper.DeleteUser("test_pharmacist_5");
                DatabaseHelper.DeleteUser("john_doe_2");

                Log.Logger.Information("=== END: TC 11.3.1 ===");
            }
        }

        [Fact(DisplayName = "TC 11.3.2 | Controle op gevaarlijke medicatiecombinaties faalt – handmatige controle waarschuwing verschijnt")]
        public void DangerousCombinationCheckFails_ShowsManualWarning()
        {
            Log.Logger.Information("=== START: TC 11.3.2 | Controle op gevaarlijke medicatiecombinaties faalt – handmatige controle waarschuwing verschijnt ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating pharmacist and patient in database");
            DatabaseHelper.CreateUser("test_pharmacist_6", "test_password", 1);
            DatabaseHelper.CreateUser("john_doe_3", "test_password", 4);

            Log.Logger.Information("Setup: Adding prescriptions");
            DatabaseHelper.AddExistingPrescriptionWithMedicine("john_doe_3", "test_pharmacist_6", "Ibuprofen", 2, "400mg - 08:00");

            Log.Logger.Information("Setup: Authenticating pharmacist via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_pharmacist_6", baseUrl);

            POM.NavigateTo(baseUrl + "/patient/john_doe_3/medicatie");

            try
            {
                POM.SimulateErrorTo(baseUrl + "/patient/john_doe_3/medicatie");

                Log.Logger.Information("Asserting that manual warning message is displayed");
                var warning = driver.FindElement(By.Id("manual-warning")).Text;
                Assert.Equal("Let op: de controle op gevaarlijke medicatiecombinaties is tijdelijk niet beschikbaar. Controleer handmatig de voorgeschreven medicatie.", warning);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Removing prescriptions and test users from database");
                DatabaseHelper.DeletePrescriptionsByUser("test_pharmacist_5");
                DatabaseHelper.DeletePrescriptionsByUser("john_doe_2");
                DatabaseHelper.DeleteUser("test_pharmacist_5");
                DatabaseHelper.DeleteUser("john_doe_2");


                Log.Logger.Information("=== END: TC 11.3.2 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}