using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC7_1 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC7_1()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 7.1.1 | De wijzigpagina voor dosering en innametijd wordt succesvol geladen")]
        public void EditDosagePage_LoadsSuccessfully()
        {
            Log.Logger.Information("=== START: TC 7.1.1 | De wijzigpagina voor dosering en innametijd wordt succesvol geladen ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_15", "test_password", 5);

            Log.Logger.Information("Setup: Creating valid test patient in database");
            DatabaseHelper.CreateUser("test_patient_16", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_15", baseUrl);

            try
            {
                Log.Logger.Information("Navigating to patient overview page");
                Log.Logger.Debug("URL: " + baseUrl + "/patient/6");
                driver.Navigate().GoToUrl(baseUrl + "/patient/6");

                Log.Logger.Information("Clicking 'Dosering en innametijd wijzigen' button");
                driver.FindElement(By.Id("btn-edit-dosage")).Click();

                Log.Logger.Information("Asserting that user is redirected to the edit dosage page");
                Assert.Contains("/patient/medicatie/wijzigen", driver.Url.ToLower());

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting test users from database");
                DatabaseHelper.DeleteUser("test_doctor_15");
                DatabaseHelper.DeleteUser("test_patient_16");

                Log.Logger.Information("=== END: TC 7.1.1 ===");
            }
        }

        [Fact(DisplayName = "TC 7.1.2 | De wijzigpagina voor dosering en innametijd kan niet geladen worden")]
        public void EditDosagePage_FailsToLoad_WhenRouteBlocked()
        {
            Log.Logger.Information("=== START: TC 7.1.2 | De wijzigpagina voor dosering en innametijd kan niet geladen worden ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_16", "test_password", 5);

            Log.Logger.Information("Setup: Creating test patient in database");
            DatabaseHelper.CreateUser("test_patient_17", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_16", baseUrl);

            try
            {
                Log.Logger.Information("Navigating to patient overview page");
                Log.Logger.Debug("URL: " + baseUrl + "/patient/6");
                driver.Navigate().GoToUrl(baseUrl + "/patient/6");

                Log.Logger.Information("Clicking 'Dosering en innametijd wijzigen' button");
                driver.FindElement(By.Id("btn-edit-dosage")).Click();

                Log.Logger.Information("Navigating manually to broken route to simulate 404");
                driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen_broken");

                Log.Logger.Information("Asserting that user sees a 404 error page");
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
                Log.Logger.Information("Cleanup: Deleting test users from database");
                DatabaseHelper.DeleteUser("test_doctor_16");
                DatabaseHelper.DeleteUser("test_patient_17");

                Log.Logger.Information("=== END: TC 7.1.2 ===");
            }
        }

        [Fact(DisplayName = "TC 7.1.3 | Geen toegang tot wijzigpagina voor dosering en innametijd")]
        public void EditDosagePage_AccessDenied_ForNonDoctor()
        {
            Log.Logger.Information("=== START: TC 7.1.3 | Geen toegang tot wijzigpagina voor dosering en innametijd ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating unauthorized patient account");
            DatabaseHelper.CreateUser("test_patient_18", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating as patient via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_patient_18", baseUrl);

            try
            {
                Log.Logger.Information("Trying to access dosage edit page directly without proper role");
                driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen");

                Log.Logger.Information("Asserting that user receives a 403 Forbidden error page");
                Assert.Contains("/403", driver.Url.ToLower());

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting test patient from database");
                DatabaseHelper.DeleteUser("test_patient_18");

                Log.Logger.Information("=== END: TC 7.1.3 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}