using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC6_4 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC6_4()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 6.4.1 | Waarschuwing verschijnt bij gevaarlijke combinatie van medicijnen")]
        public void Prescription_ShowsWarning_ForDangerousDrugCombination()
        {
            Log.Logger.Information("=== START: TC 6.4.1 | Waarschuwing verschijnt bij gevaarlijke combinatie van medicijnen ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_10", "test_password", 5);

            Log.Logger.Information("Setup: Creating test patient in database");
            DatabaseHelper.CreateUser("test_patient_11", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_10", baseUrl);

            POM.NavigateTo(baseUrl + "/Prescriptions/new");

            try
            {
                POM.ClickCSS("Add medicin", ".btn.btn-outline-primary.mb-3");

                POM.AddMedication("Prednison", "10 mg", "08:00");

                POM.ClickName("Add to prescription", "action");

                POM.ClickCSS("Add medicin", ".btn.btn-outline-primary.mb-3");

                POM.AddMedication("Ibuprofen", "200 mg", "14:00");

                POM.ClickName("Add to prescription", "action");

                POM.ClickCSS("Save prescription", ".btn.btn-primary");

                Log.Logger.Information("Asserting that warning message for dangerous combination is displayed");
                var warningMessage = driver.FindElement(By.Id("warning-message")).Text;
                Assert.Equal("Waarschuwing: De combinatie van Ibuprofen en Prednison is gevaarlijk.", warningMessage);

                POM.ClickButton("Confirm", "btn-confirm-warning");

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
                DatabaseHelper.DeleteUser("test_doctor_10");
                DatabaseHelper.DeleteUser("test_patient_11");

                Log.Logger.Information("=== END: TC 6.4.1 ===");
            }
        }

        [Fact(DisplayName = "TC 6.4.2 | Waarschuwing verschijnt niet door fout in controlefunctie, proces gaat verder")]
        public void Prescription_Continues_WhenInteractionCheckFails()
        {
            Log.Logger.Information("=== START: TC 6.4.2 | Waarschuwing verschijnt niet door fout in controlefunctie, proces gaat verder ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_11", "test_password", 5);

            Log.Logger.Information("Setup: Creating test patient in database");
            DatabaseHelper.CreateUser("test_patient_12", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_11", baseUrl);

            POM.NavigateTo(baseUrl + "/Prescriptions/new");

            try
            {
                POM.ClickCSS("Add medicin", ".btn.btn-outline-primary.mb-3");

                POM.AddMedication("Prednison", "10 mg", "08:00");

                POM.ClickName("Add to prescription", "action");

                POM.ClickCSS("Add medicin", ".btn.btn-outline-primary.mb-3");

                POM.AddMedication("Ibuprofen", "200 mg", "14:00");

                POM.ClickName("Add to prescription", "action");

                POM.SimulateErrorTo(baseUrl + "/Prescriptions");

                POM.ClickCSS("Save prescription", ".btn.btn-primary");

                Log.Logger.Information("Asserting that fallback warning message is displayed");
                var fallbackMessage = driver.FindElement(By.Id("warning-message")).Text;
                Assert.Equal("Kon medicijncombinatie niet checken. Controleer handmatig of de combinatie veilig is.", fallbackMessage);

                Log.Logger.Information("Asserting that prescription is still saved successfully");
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
                DatabaseHelper.DeleteUser("test_doctor_11");
                DatabaseHelper.DeleteUser("test_patient_12");

                Log.Logger.Information("=== END: TC 6.4.2 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}