using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC14_3 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC14_3()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 14.3.1 | De informatie van een voorschrift wordt correct weergegeven")]
        public void PrescriptionInformation_ShowsCorrectDetails_ForPatient()
        {
            Log.Logger.Information("=== START: TC 14.3.1 | De informatie van een voorschrift wordt correct weergegeven ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating patient and prescription data");
            DatabaseHelper.CreateUser("test_patient_5", "test_password", 4);
            DatabaseHelper.AddExistingPrescriptionWithMedicine("test_patient_5", "test_patient_5", "Panadol", 1, "500mg - 08:00");

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_patient_5", baseUrl);

            POM.NavigateTo(baseUrl + "/patient/voorschriften/vrs001");

            try
            {
                Log.Logger.Information("Asserting that medicine information is displayed correctly");
                var name = driver.FindElement(By.ClassName("medicine-name")).Text;
                var dosage = driver.FindElement(By.ClassName("medicine-dosage")).Text;
                var intake = driver.FindElement(By.ClassName("medicine-intake-time")).Text;

                Assert.Equal("Panadol", name);
                Assert.Contains("500mg", dosage);
                Assert.Contains("08:00", intake);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting prescription and user");
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_5");
                DatabaseHelper.DeleteUser("test_patient_5");
                Log.Logger.Information("=== END: TC 14.3.1 ===");
            }
        }

        [Fact(DisplayName = "TC 14.3.2 | Voorschriftinformatie kan niet worden geladen")]
        public void PrescriptionInformation_FailsToLoad_ShowsErrorMessage()
        {
            Log.Logger.Information("=== START: TC 14.3.2 | Voorschriftinformatie kan niet worden geladen ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating patient and prescription data");
            DatabaseHelper.CreateUser("test_patient_6", "test_password", 4);
            DatabaseHelper.AddExistingPrescriptionWithMedicine("test_patient_6", "test_patient_6", "Voltaren", 1, "1% - 10:00");

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_patient_6", baseUrl);

            POM.NavigateTo(baseUrl + "/patient/voorschriften/vrs001");

            try
            {
                POM.SimulateErrorTo(baseUrl + "/patient/voorschriften/vrs001)");

                Log.Logger.Information("Asserting error message is shown for failed data retrieval");
                var message = driver.FindElement(By.Id("prescription-data-error")).Text;
                Assert.Equal("Kan gegevens van het voorschrift niet vinden.", message);

                Log.Logger.Information("Asserting that no medication rows are shown");
                var meds = driver.FindElements(By.ClassName("medicine-row"));
                Assert.True(meds.Count == 0);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting prescription and user");
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_6");
                DatabaseHelper.DeleteUser("test_patient_6");
                Log.Logger.Information("=== END: TC 14.3.2 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}