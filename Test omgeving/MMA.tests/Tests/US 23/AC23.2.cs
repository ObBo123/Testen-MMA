using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC23_2 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC23_2()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 23.2.1 | Lijst met accounts en rollen wordt succesvol weergegeven")]
        public void AccountRightsPage_ShowsAllAccountsAndRoles_Successfully()
        {
            Log.Logger.Information("=== START: TC 23.2.1 | Lijst met accounts en rollen wordt succesvol weergegeven ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating multiple users with different roles");
            DatabaseHelper.CreateUser("admin_user_3", "test_password", 2); // Admin
            DatabaseHelper.CreateUser("doctor_user_1", "test_password", 3); // Arts
            DatabaseHelper.CreateUser("pharmacist_user_1", "test_password", 1); // Apotheker
            DatabaseHelper.CreateUser("patient_user_1", "test_password", 4); // Patiënt

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_3", baseUrl);

            POM.NavigateTo(baseUrl + "/rechten");

            try
            {
                Log.Logger.Information("Asserting that table with users is visible");
                var table = driver.FindElement(By.CssSelector("table.table"));
                Assert.True(table.Displayed, "Expected user management table to be visible.");

                Log.Logger.Information("Asserting that multiple user rows are present");
                var rows = driver.FindElements(By.CssSelector("tbody tr"));
                Assert.True(rows.Count >= 4, "Expected at least 4 users in the list.");

                Log.Logger.Information("Asserting that each row contains name, email, and role selector");
                foreach (var row in rows)
                {
                    Assert.True(row.Text.Contains("@"), "Expected email to be visible in each row.");
                    Assert.NotNull(row.FindElement(By.Name("NewRole")));
                }

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting created users from database");
                DatabaseHelper.DeleteUser("admin_user_3");
                DatabaseHelper.DeleteUser("doctor_user_1");
                DatabaseHelper.DeleteUser("pharmacist_user_1");
                DatabaseHelper.DeleteUser("patient_user_1");

                Log.Logger.Information("=== END: TC 23.2.1 ===");
            }
        }

        [Fact(DisplayName = "TC 23.2.2 | Foutmelding wanneer de lijst met accounts niet geladen kan worden")]
        public void AccountRightsPage_FailsToLoad_ShowsErrorMessage()
        {
            Log.Logger.Information("=== START: TC 23.2.2 | Foutmelding wanneer de lijst met accounts niet geladen kan worden ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin user");
            DatabaseHelper.CreateUser("admin_user_4", "test_password", 2);

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_4", baseUrl);

            POM.NavigateTo(baseUrl + "/rechten");

            try
            {
                POM.SimulateErrorTo(baseUrl + "/rechten");

                Log.Logger.Information("Asserting that user table is not displayed");
                var tables = driver.FindElements(By.CssSelector("table.table"));
                Assert.True(tables.Count == 0);

                Log.Logger.Information("Asserting that error message text is shown");
                var errorText = driver.FindElement(By.Id("error-message")).Text;
                Assert.Contains("De accountlijst kon niet worden geladen. Probeer het later opnieuw.", errorText);

                Log.Logger.Information("Asserting that admin remains on same page");
                Assert.Contains("/rechten", driver.Url.ToLower());

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting admin user");
                DatabaseHelper.DeleteUser("admin_user_4");

                Log.Logger.Information("=== END: TC 23.2.2 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}