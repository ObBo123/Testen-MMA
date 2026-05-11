using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC14_1 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC14_1()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 14.1.1 | De voorschriftenpagina wordt succesvol geladen")]
        public void PrescriptionOverviewPage_LoadsSuccessfully_ForPatient()
        {
            Log.Logger.Information("=== START: TC 14.1.1 | De voorschriftenpagina wordt succesvol geladen ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating patient account and authenticating via cookie");
            DatabaseHelper.CreateUser("test_patient_1", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_patient_1", baseUrl);

            POM.NavigateTo(baseUrl + "/home");

            try
            {
                POM.ClickButton("Voorschriften", "btn-voorschriften");

                Log.Logger.Information("Asserting redirect to prescription overview page");
                Assert.Contains("/patient/voorschriften", driver.Url.ToLower());

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting patient from database");
                DatabaseHelper.DeleteUser("test_patient_1");
                Log.Logger.Information("=== END: TC 14.1.1 ===");
            }
        }

        [Fact(DisplayName = "TC 14.1.2 | De voorschriftenpagina kan niet worden geladen (404-fout)")]
        public void PrescriptionOverviewPage_FailsToLoad_Shows404()
        {
            Log.Logger.Information("=== START: TC 14.1.2 | De voorschriftenpagina kan niet worden geladen (404-fout) ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating patient account and authenticating via cookie");
            DatabaseHelper.CreateUser("test_patient_2", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_patient_2", baseUrl);

            POM.NavigateTo(baseUrl + "/home");

            try
            {
                POM.ClickButton("Voorschriften", "btn-voorschriften");

                POM.SimulateErrorTo(baseUrl + "/patient/voorschriften");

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
                Log.Logger.Information("Cleanup: Deleting patient from database");
                DatabaseHelper.DeleteUser("test_patient_2");
                Log.Logger.Information("=== END: TC 14.1.2 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}