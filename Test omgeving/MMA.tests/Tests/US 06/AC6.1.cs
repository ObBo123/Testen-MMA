using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC6_1 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC6_1()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 6.1.1 | De medicatie voorschrijfpagina wordt succesvol geladen")]
        public void PrescribeMedicationPage_LoadsSuccessfully()
        {
            Log.Logger.Information("=== START: TC 6.1.1 | De medicatie voorschrijfpagina wordt succesvol geladen ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_1", "test_password", 5);

            Log.Logger.Information("Setup: Creating valid test patient in DB");
            DatabaseHelper.CreateUser("test_patient_1", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_1", baseUrl);

            try
            {
                POM.NavigateTo(baseUrl + "/patient/6");

                POM.ClickButton("Prescribe medication", "btn-prescribe");

                Log.Logger.Information("Asserting that user is redirected to prescribe medication page");
                Assert.Contains("/patient/6/medication/prescribe", driver.Url.ToLower());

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
                DatabaseHelper.DeleteUser("test_doctor_1");
                DatabaseHelper.DeleteUser("test_patient_1");

                Log.Logger.Information("=== END: TC 6.1.1 ===");
            }
        }

        [Fact(DisplayName = "TC 6.1.2 | De medicatie voorschrijfpagina kan niet geladen worden")]
        public void PrescribeMedicationPage_FailsToLoad_WhenRouteBlocked()
        {
            Log.Logger.Information("=== START: TC 6.1.2 | De medicatie voorschrijfpagina kan niet geladen worden ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_2", "test_password", 5);

            Log.Logger.Information("Setup: Creating test patient in database");
            DatabaseHelper.CreateUser("test_patient_2", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_2", baseUrl);

            try
            {
                POM.NavigateTo(baseUrl + "/patient/6");

                POM.ClickButton("Prescribe medication", "btn-prescribe");

                POM.SimulateErrorTo(baseUrl + "/patient/6/medication/prescribe");

                Log.Logger.Information("Asserting that user is redirected to /404 page");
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
                Log.Logger.Information("Cleanup: Deleting test users from database");
                DatabaseHelper.DeleteUser("test_doctor_2");
                DatabaseHelper.DeleteUser("test_patient_2");

                Log.Logger.Information("=== END: TC 6.1.2 ===");
            }
        }

        [Fact(DisplayName = "TC 6.1.3 | Geen toegang tot medicatie voorschrijfpagina")]
        public void PrescribeMedicationPage_AccessDenied_ForNonDoctor()
        {
            Log.Logger.Information("=== START: TC 6.1.3 | Geen toegang tot medicatie voorschrijfpagina ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating test patient in database (unauthorized role)");
            DatabaseHelper.CreateUser("test_patient_3", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating as patient via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_patient_3", baseUrl);

            try
            {
                POM.NavigateTo(baseUrl + "/patient/6/medication/prescribe");

                Log.Logger.Information("Asserting that user receives a 403 Forbidden page");
                Assert.Contains("/403", driver.Url.ToLower());

                Log.Logger.Information("Asserting that permission error message is visible");
                var message = driver.FindElement(By.Id("error-message")).Text;
                Assert.Equal("You are forbidden from viewing this page", message);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting test patient from database");
                DatabaseHelper.DeleteUser("test_patient_3");

                Log.Logger.Information("=== END: TC 6.1.3 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}