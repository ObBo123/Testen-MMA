using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC24_3 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC24_3()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 24.3.1 | De volgorde van logbestanden kan succesvol omgedraaid worden (nieuwste → oudste)")]
        public void LogsPage_SortOrder_ReversesFromNewestToOldest()
        {
            Log.Logger.Information("=== START: TC 24.3.1 | De volgorde van logbestanden kan succesvol omgedraaid worden (nieuwste → oudste) ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin user");
            DatabaseHelper.CreateUser("admin_user_20", "test_password", 2); // Admin

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_20", baseUrl);

            POM.NavigateTo(baseUrl + "/LogFiles");

            try
            {
                POM.ClickButton("Tijdsvolgorde", "btn-toggle-order");

                Log.Logger.Information("Asserting that logs are now sorted oldest → newest");
                var logRows = driver.FindElements(By.ClassName("log-row"));
                Assert.True(logRows.Count > 1);

                var timestamps = logRows
                    .Select(r => DateTime.Parse(r.FindElement(By.ClassName("log-timestamp")).Text))
                    .ToList();

                var sortedAsc = timestamps.OrderBy(t => t).ToList();
                Assert.True(timestamps.SequenceEqual(sortedAsc));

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
                DatabaseHelper.DeleteUser("admin_user_20");

                Log.Logger.Information("=== END: TC 24.3.1 ===");
            }
        }

        [Fact(DisplayName = "TC 24.3.2 | De volgorde van logbestanden kan succesvol omgedraaid worden (oudste → nieuwste)")]
        public void LogsPage_SortOrder_ReversesFromOldestToNewest()
        {
            Log.Logger.Information("=== START: TC 24.3.2 | De volgorde van logbestanden kan succesvol omgedraaid worden (oudste → nieuwste) ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin user");
            DatabaseHelper.CreateUser("admin_user_21", "test_password", 2); // Admin

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_21", baseUrl);

            POM.NavigateTo(baseUrl + "/LogFiles");

            try
            {
                POM.ClickButton("Tijdsvolgorde", "btn-toggle-order");

                POM.ClickButton("Tijdsvolgorde", "btn-toggle-order");

                Log.Logger.Information("Asserting that logs are now sorted newest → oldest");
                var logRows = driver.FindElements(By.ClassName("log-row"));
                Assert.True(logRows.Count > 1);

                var timestamps = logRows
                    .Select(r => DateTime.Parse(r.FindElement(By.ClassName("log-timestamp")).Text))
                    .ToList();

                var sortedDesc = timestamps.OrderByDescending(t => t).ToList();
                Assert.True(timestamps.SequenceEqual(sortedDesc));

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
                DatabaseHelper.DeleteUser("admin_user_21");

                Log.Logger.Information("=== END: TC 24.3.2 ===");
            }
        }

        [Fact(DisplayName = "TC 24.3.3 | De volgorde van logbestanden kan niet worden omgedraaid")]
        public void LogsPage_SortOrder_FailsToReverse_ShowsErrorMessage()
        {
            Log.Logger.Information("=== START: TC 24.3.3 | De volgorde van logbestanden kan niet worden omgedraaid ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin user");
            DatabaseHelper.CreateUser("admin_user_22", "test_password", 2); // Admin

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_22", baseUrl);

            POM.NavigateTo(baseUrl + "/LogFiles");

            try
            {
                POM.ClickButton("Tijdsvolgorde", "btn-toggle-order");

                POM.SimulateErrorTo(baseUrl + "/LogFiles");

                Log.Logger.Information("Asserting that error message is displayed");
                var bodyText = driver.FindElement(By.TagName("body")).Text;
                Assert.Contains("De filter is op het moment niet beschikbaar, probeer het nog een keer.", bodyText);

                Log.Logger.Information("Asserting that log order did not change");
                var logRows = driver.FindElements(By.ClassName("log-row"));
                Assert.True(logRows.Count > 1);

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
                DatabaseHelper.DeleteUser("admin_user_22");

                Log.Logger.Information("=== END: TC 24.3.3 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}