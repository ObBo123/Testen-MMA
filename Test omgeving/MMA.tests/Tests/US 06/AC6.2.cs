using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC6_2 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC6_2()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 6.2.1 | Medicijn wordt succesvol toegevoegd aan het voorschrift")]
        public void Medication_IsSuccessfullyAdded_ToPrescription()
        {
            Log.Logger.Information("=== START: TC 6.2.1 | Medicijn wordt succesvol toegevoegd aan het voorschrift ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_3", "test_password", 5);

            Log.Logger.Information("Setup: Creating test patient in database");
            DatabaseHelper.CreateUser("test_patient_4", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_3", baseUrl);

            POM.NavigateTo(baseUrl + "/Prescriptions/AddMedicineToPrescription");

            try
            {
                POM.AddMedication("Paracetamol", "500 mg", "08:00");

                POM.ClickName("Add to prescription", "action");

                Log.Logger.Information("Asserting that medication appears in prescription list");
                var medicationList = driver.FindElement(By.Id("prescribed-medications")).Text;
                Assert.Contains("Paracetamol", medicationList);
                Assert.Contains("500 mg", medicationList);
                Assert.Contains("08:00", medicationList);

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
                DatabaseHelper.DeleteUser("test_doctor_3");
                DatabaseHelper.DeleteUser("test_patient_4");

                Log.Logger.Information("=== END: TC 6.2.1 ===");
            }
        }

        [Fact(DisplayName = "TC 6.2.2 | Foutmelding bij ongeldige innametijd")]
        public void Medication_ShowsError_OnInvalidIntakeTime()
        {
            Log.Logger.Information("=== START: TC 6.2.2 | Foutmelding bij ongeldige innametijd ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_4", "test_password", 5);

            Log.Logger.Information("Setup: Creating test patient in database");
            DatabaseHelper.CreateUser("test_patient_5", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_4", baseUrl);

            POM.NavigateTo(baseUrl + "/Prescriptions/AddMedicineToPrescription");

            try
            {
                POM.AddMedication("Paracetamol", "500 mg", "25:61");

                POM.ClickName("Add to prescription", "action");

                Log.Logger.Information("Asserting that invalid intake time error message is displayed");
                var error = driver.FindElement(By.Id("error-message-intake")).Text;
                Assert.Equal("De opgegeven innametijd is ongeldig. Gebruik het formaat uu:mm.", error);

                Log.Logger.Information("Asserting that user remains on same page");
                Assert.Contains("/Prescriptions/AddMedicineToPrescription", driver.Url);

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
                DatabaseHelper.DeleteUser("test_doctor_4");
                DatabaseHelper.DeleteUser("test_patient_5");

                Log.Logger.Information("=== END: TC 6.2.2 ===");
            }
        }

        [Fact(DisplayName = "TC 6.2.3 | Error message when negative dosage is entered")]
        public void Medication_ShowsError_OnNegativeDosage()
        {
            Log.Logger.Information("=== START: TC 6.2.3 | Error message when negative dosage is entered ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_5", "test_password", 5);

            Log.Logger.Information("Setup: Creating test patient in database");
            DatabaseHelper.CreateUser("test_patient_6", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_5", baseUrl);

            POM.NavigateTo(baseUrl + "/Prescriptions/AddMedicineToPrescription");

            try
            {
                POM.AddMedication("Paracetamol", "-500 mg", "08:00");

                POM.ClickName("Add to prescription", "action");

                Log.Logger.Information("Asserting that dosage validation error message is displayed");
                var error = driver.FindElement(By.Id("error-message-dosage")).Text;
                Assert.Equal("De dosering moet een positief getal zijn.", error);

                Log.Logger.Information("Asserting that user remains on same page");
                Assert.Contains("/Prescriptions/AddMedicineToPrescription", driver.Url);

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
                DatabaseHelper.DeleteUser("test_doctor_5");
                DatabaseHelper.DeleteUser("test_patient_6");

                Log.Logger.Information("=== END: TC 6.2.3 ===");
            }
        }

        [Fact(DisplayName = "TC 6.2.4 | Foutmelding bij ontbrekende invoervelden")]
        public void Medication_ShowsError_OnMissingFields()
        {
            Log.Logger.Information("=== START: TC 6.2.4 | Foutmelding bij ontbrekende invoervelden ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating test doctor in database");
            DatabaseHelper.CreateUser("test_doctor_6", "test_password", 5);

            Log.Logger.Information("Setup: Creating test patient in database");
            DatabaseHelper.CreateUser("test_patient_7", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating doctor via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "test_doctor_6", baseUrl);

            POM.NavigateTo(baseUrl + "/Prescriptions/AddMedicineToPrescription");

            try
            {
                POM.AddMedication("Paracetamol", "", "08:00");

                POM.ClickName("Add to prescription", "action");

                Log.Logger.Information("Asserting that required fields error message is displayed");
                var error = driver.FindElement(By.Id("error-message-required")).Text;
                Assert.Equal("Vul alle verplichte velden in (medicijn, innametijd en dosering).", error);

                Log.Logger.Information("Asserting that user remains on same page");
                Assert.Contains("/Prescriptions/AddMedicineToPrescription", driver.Url);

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
                DatabaseHelper.DeleteUser("test_doctor_6");
                DatabaseHelper.DeleteUser("test_patient_7");

                Log.Logger.Information("=== END: TC 6.2.4 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}