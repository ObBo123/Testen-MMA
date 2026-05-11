using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC6_6 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC6_6()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 6.6.1 | Opslaan van voorschrift wordt correct gelogd in de auditlog")]
        public void Prescription_Save_IsLoggedInAuditLog()
        {
            Log.Logger.Information("=== START: TC 6.6.1 | Opslaan van voorschrift wordt correct gelogd in de auditlog ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_14", "test_password", 5);

            Log.Logger.Information("Setup: Creating test patient in database");
            DatabaseHelper.CreateUser("test_patient_15", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_14", baseUrl);

            POM.NavigateTo(baseUrl + "/Prescriptions/new");

            try
            {
                POM.ClickCSS("Add medicin", ".btn.btn-outline-primary.mb-3");

                POM.AddMedication("Paracetamol", "500 mg", "08:00");

                POM.ClickName("Add to prescription", "action");

                POM.ClickCSS("Save prescription", ".btn.btn-primary");

                Log.Logger.Information("Asserting that success message is displayed");
                var successMessage = driver.FindElement(By.Id("success-message")).Text;
                Assert.Equal("Het voorschrift is succesvol opgeslagen.", successMessage);

                Log.Logger.Information("Assert that log exists");
                var auditEntry = DatabaseHelper.GetLatestAuditLogForPrescription("test_doctor_14");

                Assert.NotNull(auditEntry);
                Assert.True(auditEntry.Value.Timestamp > DateTime.Now.AddMinutes(-1));
                Assert.True(auditEntry.Value.UserId > 0);
                Assert.True(auditEntry.Value.PatientId > 0);
                Assert.Contains("Paracetamol", auditEntry.Value.Details, StringComparison.OrdinalIgnoreCase);
                Assert.Contains("500", auditEntry.Value.Details, StringComparison.OrdinalIgnoreCase);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting prescriptions and test users from database");
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_15");
                DatabaseHelper.DeleteUser("test_doctor_14");
                DatabaseHelper.DeleteUser("test_patient_15");

                Log.Logger.Information("=== END: TC 6.6.1 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}