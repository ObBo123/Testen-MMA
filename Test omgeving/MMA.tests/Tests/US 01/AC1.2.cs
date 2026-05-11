using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;
using MMA.tests.Utils;

namespace MMA.tests
{
    public class AC1_2 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC1_2()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 1.2.1 | Er kan ingelogd worden")]
        public void Login_IsPossible()
        {
            Log.Logger.Information("=== START: TC 1.2.1 | Er kan ingelogd worden ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            POM.NavigateTo(baseUrl);

            Log.Logger.Information("Setup: Creating test user in database");
            DatabaseHelper.CreateUser("test_username_1", "test_password", 4);

            try
            {
                POM.Login("test_username_1", "test_password");

                Log.Logger.Information("Asserting logged-in username is visible on page");
                var username = driver.FindElement(By.Name("user_name"));
                Assert.Equal("test_username_1", username.Text);
                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during the execution of this test!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting test user from database");
                DatabaseHelper.DeleteUser("test_username_1");

                Log.Logger.Information("=== END: TC 1.2.1 ===");
            }
        }

        [Fact(DisplayName = "TC 1.2.2 | Er verschijnt een melding als er geen gegevens zijn ingevuld")]
        public void Login_ShowsError_IfNoInputs()
        {
            Log.Logger.Information("=== START: TC 1.2.2 | Er verschijnt een melding als er geen gegevens zijn ingevuld ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            try
            {
                POM.Login();

                Log.Logger.Information("Asserting both error messages are shown");
                var errorU = driver.FindElement(By.Id("login-error-username"));
                var errorP = driver.FindElement(By.Id("login-error-password"));

                Assert.Equal("Username is required", errorU.Text);
                Assert.Equal("Password is required", errorP.Text);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during the execution of this test!");
                throw;
            }
            finally
            {
                Log.Logger.Information("=== END: TC 1.2.2 ===");
            }
        }

        [Fact(DisplayName = "TC 1.2.3 | Er verschijnt een melding als er geen gebruikersnaam is ingevuld")]
        public void Login_ShowsError_IfNoUsername()
        {
            Log.Logger.Information("=== START: TC 1.2.3 | Er verschijnt een melding als er geen gebruikersnaam is ingevuld ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            try
            {
                POM.Login("", "test_password");

                Log.Logger.Information("Asserting username error message is displayed");
                var errorU = driver.FindElement(By.Id("login-error-username"));
                Assert.Equal("Username is required", errorU.Text);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during the execution of this test!");
                throw;
            }
            finally
            {
                Log.Logger.Information("=== END: TC 1.2.3 ===");
            }
        }

        [Fact(DisplayName = "TC 1.2.4 | Er verschijnt een melding als er geen wachtwoord is ingevuld")]
        public void Login_ShowsError_IfNoPassword()
        {
            Log.Logger.Information("=== START: TC 1.2.4 | Er verschijnt een melding als er geen wachtwoord is ingevuld ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            try
            {
                POM.Login("test_username", "");

                Log.Logger.Information("Asserting password error message is displayed");
                var errorP = driver.FindElement(By.Id("login-error-password"));
                Assert.Equal("Password is required", errorP.Text);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during the execution of this test!");
                throw;
            }
            finally
            {
                Log.Logger.Information("=== END: TC 1.2.4 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}