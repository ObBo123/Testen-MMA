using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC24_2 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC24_2()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 24.2.1 | Logbestanden worden in chronologische volgorde getoond")]
        public void LogsPage_ShowsLogsInChronologicalOrder()
        {
            Log.Logger.Information("=== START: TC 24.2.1 | Logbestanden worden in chronologische volgorde getoond ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin user");
            DatabaseHelper.CreateUser("admin_user_18", "test_password", 2); // Admin

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_18", baseUrl);

            POM.NavigateTo(baseUrl + "/LogFiles");

            try
            {
                Log.Logger.Information("Asserting that multiple log entries are visible on the page");
                var logRows = driver.FindElements(By.ClassName("log-row"));
                Assert.True(logRows.Count > 1);

                Log.Logger.Information("Extracting timestamps from log entries");
                var timestamps = logRows
                    .Select(r => DateTime.Parse(r.FindElement(By.ClassName("log-timestamp")).Text))
                    .ToList();

                Log.Logger.Information("Asserting that logs are sorted in descending order (newest first)");
                var sorted = timestamps.OrderByDescending(t => t).ToList();
                Assert.True(timestamps.SequenceEqual(sorted));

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
                DatabaseHelper.DeleteUser("admin_user_18");

                Log.Logger.Information("=== END: TC 24.2.1 ===");
            }
        }

        [Fact(DisplayName = "TC 24.2.2 | Foutmelding bij het niet kunnen laden van logbestanden")]
        public void LogsPage_FailsToLoad_ShowsErrorMessage()
        {
            Log.Logger.Information("=== START: TC 24.2.2 | Foutmelding bij het niet kunnen laden van logbestanden ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin user");
            DatabaseHelper.CreateUser("admin_user_19", "test_password", 2); // Admin

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_19", baseUrl);

            POM.NavigateTo(baseUrl + "/LogFiles");

            try
            {
                POM.SimulateErrorTo(baseUrl + "/LogFiles");

                Log.Logger.Information("Asserting that error message is displayed on the page");
                var bodyText = driver.FindElement(By.Id("error-message")).Text;
                Assert.Contains("De logbestanden konden niet geladen worden. Probeer het later opnieuw.", bodyText);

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
                DatabaseHelper.DeleteUser("admin_user_19");

                Log.Logger.Information("=== END: TC 24.2.2 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}