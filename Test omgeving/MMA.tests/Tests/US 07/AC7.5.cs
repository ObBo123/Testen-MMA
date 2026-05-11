using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC7_5 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC7_5()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 7.5.1 | Waarschuwing verschijnt bij gevaarlijke combinatie van medicatie na wijziging")]
        public void DangerousCombinationWarning_ShowsAfterDosageChange()
        {
            Log.Logger.Information("=== START: TC 7.5.1 | Waarschuwing verschijnt bij gevaarlijke combinatie van medicatie na wijziging ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating test doctor and patient");
            DatabaseHelper.CreateUser("test_doctor_26", "test_password", 5);
            DatabaseHelper.CreateUser("test_patient_27", "test_password", 4);

            Log.Logger.Information("Setup: Creating prescription for patient with Ibuprofen and Prednison");
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                "test_patient_27", "test_doctor_26", "Ibuprofen", 2, "200mg - 08:00"
            );
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                "test_patient_27", "test_doctor_26", "Prednisone", 1, "5mg - 14:00"
            );

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_26", baseUrl);

            driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen");

            try
            {
                Log.Logger.Information("Updating dosage of Ibuprofen to '800 mg'");
                var dosageField = driver.FindElement(By.Id("dosage-input-Ibuprofen"));
                dosageField.Clear();
                dosageField.SendKeys("800 mg");

                Log.Logger.Information("Clicking 'Save' button");
                driver.FindElement(By.Id("btn-save-dosage")).Click();

                Log.Logger.Information("Asserting dangerous combination warning is displayed");
                var warningMsg = driver.FindElement(By.Id("warning-message")).Text;
                Assert.Equal("Waarschuwing: De combinatie van Ibuprofen en Prednisone is gevaarlijk", warningMsg);

                Log.Logger.Information("Confirming the warning to proceed with save");
                driver.FindElement(By.Id("btn-confirm-warning")).Click();

                Log.Logger.Information("Asserting dosage update is successfully saved");
                var successMsg = driver.FindElement(By.Id("success-message")).Text;
                Assert.Equal("De dosering is succesvol opgeslagen.", successMsg);

                Log.Logger.Information("Asserting updated dosage is reflected on the page");
                var pageSource = driver.FindElement(By.Id("dosage-input-Ibuprofen")).Text;
                Assert.Contains("800 mg", pageSource);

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
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_27");
                DatabaseHelper.DeleteUser("test_doctor_26");
                DatabaseHelper.DeleteUser("test_patient_27");

                Log.Logger.Information("=== END: TC 7.5.1 ===");
            }
        }

        [Fact(DisplayName = "TC 7.5.2 | Controlefunctie werkt niet, melding verschijnt maar wijziging gaat door")]
        public void DangerousCombinationCheck_FailsButChangeIsSaved()
        {
            Log.Logger.Information("=== START: TC 7.5.2 | Controlefunctie werkt niet, melding verschijnt maar wijziging gaat door ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating test doctor and patient");
            DatabaseHelper.CreateUser("test_doctor_27", "test_password", 5);
            DatabaseHelper.CreateUser("test_patient_28", "test_password", 4);

            Log.Logger.Information("Setup: Creating prescription with Ibuprofen and Prednison for patient");
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                "test_patient_28", "test_doctor_27", "Ibuprofen", 2, "200mg - 08:00"
            );
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                "test_patient_28", "test_doctor_27", "Prednisone", 1, "5mg - 14:00"
            );

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_27", baseUrl);

            driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen");

            try
            {
                Log.Logger.Information("Updating dosage of Ibuprofen to '800 mg'");
                var dosageField = driver.FindElement(By.Id("dosage-input-Ibuprofen"));
                dosageField.Clear();
                dosageField.SendKeys("800 mg");

                Log.Logger.Information("Clicking 'Save' button");
                driver.FindElement(By.Id("btn-save-dosage")).Click();

                Log.Logger.Information("Simulating error by navigating to false route");
                driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen/saveError");

                Log.Logger.Information("Asserting fallback warning message is displayed");
                var fallbackMsg = driver.FindElement(By.Id("warning-message")).Text;
                Assert.Equal("Kon medicijncombinatie niet checken. Controleer handmatig of de combinatie veilig is.", fallbackMsg);

                Log.Logger.Information("Asserting change was still saved despite warning");
                var successMsg = driver.FindElement(By.Id("success-message")).Text;
                Assert.Equal("De dosering is succesvol opgeslagen.", successMsg);

                Log.Logger.Information("Asserting updated dosage appears in UI");
                var pageSource = driver.FindElement(By.Id("dosage-input-Ibuprofen")).Text;
                Assert.Contains("800 mg", pageSource);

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
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_28");
                DatabaseHelper.DeleteUser("test_doctor_27");
                DatabaseHelper.DeleteUser("test_patient_28");

                Log.Logger.Information("=== END: TC 7.5.2 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}