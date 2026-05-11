using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC14_2 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC14_2()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 14.2.1 | De detailpagina van een voorschrift wordt succesvol geladen")]
        public void PrescriptionDetailPage_LoadsSuccessfully_ForPatient()
        {
            Log.Logger.Information("=== START: TC 14.2.1 | De detailpagina van een voorschrift wordt succesvol geladen ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating patient and prescription data");
            DatabaseHelper.CreateUser("test_patient_3", "test_password", 4);
            DatabaseHelper.AddExistingPrescriptionWithMedicine("test_patient_3", "test_patient_3", "Panadol", 1, "500mg - 08:00");

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_patient_3", baseUrl);

            POM.NavigateTo(baseUrl + "/patient/voorschriften");

            try
            {
                POM.ClickButton("VRS001", "btn-prescription-VRS001");

                Log.Logger.Information("Asserting redirect to prescription detail page");
                Assert.Contains("/patient/voorschriften/vrs001", driver.Url.ToLower());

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
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_3");
                DatabaseHelper.DeleteUser("test_patient_3");
                Log.Logger.Information("=== END: TC 14.2.1 ===");
            }
        }

        [Fact(DisplayName = "TC 14.2.2 | De detailpagina van een voorschrift kan niet worden geladen (404-fout)")]
        public void PrescriptionDetailPage_FailsToLoad_ShowsErrorMessage()
        {
            Log.Logger.Information("=== START: TC 14.2.2 | De detailpagina van een voorschrift kan niet worden geladen (404-fout) ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating patient and prescription data");
            DatabaseHelper.CreateUser("test_patient_4", "test_password", 4);
            DatabaseHelper.AddExistingPrescriptionWithMedicine("test_patient_4", "test_patient_4", "Ibuprofen", 1, "200mg - 14:00");

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_patient_4", baseUrl);

            POM.NavigateTo(baseUrl + "/patient/voorschriften");

            try
            {
                POM.ClickButton("VRS001", "btn-prescription-VRS001");

                POM.SimulateErrorTo(baseUrl + "/patient/voorschriften/vrs001_missing");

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
                Log.Logger.Information("Cleanup: Deleting prescriptions and user");
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_4");
                DatabaseHelper.DeleteUser("test_patient_4");
                Log.Logger.Information("=== END: TC 14.2.2 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}