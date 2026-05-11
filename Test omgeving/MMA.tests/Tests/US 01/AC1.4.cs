using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;
using MMA.tests.Utils;

namespace MMA.tests
{
    public class AC1_4 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC1_4()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 1.4.1 | Succesvolle logins worden gelogd")]
        public void LoginLog_IsCreated_OnSuccessfulLogin()
        {
            Log.Logger.Information("=== START: TC 1.4.1 | Succesvolle logins worden gelogd ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            POM.NavigateTo(baseUrl);

            Log.Logger.Information("Setup: Creating valid test account in DB");
            DatabaseHelper.CreateUser("test_username_5", "test_password", 4);

            try
            {
                POM.Login("test_username_5", "test_password");

                Log.Logger.Information("Asserting login log in database contains correct user id, timestamp and status");
                var logEntry = DatabaseHelper.GetLatestLoginLog("test_username_5");
                Assert.NotNull(logEntry);
                Assert.Equal("succesvol", logEntry.Value.Status.ToLower());
                Assert.True(logEntry.Value.Timestamp > DateTime.Now.AddMinutes(-1));

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting test user from database");
                DatabaseHelper.DeleteUser("test_username_5");

                Log.Logger.Information("=== END: TC 1.4.1 ===");
            }
        }

        [Fact(DisplayName = "TC 1.4.2 | Er wordt een log aangemaakt voor loginpogingen met een verkeerde gebruikersnaam")]
        public void LoginLog_IsCreated_OnInvalidUsername()
        {
            Log.Logger.Information("=== START: TC 1.4.2 | Er wordt een log aangemaakt voor loginpogingen met een verkeerde gebruikersnaam ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            POM.NavigateTo(baseUrl);

            Log.Logger.Information("Setup: Creating valid test account in DB");
            DatabaseHelper.CreateUser("test_username_6", "test_password", 4);

            try
            {
                POM.Login("false_username", "test_password");

                Log.Logger.Information("Validating unsuccessful login log in database");
                var logEntry = DatabaseHelper.GetLatestLoginLog(null);
                Assert.NotNull(logEntry);
                Assert.Equal("onsuccesvol", logEntry.Value.Status.ToLower());
                Assert.True(logEntry.Value.Timestamp > DateTime.Now.AddMinutes(-1));

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting test user from database");
                DatabaseHelper.DeleteUser("test_username_6");

                Log.Logger.Information("=== END: TC 1.4.2 ===");
            }
        }

        [Fact(DisplayName = "TC 1.4.3 | Er wordt een log aangemaakt voor loginpogingen met een verkeerd wachtwoord")]
        public void LoginLog_IsCreated_OnInvalidPassword()
        {
            Log.Logger.Information("=== START: TC 1.4.3 | Er wordt een log aangemaakt voor loginpogingen met een verkeerd wachtwoord ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            POM.NavigateTo(baseUrl);

            Log.Logger.Information("Setup: Creating valid test account in DB");
            DatabaseHelper.CreateUser("test_username_7", "test_password", 4);

            try
            {
                POM.Login("test_username_7", "false_password");

                Log.Logger.Information("Validating unsuccessful login log in database");
                var logEntry = DatabaseHelper.GetLatestLoginLog("test_username_7");
                Assert.NotNull(logEntry);
                Assert.Equal("onsuccesvol", logEntry.Value.Status.ToLower());
                Assert.True(logEntry.Value.Timestamp > DateTime.Now.AddMinutes(-1));

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting test user from database");
                DatabaseHelper.DeleteUser("test_username_7");

                Log.Logger.Information("=== END: TC 1.4.3 ===");
            }
        }

        [Fact(DisplayName = "TC 1.4.4 | Er wordt een log aangemaakt voor loginpogingen met een ongeldig account")]
        public void LoginLog_IsCreated_OnInvalidAccount()
        {
            Log.Logger.Information("=== START: TC 1.4.4 | Er wordt een log aangemaakt voor loginpogingen met een ongeldig account ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            POM.NavigateTo(baseUrl);

            Log.Logger.Information("Setup: Creating valid test account in DB");
            DatabaseHelper.CreateUser("test_username_8", "test_password", 4);

            try
            {
                POM.Login("false_username", "false_password");

                Log.Logger.Information("Validating unsuccessful login log in database");
                var logEntry = DatabaseHelper.GetLatestLoginLog(null);
                Assert.NotNull(logEntry);
                Assert.Equal("onsuccesvol", logEntry.Value.Status.ToLower());
                Assert.True(logEntry.Value.Timestamp > DateTime.Now.AddMinutes(-1));

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting test user from database");
                DatabaseHelper.DeleteUser("test_username_8");

                Log.Logger.Information("=== END: TC 1.4.4 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}