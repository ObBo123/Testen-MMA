using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;
using MMA.tests.Utils;

namespace MMA.tests
{
    public class AC1_3 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC1_3()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 1.3.1 | Er kan niet ingelogd worden met een verkeerde gebruikersnaam")]
        public void Login_Fails_WithInvalidUsername()
        {
            Log.Logger.Information("=== START: TC 1.3.1 | Er kan niet ingelogd worden met een verkeerde gebruikersnaam ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            POM.NavigateTo(baseUrl);

            Log.Logger.Information("Setup: Creating valid test account in DB");
            DatabaseHelper.CreateUser("test_username_2", "test_password", 4);

            try
            {
                POM.Login("false_username", "test_password");

                Log.Logger.Information("Asserting invalid login warning is displayed");
                var error = driver.FindElement(By.Id("login-error"));
                Assert.Equal("Username/password not recognized", error.Text);

                Log.Logger.Information("Asserting password field is cleared");
                var passwordInput = driver.FindElement(By.Id("Password"));
                Assert.Equal(string.Empty, passwordInput.GetAttribute("value"));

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
                DatabaseHelper.DeleteUser("test_username_2");

                Log.Logger.Information("=== END: TC 1.3.1 ===");
            }
        }

        [Fact(DisplayName = "TC 1.3.2 | Er kan niet ingelogd worden met een verkeerd wachtwoord")]
        public void Login_Fails_WithInvalidPassword()
        {
            Log.Logger.Information("=== START: TC 1.3.2 | Er kan niet ingelogd worden met een verkeerd wachtwoord ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            POM.NavigateTo(baseUrl);

            Log.Logger.Information("Setup: Creating valid test account in DB");
            DatabaseHelper.CreateUser("test_username_3", "test_password", 4);

            try
            {
                POM.Login("test_username_3", "false_password");

                Log.Logger.Information("Asserting invalid login warning is displayed");
                var error = driver.FindElement(By.Id("login-error"));
                Assert.Equal("Username/password not recognized", error.Text);

                Log.Logger.Information("Asserting password field is cleared");
                var passwordInput = driver.FindElement(By.Id("Password"));
                Assert.Equal(string.Empty, passwordInput.GetAttribute("value"));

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
                DatabaseHelper.DeleteUser("test_username_3");

                Log.Logger.Information("=== END: TC 1.3.2 ===");
            }
        }

        [Fact(DisplayName = "TC 1.3.3 | Er kan niet ingelogd worden met een ongeldig account")]
        public void Login_Fails_WithNonexistentAccount()
        {
            Log.Logger.Information("=== START: TC 1.3.3 | Er kan niet ingelogd worden met een ongeldig account ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            POM.NavigateTo(baseUrl);

            Log.Logger.Information("Setup: Creating valid test account in DB");
            DatabaseHelper.CreateUser("test_username_4", "test_password", 4);

            try
            {
                POM.Login("false_username", "false_password");

                Log.Logger.Information("Asserting invalid login warning is displayed");
                var error = driver.FindElement(By.Id("login-error"));
                Assert.Equal("Username/password not recognized", error.Text);

                Log.Logger.Information("Asserting password field is cleared");
                var passwordInput = driver.FindElement(By.Id("Password"));
                Assert.Equal(string.Empty, passwordInput.GetAttribute("value"));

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
                DatabaseHelper.DeleteUser("test_username_4");

                Log.Logger.Information("=== END: TC 1.3.3 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}