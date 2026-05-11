using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC23_1 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC23_1()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 23.1.1 | De pagina voor accountrechtenbeheer wordt succesvol geladen")]
        public void RightsManagementPage_LoadsSuccessfully_ForAdmin()
        {
            Log.Logger.Information("=== START: TC 23.1.1 | De pagina voor accountrechtenbeheer wordt succesvol geladen ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating administrator account");
            DatabaseHelper.CreateUser("admin_user_1", "test_password", 2);

            Log.Logger.Information("Setup: Authenticating administrator via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_1", baseUrl);

            POM.NavigateTo(baseUrl + "/home");

            try
            {
                POM.ClickButton("Rechten", "btn-rechten");

                Log.Logger.Information("Asserting redirect to account rights management page");
                Assert.Contains("/rechten", driver.Url.ToLower());

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting administrator account");
                DatabaseHelper.DeleteUser("admin_user_1");

                Log.Logger.Information("=== END: TC 23.1.1 ===");
            }
        }

        [Fact(DisplayName = "TC 23.1.2 | De pagina voor accountrechtenbeheer kan niet geladen worden (404-fout)")]
        public void RightsManagementPage_FailsToLoad_Shows404()
        {
            Log.Logger.Information("=== START: TC 23.1.2 | De pagina voor accountrechtenbeheer kan niet geladen worden (404-fout) ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating administrator account");
            DatabaseHelper.CreateUser("admin_user_2", "test_password", 2);

            Log.Logger.Information("Setup: Authenticating administrator via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_2", baseUrl);

            POM.NavigateTo(baseUrl + "/home");

            try
            {
                POM.ClickButton("Rechten", "btn-rechten");

                POM.SimulateErrorTo(baseUrl + "/rechten");

                Log.Logger.Information("Asserting that 404 page is displayed");
                Assert.Contains("/404", driver.Url.ToLower());

                Log.Logger.Information("Asserting error message or 404 title is visible");
                var errorTitle = driver.FindElement(By.ClassName("error-title")).Text.ToLower();
                Assert.Contains("404", errorTitle);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting administrator account");
                DatabaseHelper.DeleteUser("admin_user_2");

                Log.Logger.Information("=== END: TC 23.1.2 ===");
            }
        }

        [Fact(DisplayName = "TC 23.1.3 | Niet-beheerder krijgt 403 Forbidden bij toegang tot accountrechtenpagina")]
        public void RightsManagementPage_ShowsForbidden_ForNonAdmin()
        {
            Log.Logger.Information("=== START: TC 23.1.3 | Niet-beheerder krijgt 403 Forbidden bij toegang tot accountrechtenpagina ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating non-admin user (patient)");
            DatabaseHelper.CreateUser("test_patient_7", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating patient via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_patient_7", baseUrl);

            POM.NavigateTo(baseUrl + "/home");

            try
            {
                POM.NavigateTo(baseUrl + "/rechten");

                Log.Logger.Information("Asserting that user receives a 403 Forbidden page");
                Assert.Contains("/403", driver.Url.ToLower());

                Log.Logger.Information("Asserting forbidden access message is displayed");
                var message = driver.FindElement(By.Id("forbidden-message")).Text;
                Assert.Equal("U heeft geen toestemming om deze pagina te openen.", message);

                Log.Logger.Information("Asserting that user is not redirected to rights management content");
                Assert.DoesNotContain("/rechten", driver.Url.ToLower());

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
                DatabaseHelper.DeleteUser("test_patient_7");

                Log.Logger.Information("=== END: TC 23.1.3 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}