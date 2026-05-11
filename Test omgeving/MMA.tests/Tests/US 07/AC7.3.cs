using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC7_3 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC7_3()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 7.3.1 | Nieuwe dosering wordt succesvol opgeslagen")]
        public void DosageChange_IsSuccessfullySaved()
        {
            Log.Logger.Information("=== START: TC 7.3.1 | Nieuwe dosering wordt succesvol opgeslagen ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_19", "test_password", 5);

            Log.Logger.Information("Setup: Creating test patient in database");
            DatabaseHelper.CreateUser("test_patient_20", "test_password", 4);

            Log.Logger.Information("Setup: Creating existing prescription for patient (Paracetamol)");
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                "test_patient_20", "test_doctor_19", "Panadol", 3, "3x daags 500mg"
            );

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_19", baseUrl);

            driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen");

            try
            {
                Log.Logger.Information("Updating dosage to new value '1000 mg'");
                var dosageField = driver.FindElement(By.Id("dosage-input-Panadol"));
                dosageField.Clear();
                dosageField.SendKeys("1000 mg");
                Log.Logger.Debug("Dosage: 1000mg");

                Log.Logger.Information("Clicking 'Save' button");
                driver.FindElement(By.Id("btn-save-dosage")).Click();

                Log.Logger.Information("Asserting success message is displayed");
                var successMsg = driver.FindElement(By.Id("success-message")).Text;
                Assert.Equal("De dosering is succesvol opgeslagen.", successMsg);

                Log.Logger.Information("Asserting updated dosage is reflected in the system");
                var newDosage = driver.FindElement(By.Id("dosage-input-Panadol")).Text;
                Assert.Contains("1000 mg", newDosage);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting test data from database");
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_20");
                DatabaseHelper.DeleteUser("test_doctor_19");
                DatabaseHelper.DeleteUser("test_patient_20");

                Log.Logger.Information("=== END: TC 7.3.1 ===");
            }
        }

        [Fact(DisplayName = "TC 7.3.2 | Foutmelding bij mislukte opslag van nieuwe dosering")]
        public void DosageChange_ShowsError_WhenSaveFails()
        {
            Log.Logger.Information("=== START: TC 7.3.2 | Foutmelding bij mislukte opslag van nieuwe dosering ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating test doctor and patient");
            DatabaseHelper.CreateUser("test_doctor_20", "test_password", 5);
            DatabaseHelper.CreateUser("test_patient_21", "test_password", 4);

            Log.Logger.Information("Setup: Creating existing prescription for patient");
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                "test_patient_21", "test_doctor_20", "Panadol", 3, "3x daags 500mg"
            );

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_20", baseUrl);

            driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen");

            try
            {
                Log.Logger.Information("Changing dosage to '1000 mg'");
                var dosageField = driver.FindElement(By.Id("dosage-input-Panadol"));
                dosageField.Clear();
                dosageField.SendKeys("1000 mg");
                Log.Logger.Debug("Dosage: 1000mg");

                Log.Logger.Information("Clicking 'Save' button");
                driver.FindElement(By.Id("btn-save-dosage")).Click();

                Log.Logger.Information("Simulating error by navigating to wrong route");
                driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen/saveError");

                Log.Logger.Information("Asserting error message is displayed");
                var errorMsg = driver.FindElement(By.Id("error-message")).Text;
                Assert.Equal("De dosering kon niet worden opgeslagen. Probeer het later opnieuw.", errorMsg);

                Log.Logger.Information("Asserting old dosage is still visible");
                var pageSource = driver.PageSource.ToLower();
                Assert.Contains("500mg", pageSource);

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
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_21");
                DatabaseHelper.DeleteUser("test_doctor_20");
                DatabaseHelper.DeleteUser("test_patient_21");

                Log.Logger.Information("=== END: TC 7.3.2 ===");
            }
        }

        [Fact(DisplayName = "TC 7.3.3 | Foutmelding bij dosering met waarde 0")]
        public void DosageChange_ShowsError_WhenValueIsZero()
        {
            Log.Logger.Information("=== START: TC 7.3.3 | Foutmelding bij dosering met waarde 0 ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating test doctor and patient");
            DatabaseHelper.CreateUser("test_doctor_21", "test_password", 5);
            DatabaseHelper.CreateUser("test_patient_22", "test_password", 4);

            Log.Logger.Information("Setup: Creating prescription with Paracetamol");
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                "test_patient_22", "test_doctor_21", "Panadol", 3, "3x daags 500mg"
            );

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_21", baseUrl);

            driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen");

            try
            {
                Log.Logger.Information("Entering dosage value '0 mg'");
                var dosageField = driver.FindElement(By.Id("dosage-input-Panadol"));
                dosageField.Clear();
                dosageField.SendKeys("0 mg");
                Log.Logger.Debug("Dosage: 0mg");

                Log.Logger.Information("Clicking 'Save' button");
                driver.FindElement(By.Id("btn-save-dosage")).Click();

                Log.Logger.Information("Asserting error message for invalid dosage");
                var errorMsg = driver.FindElement(By.Id("error-message")).Text;
                Assert.Equal("De dosering moet groter zijn dan 0.", errorMsg);

                Log.Logger.Information("Asserting change was not saved");
                var pageSource = driver.PageSource.ToLower();
                Assert.Contains("500mg", pageSource);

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
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_22");
                DatabaseHelper.DeleteUser("test_doctor_21");
                DatabaseHelper.DeleteUser("test_patient_22");

                Log.Logger.Information("=== END: TC 7.3.3 ===");
            }
        }

        [Fact(DisplayName = "TC 7.3.4 | Foutmelding bij negatieve dosering")]
        public void DosageChange_ShowsError_WhenValueIsNegative()
        {
            Log.Logger.Information("=== START: TC 7.3.4 | Foutmelding bij negatieve dosering ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating test doctor and patient");
            DatabaseHelper.CreateUser("test_doctor_22", "test_password", 5);
            DatabaseHelper.CreateUser("test_patient_23", "test_password", 4);

            Log.Logger.Information("Setup: Creating prescription with Paracetamol");
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                "test_patient_23", "test_doctor_22", "Panadol", 3, "3x daags 500mg"
            );

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_22", baseUrl);

            driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen");

            try
            {
                Log.Logger.Information("Entering negative dosage value '-500 mg'");
                var dosageField = driver.FindElement(By.Id("dosage-input-Panadol"));
                dosageField.Clear();
                dosageField.SendKeys("-500 mg");
                Log.Logger.Debug("Dosage: -500mg");

                Log.Logger.Information("Clicking 'Save' button");
                driver.FindElement(By.Id("btn-save-dosage")).Click();

                Log.Logger.Information("Asserting error message for negative dosage");
                var errorMsg = driver.FindElement(By.Id("error-message")).Text;
                Assert.Equal("De dosering moet een positief getal zijn.", errorMsg);

                Log.Logger.Information("Asserting dosage change was not saved");
                var pageSource = driver.PageSource.ToLower();
                Assert.Contains("500mg", pageSource);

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
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_23");
                DatabaseHelper.DeleteUser("test_doctor_22");
                DatabaseHelper.DeleteUser("test_patient_23");

                Log.Logger.Information("=== END: TC 7.3.4 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}