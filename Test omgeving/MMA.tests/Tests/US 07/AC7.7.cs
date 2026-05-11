using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC7_7 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC7_7()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 7.7.1 | Wijziging in dosering wordt correct gelogd in de auditlog")]
        public void DosageChange_IsCorrectlyLoggedInDosageAuditLog()
        {
            Log.Logger.Information("=== START: TC 7.7.1 | Wijziging in dosering wordt correct gelogd in de auditlog ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating test doctor and patient");
            DatabaseHelper.CreateUser("test_doctor_32", "test_password", 5);
            DatabaseHelper.CreateUser("test_patient_33", "test_password", 4);

            Log.Logger.Information("Setup: Creating prescription with Paracetamol 500mg");
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                "test_patient_33", "test_doctor_32", "Panadol", 1, "500mg - 08:00"
            );

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_32", baseUrl);

            driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen");

            try
            {
                Log.Logger.Information("Changing dosage from 500mg to 1000mg");
                var dosageField = driver.FindElement(By.Id("dosage-input-Panadol"));
                dosageField.Clear();
                dosageField.SendKeys("1000 mg");

                Log.Logger.Information("Clicking 'Save' button");
                driver.FindElement(By.Id("btn-save-dosage")).Click();

                Log.Logger.Information("Asserting success message is displayed");
                var successMsg = driver.FindElement(By.Id("success-message")).Text;
                Assert.Equal("De dosering is succesvol opgeslagen.", successMsg);

                Log.Logger.Information("Fetching latest dosage audit log from database");
                var doctorId = DatabaseHelper.GetUserId("test_doctor_32");
                var patientId = DatabaseHelper.GetUserId("test_patient_33");
                var logEntry = DatabaseHelper.GetLatestDosageAuditLog(doctorId.ToString(), patientId.ToString());

                Assert.NotNull(logEntry);
                Assert.Equal("Panadol", logEntry?.MedicineName);
                Assert.Equal("500 mg", logEntry?.OldValue);
                Assert.Equal("1000 mg", logEntry?.NewValue);
                Assert.True(logEntry?.Timestamp > DateTime.Now.AddMinutes(-1));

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
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_33");
                DatabaseHelper.DeleteUser("test_doctor_32");
                DatabaseHelper.DeleteUser("test_patient_33");

                Log.Logger.Information("=== END: TC 7.7.1 ===");
            }
        }

        [Fact(DisplayName = "TC 7.7.2 | Wijziging in innametijd wordt correct gelogd in de auditlog")]
        public void IntakeTimeChange_IsCorrectlyLoggedInIntakeAuditLog()
        {
            Log.Logger.Information("=== START: TC 7.7.2 | Wijziging in innametijd wordt correct gelogd in de auditlog ===");

            Log.Logger.Information("Setup: Deleting all cookies");
            driver.Manage().Cookies.DeleteAllCookies();

            Log.Logger.Information("Setup: Creating test doctor and patient");
            DatabaseHelper.CreateUser("test_doctor_33", "test_password", 5);
            DatabaseHelper.CreateUser("test_patient_34", "test_password", 4);

            Log.Logger.Information("Setup: Creating prescription with Paracetamol at 08:00");
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                "test_patient_34", "test_doctor_33", "Panadol", 1, "500mg - 08:00"
            );

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_33", baseUrl);

            driver.Navigate().GoToUrl(baseUrl + "/patient/medicatie/wijzigen");

            try
            {
                Log.Logger.Information("Changing intake time from 08:00 to 10:00");
                var intakeField = driver.FindElement(By.Id("intake-time-input-Panadol"));
                intakeField.Clear();
                intakeField.SendKeys("10:00");

                Log.Logger.Information("Clicking 'Save' button");
                driver.FindElement(By.Id("btn-save-intake")).Click();

                Log.Logger.Information("Asserting success message is displayed");
                var successMsg = driver.FindElement(By.Id("success-message")).Text;
                Assert.Equal("De innametijd is succesvol opgeslagen.", successMsg);

                Log.Logger.Information("Fetching latest intake audit log from database");
                var doctorId = DatabaseHelper.GetUserId("test_doctor_33");
                var patientId = DatabaseHelper.GetUserId("test_patient_34");
                var logEntry = DatabaseHelper.GetLatestIntakeAuditLog(doctorId.ToString(), patientId.ToString());

                Assert.NotNull(logEntry);
                Assert.Equal("Panadol", logEntry?.MedicineName);
                Assert.Equal("08:00", logEntry?.OldValue);
                Assert.Equal("10:00", logEntry?.NewValue);
                Assert.True(logEntry?.Timestamp > DateTime.Now.AddMinutes(-1));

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
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_34");
                DatabaseHelper.DeleteUser("test_doctor_33");
                DatabaseHelper.DeleteUser("test_patient_34");

                Log.Logger.Information("=== END: TC 7.7.2 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}