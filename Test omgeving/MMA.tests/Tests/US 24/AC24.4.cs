using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC24_4 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC24_4()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 24.4.1 | Logbestanden worden correct gefilterd op geselecteerde datum")]
        public void LogsPage_FiltersBySelectedDate_Succeeds()
        {
            Log.Logger.Information("=== START: TC 24.4.1 | Logbestanden worden correct gefilterd op geselecteerde datum ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin user");
            DatabaseHelper.CreateUser("admin_user_23", "test_password", 2); // Admin

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_23", baseUrl);

            POM.NavigateTo(baseUrl + "/LogFiles");

            try
            {
                Log.Logger.Information("Selecting specific date from date filter input");
                var dateInput = driver.FindElement(By.Id("date-filter"));
                dateInput.Clear();
                dateInput.SendKeys("21-10-2025");

                POM.ClickButton("Filter", "btn-apply-date-filter");

                Log.Logger.Information("Asserting that only logs for 21-10-2025 are displayed");
                var logRows = driver.FindElements(By.ClassName("log-row"));
                Assert.True(logRows.Count > 0);

                foreach (var row in logRows)
                {
                    var dateText = row.FindElement(By.ClassName("log-date")).Text;
                    Assert.Equal("21-10-2025", dateText);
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
                DatabaseHelper.DeleteUser("admin_user_23");

                Log.Logger.Information("=== END: TC 24.4.1 ===");
            }
        }

        [Fact(DisplayName = "TC 24.4.2 | Foutmelding bij niet werkende datumfilter")]
        public void LogsPage_DateFilter_Fails_ShowsErrorMessage()
        {
            Log.Logger.Information("=== START: TC 24.4.2 | Foutmelding bij niet werkende datumfilter ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin user");
            DatabaseHelper.CreateUser("admin_user_24", "test_password", 2); // Admin

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_24", baseUrl);

            POM.NavigateTo(baseUrl + "/LogFiles");

            try
            {
                Log.Logger.Information("Selecting a date in the date filter");
                var dateInput = driver.FindElement(By.Id("date-filter"));
                dateInput.Clear();
                dateInput.SendKeys("21-10-2025");

                POM.ClickButton("Filter", "btn-apply-date-filter");

                Log.Logger.Information("Simulating backend filter service failure by navigating to error route");
                Log.Logger.Debug("URL: " + baseUrl + "/logs_filter_error");
                driver.Navigate().GoToUrl(baseUrl + "/logs_filter_error");

                Log.Logger.Information("Asserting that error message is displayed");
                var bodyText = driver.FindElement(By.TagName("body")).Text;
                Assert.Contains("De filter is op het moment niet beschikbaar, probeer het nog een keer.", bodyText);

                Log.Logger.Information("Asserting that no filtered logs are shown");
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
                DatabaseHelper.DeleteUser("admin_user_24");

                Log.Logger.Information("=== END: TC 24.4.2 ===");
            }
        }

        [Fact(DisplayName = "TC 24.4.3 | Geen logbestanden gevonden voor geselecteerde datum")]
        public void LogsPage_NoLogsFoundForSelectedDate_ShowsNoResultsMessage()
        {
            Log.Logger.Information("=== START: TC 24.4.3 | Geen logbestanden gevonden voor geselecteerde datum ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin user");
            DatabaseHelper.CreateUser("admin_user_25", "test_password", 2); // Admin

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_25", baseUrl);

            POM.NavigateTo(baseUrl + "/LogFiles");

            try
            {
                Log.Logger.Information("Selecting date without logs (01-01-2000)");
                var dateInput = driver.FindElement(By.Id("date-filter"));
                dateInput.Clear();
                dateInput.SendKeys("01-01-2000");

                POM.ClickButton("Filter", "btn-apply-date-filter");

                Log.Logger.Information("Asserting that 'no logs found' message is displayed");
                var message = driver.FindElement(By.Id("no-logs-message")).Text;
                Assert.Equal("Er zijn geen logbestanden gevonden voor de geselecteerde datum.", message);

                Log.Logger.Information("Asserting that no log entries are displayed");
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
                DatabaseHelper.DeleteUser("admin_user_25");

                Log.Logger.Information("=== END: TC 24.4.3 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}