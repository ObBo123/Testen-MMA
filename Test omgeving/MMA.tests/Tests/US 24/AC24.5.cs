using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC24_5 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC24_5()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 24.5.1 | Logbestanden worden correct gefilterd op geselecteerde gebruiker")]
        public void LogsPage_FiltersBySelectedUser_Succeeds()
        {
            Log.Logger.Information("=== START: TC 24.5.1 | Logbestanden worden correct gefilterd op geselecteerde gebruiker ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin user");
            DatabaseHelper.CreateUser("admin_user_26", "test_password", 2); // Admin

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_26", baseUrl);

            POM.NavigateTo(baseUrl + "/LogFiles");

            try
            {
                Log.Logger.Information("Entering username 'jdoe' in the user filter input");
                var userInput = driver.FindElement(By.Id("user-filter"));
                userInput.Clear();
                userInput.SendKeys("jdoe");

                POM.ClickButton("Filter", "btn-apply-user-filter");

                Log.Logger.Information("Asserting that only logs for user 'jdoe' are displayed");
                var logRows = driver.FindElements(By.ClassName("log-row"));
                Assert.True(logRows.Count > 0);

                foreach (var row in logRows)
                {
                    var userText = row.FindElement(By.ClassName("log-user")).Text;
                    Assert.Equal("jdoe", userText);
                }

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
                DatabaseHelper.DeleteUser("admin_user_26");

                Log.Logger.Information("=== END: TC 24.5.1 ===");
            }
        }

        [Fact(DisplayName = "TC 24.5.2 | Foutmelding bij niet werkende gebruikersfilter")]
        public void LogsPage_UserFilter_Fails_ShowsErrorMessage()
        {
            Log.Logger.Information("=== START: TC 24.5.2 | Foutmelding bij niet werkende gebruikersfilter ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin user");
            DatabaseHelper.CreateUser("admin_user_27", "test_password", 2); // Admin

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_27", baseUrl);

            POM.NavigateTo(baseUrl + "/LogFiles");

            try
            {
                Log.Logger.Information("Entering username 'jdoe' in the user filter input");
                var userInput = driver.FindElement(By.Id("user-filter"));
                userInput.Clear();
                userInput.SendKeys("jdoe");

                POM.ClickButton("Filter", "btn-apply-user-filter");

                POM.SimulateErrorTo(baseUrl + "/LogFiles");

                Log.Logger.Information("Asserting that error message is displayed");
                var bodyText = driver.FindElement(By.TagName("body")).Text;
                Assert.Contains("De filter is op het moment niet beschikbaar, probeer het nog een keer.", bodyText);

                Log.Logger.Information("Asserting that no logs are displayed");
                var logRows = driver.FindElements(By.ClassName("log-row"));
                Assert.True(logRows.Count == 0);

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
                DatabaseHelper.DeleteUser("admin_user_27");

                Log.Logger.Information("=== END: TC 24.5.2 ===");
            }
        }

        [Fact(DisplayName = "TC 24.5.3 | Geen logbestanden gevonden voor geselecteerde gebruiker")]
        public void LogsPage_NoLogsFoundForSelectedUser_ShowsNoResultsMessage()
        {
            Log.Logger.Information("=== START: TC 24.5.3 | Geen logbestanden gevonden voor geselecteerde gebruiker ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin user");
            DatabaseHelper.CreateUser("admin_user_28", "test_password", 2); // Admin

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_28", baseUrl);

            POM.NavigateTo(baseUrl + "/LogFiles");

            try
            {
                Log.Logger.Information("Entering non-existing username 'unknown_user' in the user filter input");
                var userInput = driver.FindElement(By.Id("user-filter"));
                userInput.Clear();
                userInput.SendKeys("unknown_user");

                POM.ClickButton("Filter", "btn-apply-user-filter");

                Log.Logger.Information("Asserting that 'no logs found' message is displayed");
                var message = driver.FindElement(By.Id("no-logs-message")).Text;
                Assert.Equal("Er zijn geen logbestanden gevonden voor de geselecteerde gebruiker.", message);

                Log.Logger.Information("Asserting that no logs are displayed");
                var logRows = driver.FindElements(By.ClassName("log-row"));
                Assert.True(logRows.Count == 0);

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
                DatabaseHelper.DeleteUser("admin_user_28");

                Log.Logger.Information("=== END: TC 24.5.3 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}