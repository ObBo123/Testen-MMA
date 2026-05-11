using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC6_5 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC6_5()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 6.5.1 | Waarschuwing verschijnt bij dubbel voorschrift")]
        public void Prescription_ShowsWarning_ForDuplicateMedication()
        {
            Log.Logger.Information("=== START: TC 6.5.1 | Waarschuwing verschijnt bij dubbel voorschrift ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_12", "test_password", 5);

            Log.Logger.Information("Setup: Creating test patient in database");
            DatabaseHelper.CreateUser("test_patient_13", "test_password", 4);

            Log.Logger.Information("Setup: Creating existing prescription with Amoxicillin for patient");
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                patientUsername: "test_patient_13",
                doctorUsername: "test_doctor_12",
                medicineTradeName: "Amoxicillin",
                quantity: 3,
                instructions: "3x daags 500mg"
            );

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_12", baseUrl);

            POM.NavigateTo(baseUrl + "/Prescriptions/new");

            try
            {
                POM.ClickCSS("Add medicin", ".btn.btn-outline-primary.mb-3");

                POM.AddMedication("Amoxicillin", "500 mg", "08:00");

                POM.ClickName("Add to prescription", "action");

                POM.ClickCSS("Save prescription", ".btn.btn-primary");

                Log.Logger.Information("Asserting that duplicate prescription warning message is displayed");
                var warningMessage = driver.FindElement(By.Id("warning-message")).Text;
                Assert.Equal("Waarschuwing: U probeert Amoxicilline voor te schrijven. Dit medicijn staat al in het huidige voorschrift.", warningMessage);

                POM.ClickButton("Confirm", "btn-confirm-warning");

                Log.Logger.Information("Asserting that prescription is saved successfully after confirmation");
                var successMessage = driver.FindElement(By.Id("success-message")).Text;
                Assert.Equal("Het voorschrift is succesvol opgeslagen.", successMessage);

                Log.Logger.Information("Asserting that user remains on prescription overview page");
                Assert.Contains("/Prescriptions", driver.Url);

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
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_13");
                DatabaseHelper.DeleteUser("test_doctor_12");
                DatabaseHelper.DeleteUser("test_patient_13");

                Log.Logger.Information("=== END: TC 6.5.1 ===");
            }
        }

        [Fact(DisplayName = "TC 6.5.2 | Controle op dubbel voorschrift werkt niet, waarschuwing verschijnt alsnog")]
        public void Prescription_ShowsGenericWarning_WhenDuplicateCheckFails()
        {
            Log.Logger.Information("=== START: TC 6.5.2 | Controle op dubbel voorschrift werkt niet, waarschuwing verschijnt alsnog ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_13", "test_password", 5);

            Log.Logger.Information("Setup: Creating test patient in database");
            DatabaseHelper.CreateUser("test_patient_14", "test_password", 4);

            Log.Logger.Information("Setup: Creating existing prescription with Amoxicillin for patient");
            DatabaseHelper.AddExistingPrescriptionWithMedicine(
                patientUsername: "test_patient_14",
                doctorUsername: "test_doctor_13",
                medicineTradeName: "Amoxicillin",
                quantity: 3,
                instructions: "3x daags 500mg"
            );

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_13", baseUrl);

            POM.NavigateTo(baseUrl + "/Prescriptions/new");

            try
            {
                POM.ClickCSS("Add medicin", ".btn.btn-outline-primary.mb-3");

                POM.AddMedication("Amoxicillin", "500 mg", "08:00");

                POM.ClickName("Add to prescription", "action");

                POM.ClickCSS("Save prescription", ".btn.btn-primary");

                POM.SimulateErrorTo(baseUrl + "/Prescriptions");

                Log.Logger.Information("Asserting that generic warning message is displayed");
                var warningMessage = driver.FindElement(By.Id("warning-message")).Text;
                Assert.Equal("Kon medicijncombinatie niet checken. Controleer handmatig of de combinatie veilig is.", warningMessage);

                Log.Logger.Information("Asserting that prescription is still saved successfully despite the warning");
                var successMessage = driver.FindElement(By.Id("success-message")).Text;
                Assert.Equal("Het voorschrift is succesvol opgeslagen.", successMessage);

                Log.Logger.Information("Asserting that user remains on prescription overview page");
                Assert.Contains("/Prescriptions", driver.Url);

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
                DatabaseHelper.DeletePrescriptionsForPatient("test_patient_14");
                DatabaseHelper.DeleteUser("test_doctor_13");
                DatabaseHelper.DeleteUser("test_patient_14");

                Log.Logger.Information("=== END: TC 6.5.2 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}