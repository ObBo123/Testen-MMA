using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC6_3 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC6_3()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 6.3.1 | Voorschrift met meerdere medicijnen wordt succesvol opgeslagen")]
        public void Prescription_WithMultipleMedications_IsSuccessfullySaved()
        {
            Log.Logger.Information("=== START: TC 6.3.1 | Voorschrift met meerdere medicijnen wordt succesvol opgeslagen ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_7", "test_password", 5);

            Log.Logger.Information("Setup: Creating test patient in database");
            DatabaseHelper.CreateUser("test_patient_8", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_7", baseUrl);

            POM.NavigateTo(baseUrl + "/Prescriptions/new");

            try
            {
                POM.ClickCSS("Add medicin", ".btn.btn-outline-primary.mb-3");

                POM.AddMedication("Paracetamol", "500 mg", "08:00");

                POM.ClickName("Add to prescription", "action");

                POM.ClickCSS("Add medicin", ".btn.btn-outline-primary.mb-3");

                POM.AddMedication("Ibuprofen", "200 mg", "14:00");

                POM.ClickName("Add to prescription", "action");

                POM.ClickCSS("Save prescription", ".btn.btn-primary");

                Log.Logger.Information("Asserting that success message is displayed");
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
                Log.Logger.Information("Cleanup: Deleting test users from database");
                DatabaseHelper.DeleteUser("test_doctor_7");
                DatabaseHelper.DeleteUser("test_patient_8");

                Log.Logger.Information("=== END: TC 6.3.1 ===");
            }
        }

        [Fact(DisplayName = "TC 6.3.2 | Foutmelding bij mislukte opslag van voorschrift")]
        public void Prescription_ShowsError_WhenSaveFails()
        {
            Log.Logger.Information("=== START: TC 6.3.2 | Foutmelding bij mislukte opslag van voorschrift ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_8", "test_password", 5);

            Log.Logger.Information("Setup: Creating test patient in database");
            DatabaseHelper.CreateUser("test_patient_9", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_8", baseUrl);

            POM.NavigateTo(baseUrl + "/Prescriptions/new");

            try
            {
                POM.ClickCSS("Add medicin", ".btn.btn-outline-primary.mb-3");

                POM.AddMedication("Panadol", "500 mg", "08:00");

                POM.NavigateTo(baseUrl + "/Prescriptions/new");

                Log.Logger.Information("Asserting that error message is displayed");
                var errorMessage = driver.FindElement(By.Id("error-message-medicine")).Text;
                Assert.Equal("Het voorschrift kon niet worden opgeslagen. Probeer het later opnieuw.", errorMessage);

                Log.Logger.Information("Asserting that previously entered medication remains visible");
                var medicationList = driver.FindElement(By.Id("prescribed-medications")).Text;
                Assert.Contains("Paracetamol", medicationList);

                Log.Logger.Information("Asserting that user remains on same page");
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
                Log.Logger.Information("Cleanup: Deleting test users from database");
                DatabaseHelper.DeleteUser("test_doctor_8");
                DatabaseHelper.DeleteUser("test_patient_9");

                Log.Logger.Information("=== END: TC 6.3.2 ===");
            }
        }

        [Fact(DisplayName = "TC 6.3.3 | Opslaan niet mogelijk zonder voorgeschreven medicijnen")]
        public void Prescription_CannotBeSaved_WithoutMedications()
        {
            Log.Logger.Information("=== START: TC 6.3.3 | Opslaan niet mogelijk zonder voorgeschreven medicijnen ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_9", "test_password", 5);

            Log.Logger.Information("Setup: Creating test patient in database");
            DatabaseHelper.CreateUser("test_patient_10", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_9", baseUrl);

            POM.NavigateTo(baseUrl + "/Prescriptions/new");

            try
            {
                POM.ClickCSS("Save prescription", ".btn.btn-primary");

                Log.Logger.Information("Asserting that validation error message is displayed");
                var errorMessage = driver.FindElement(By.Id("error-message-medicine-required")).Text;
                Assert.Equal("Er zijn geen medicijnen toegevoegd aan het voorschrift. Voeg minimaal één medicijn toe voordat u kunt opslaan.", errorMessage);

                Log.Logger.Information("Asserting that user remains on same page");
                Assert.Contains("/Prescriptions/new", driver.Url);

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
                DatabaseHelper.DeleteUser("test_doctor_9");
                DatabaseHelper.DeleteUser("test_patient_10");

                Log.Logger.Information("=== END: TC 6.3.3 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}