using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC23_4 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC23_4()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 23.4.1 | Aanpassing van accountrechten wordt correct vastgelegd in de auditlog")]
        public void RoleChange_IsLoggedCorrectly_InRoleChangeLog()
        {
            Log.Logger.Information("=== START: TC 23.4.1 | Aanpassing van accountrechten wordt correct vastgelegd in de auditlog ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin and target user accounts");
            DatabaseHelper.CreateUser("admin_user_5", "test_password", 2);  // Admin
            DatabaseHelper.CreateUser("target_user_1", "test_password", 4); // Patient (rol ≠ Arts)

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_5", baseUrl);

            POM.NavigateTo(baseUrl + "/Users");

            try
            {
                POM.ChangeRole("target_user_1", "Arts");

                Log.Logger.Information("Asserting that RoleChangeLog contains a matching entry");
                bool logExists = DatabaseHelper.RoleChangeLogContainsEntry("admin_user_5", "target_user_1", "Arts");
                Assert.True(logExists, "Expected a RoleChangeLog entry for this change.");

                Log.Logger.Information("Asserting that the new role appears correctly in the UI");
                var updatedSelect = new OpenQA.Selenium.Support.UI.SelectElement(driver.FindElements(By.CssSelector("tbody tr")).FirstOrDefault(r => r.Text.Contains("target_user_1")).FindElement(By.Name("NewRole")));
                Assert.Equal("Arts", updatedSelect.SelectedOption.Text);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Removing admin and target users from database");
                DatabaseHelper.DeleteUser("admin_user_5");
                DatabaseHelper.DeleteUser("target_user_1");

                Log.Logger.Information("=== END: TC 23.4.1 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}
