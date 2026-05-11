using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC24_1 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC24_1()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 24.1.1 | De logbestandenpagina wordt succesvol geladen")]
        public void LogsPage_LoadsSuccessfully_ForAdmin()
        {
            Log.Logger.Information("=== START: TC 24.1.1 | De logbestandenpagina wordt succesvol geladen ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin user");
            DatabaseHelper.CreateUser("admin_user_16", "test_password", 2); // Admin

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_16", baseUrl);

            POM.NavigateTo(baseUrl + "/home");

            try
            {
                POM.ClickButton("Logs", "btn-logfiles");

                Log.Logger.Information("Asserting that URL contains '/LogFiles'");
                Assert.Contains("/LogFiles", driver.Url.ToLower());

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting admin user");
                DatabaseHelper.DeleteUser("admin_user_16");

                Log.Logger.Information("=== END: TC 24.1.1 ===");
            }
        }

        [Fact(DisplayName = "TC 24.1.2 | De logbestandenpagina kan niet geladen worden (404-fout)")]
        public void LogsPage_FailsToLoad_Shows404Error()
        {
            Log.Logger.Information("=== START: TC 24.1.2 | De logbestandenpagina kan niet geladen worden (404-fout) ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin user");
            DatabaseHelper.CreateUser("admin_user_17", "test_password", 2); // Admin

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_17", baseUrl);

            POM.NavigateTo(baseUrl + "/home");

            try
            {
                POM.ClickButton("Logs", "btn-logfiles");

                POM.SimulateErrorTo(baseUrl + "/LogFiles");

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
                Log.Logger.Information("Cleanup: Deleting admin user");
                DatabaseHelper.DeleteUser("admin_user_17");

                Log.Logger.Information("=== END: TC 24.1.2 ===");
            }
        }

        [Fact(DisplayName = "TC 24.1.3 | Niet-beheerder krijgt 403 Forbidden bij toegang tot de logpagina")]
        public void LogsPage_AccessDenied_ForNonAdminUser()
        {
            Log.Logger.Information("=== START: TC 24.1.3 | Niet-beheerder krijgt 403 Forbidden bij toegang tot de logpagina ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating non-admin user (arts)");
            DatabaseHelper.CreateUser("doctor_user_5", "test_password", 3); // Arts

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "doctor_user_5", baseUrl);

            POM.NavigateTo(baseUrl + "/home");

            try
            {
                POM.NavigateTo(baseUrl + "/LogFiles");

                Log.Logger.Information("Asserting that 403 page is displayed");
                Assert.Contains("/403", driver.Url.ToLower());

                Log.Logger.Information("Asserting that user is not redirected to logs page");
                Assert.DoesNotContain("/LogFiles", driver.Url.ToLower());

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting non-admin user");
                DatabaseHelper.DeleteUser("doctor_user_5");

                Log.Logger.Information("=== END: TC 24.1.3 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}