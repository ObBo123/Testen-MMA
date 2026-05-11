using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC7_4 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC7_4()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 7.4.1 | Nieuwe innametijd wordt succesvol opgeslagen")]
        public void IntakeTimeChange_IsSuccessfullySaved()
        {
            Log.Logger.Information("=== START: TC 7.4.1 | Nieuwe innametijd wordt succesvol opgeslagen ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating test doctor and patient");
            DatabaseHelper.CreateUser("test_doctor_23", "test_password", 5);
            DatabaseHelper.CreateUser("test_patient_24", "test_password", 4);

            Log.Logger.Information("Setup: Creating prescription with Paracetamol for patient");
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                "test_patient_24", "test_doctor_23", "Panadol", 3, "08:00"
            );

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_23", baseUrl);

            driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen");

            try
            {
                Log.Logger.Information("Changing intake time to '10:00'");
                var intakeTimeField = driver.FindElement(By.Id("intake-time-input-Panadol"));
                intakeTimeField.Clear();
                intakeTimeField.SendKeys("10:00");
                Log.Logger.Debug("Intake time: 10:00");

                Log.Logger.Information("Clicking 'Save' button");
                driver.FindElement(By.Id("btn-save-intake")).Click();

                Log.Logger.Information("Asserting success message is displayed");
                var successMsg = driver.FindElement(By.Id("success-message")).Text;
                Assert.Equal("De innametijd is succesvol opgeslagen.", successMsg);

                Log.Logger.Information("Asserting updated intake time is reflected in UI");
                var pageSource = driver.FindElement(By.Id("intake-time-input-Panadol")).Text;
                Assert.Contains("10:00", pageSource);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting test data");
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_24");
                DatabaseHelper.DeleteUser("test_doctor_23");
                DatabaseHelper.DeleteUser("test_patient_24");

                Log.Logger.Information("=== END: TC 7.4.1 ===");
            }
        }

        [Fact(DisplayName = "TC 7.4.2 | Foutmelding bij mislukte opslag van nieuwe innametijd")]
        public void IntakeTimeChange_ShowsError_WhenSaveFails()
        {
            Log.Logger.Information("=== START: TC 7.4.2 | Foutmelding bij mislukte opslag van nieuwe innametijd ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating test doctor and patient");
            DatabaseHelper.CreateUser("test_doctor_24", "test_password", 5);
            DatabaseHelper.CreateUser("test_patient_25", "test_password", 4);

            Log.Logger.Information("Setup: Creating prescription for patient");
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                "test_patient_25", "test_doctor_24", "Panadol", 3, "08:00"
            );

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_24", baseUrl);

            Log.Logger.Information("Setup: Navigating to simulated broken page");
            driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen_error"); // simulate backend failure

            try
            {
                Log.Logger.Information("Changing intake time to '10:00'");
                var intakeTimeField = driver.FindElement(By.Id("intake-time-input-Panadol"));
                intakeTimeField.Clear();
                intakeTimeField.SendKeys("10:00");

                Log.Logger.Information("Clicking 'Save' button");
                driver.FindElement(By.Id("btn-save-intake")).Click();

                Log.Logger.Information("Simulating error by navigating to wrong route");
                driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen/saveError");

                Log.Logger.Information("Asserting error message for failed save is displayed");
                var errorMsg = driver.FindElement(By.Id("error-message")).Text;
                Assert.Equal("De innametijd kon niet worden opgeslagen. Probeer het later opnieuw.", errorMsg);

                Log.Logger.Information("Asserting old intake time is still visible");
                var pageSource = driver.FindElement(By.Id("intake-time-input-Panadol")).Text;
                Assert.Contains("08:00", pageSource);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting test data");
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_25");
                DatabaseHelper.DeleteUser("test_doctor_24");
                DatabaseHelper.DeleteUser("test_patient_25");

                Log.Logger.Information("=== END: TC 7.4.2 ===");
            }
        }

        [Fact(DisplayName = "TC 7.4.3 | Foutmelding bij invoer van ongeldige tijd")]
        public void IntakeTimeChange_ShowsError_WhenInvalidTimeEntered()
        {
            Log.Logger.Information("=== START: TC 7.4.3 | Foutmelding bij invoer van ongeldige tijd ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating test doctor and patient");
            DatabaseHelper.CreateUser("test_doctor_25", "test_password", 5);
            DatabaseHelper.CreateUser("test_patient_26", "test_password", 4);

            Log.Logger.Information("Setup: Creating prescription for patient");
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                "test_patient_26", "test_doctor_25", "Panadol", 3, "08:00"
            );

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_25", baseUrl);

            driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen");

            try
            {
                Log.Logger.Information("Entering invalid intake time '25:61'");
                var intakeTimeField = driver.FindElement(By.Id("intake-time-input-Panadol"));
                intakeTimeField.Clear();
                intakeTimeField.SendKeys("25:61");

                Log.Logger.Information("Clicking 'Save' button");
                driver.FindElement(By.Id("btn-save-intake")).Click();

                Log.Logger.Information("Asserting validation error for invalid time format");
                var errorMsg = driver.FindElement(By.Id("error-message")).Text;
                Assert.Equal("De opgegeven tijd is ongeldig. Gebruik het formaat uu:mm", errorMsg);

                Log.Logger.Information("Asserting change was not saved");
                var pageSource = driver.FindElement(By.Id("intake-time-input-Panadol")).Text;
                Assert.Contains("08:00", pageSource);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting test data");
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_26");
                DatabaseHelper.DeleteUser("test_doctor_25");
                DatabaseHelper.DeleteUser("test_patient_26");

                Log.Logger.Information("=== END: TC 7.4.3 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}