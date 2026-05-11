using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC7_6 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC7_6()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 7.6.1 | Waarschuwing verschijnt bij dubbel voorschrift na wijziging")]
        public void DuplicatePrescriptionWarning_ShowsAfterDosageChange()
        {
            Log.Logger.Information("=== START: TC 7.6.1 | Waarschuwing verschijnt bij dubbel voorschrift na wijziging ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating test doctor and patient");
            DatabaseHelper.CreateUser("test_doctor_28", "test_password", 5);
            DatabaseHelper.CreateUser("test_patient_29", "test_password", 4);

            Log.Logger.Information("Setup: Creating two prescriptions with Amoxicilline to simulate duplication");
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                "test_patient_29", "test_doctor_28", "Amoxicillin", 3, "3x daags 500mg"
            );
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                "test_patient_29", "test_doctor_28", "Amoxicillin", 3, "3x daags 250mg"
            );

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_28", baseUrl);

            driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen");

            try
            {
                Log.Logger.Information("Updating dosage of Amoxicillin to match existing '500 mg'");
                var dosageField = driver.FindElement(By.Id("dosage-input-Amoxicillin"));
                dosageField.Clear();
                dosageField.SendKeys("500 mg");

                Log.Logger.Information("Clicking 'Save' button");
                driver.FindElement(By.Id("btn-save-dosage")).Click();

                Log.Logger.Information("Asserting duplicate prescription warning is displayed");
                var warningMsg = driver.FindElement(By.Id("warning-message")).Text;
                Assert.Equal("Waarschuwing: U probeert Amoxicilline van 500mg voor te schrijven. Dit medicijn staat al in het huidige voorschrift.", warningMsg);

                Log.Logger.Information("Confirming the warning to continue saving");
                driver.FindElement(By.Id("btn-confirm-warning")).Click();

                Log.Logger.Information("Asserting success message is displayed after confirmation");
                var successMsg = driver.FindElement(By.Id("success-message")).Text;
                Assert.Equal("De dosering is succesvol opgeslagen.", successMsg);

                Log.Logger.Information("Asserting dosage update is visible in UI");
                var pageSource = driver.PageSource.ToLower();
                Assert.Contains("500 mg", pageSource);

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
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_29");
                DatabaseHelper.DeleteUser("test_doctor_28");
                DatabaseHelper.DeleteUser("test_patient_29");

                Log.Logger.Information("=== END: TC 7.6.1 ===");
            }
        }

        [Fact(DisplayName = "TC 7.6.2 | Controle op dubbel voorschrift werkt niet – melding verschijnt maar wijziging wordt opgeslagen")]
        public void DuplicatePrescriptionCheck_FailsButChangeIsSaved()
        {
            Log.Logger.Information("=== START: TC 7.6.2 | Controle op dubbel voorschrift werkt niet – melding verschijnt maar wijziging wordt opgeslagen ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating test doctor and patient");
            DatabaseHelper.CreateUser("test_doctor_29", "test_password", 5);
            DatabaseHelper.CreateUser("test_patient_30", "test_password", 4);

            Log.Logger.Information("Setup: Creating existing prescription with Amoxicillin");
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                "test_patient_30", "test_doctor_29", "Amoxicillin", 3, "3x daags 500mg"
            );

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_29", baseUrl);

            driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen");

            try
            {
                Log.Logger.Information("Changing dosage of Amoxicillin to '500 mg'");
                var dosageField = driver.FindElement(By.Id("dosage-input-Amoxicillin"));
                dosageField.Clear();
                dosageField.SendKeys("500 mg");

                Log.Logger.Information("Clicking 'Save' button");
                driver.FindElement(By.Id("btn-save-dosage")).Click();

                Log.Logger.Information("Simulating error by navigating to false route");
                driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen/saveError");

                Log.Logger.Information("Asserting fallback message for failed duplicate check is displayed");
                var fallbackMsg = driver.FindElement(By.Id("warning-message")).Text;
                Assert.Equal("Kon medicijncombinatie niet checken. Controleer handmatig of de combinatie veilig is.", fallbackMsg);

                Log.Logger.Information("Asserting change was still saved successfully");
                var successMsg = driver.FindElement(By.Id("success-message")).Text;
                Assert.Equal("De dosering is succesvol opgeslagen.", successMsg);

                Log.Logger.Information("Asserting updated dosage appears in UI");
                var pageSource = driver.PageSource.ToLower();
                Assert.Contains("500 mg", pageSource);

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
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_30");
                DatabaseHelper.DeleteUser("test_doctor_29");
                DatabaseHelper.DeleteUser("test_patient_30");

                Log.Logger.Information("=== END: TC 7.6.2 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}