using Microsoft.Extensions.Configuration.UserSecrets;
using MMA.tests.Utils;
using MySqlConnector;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MMA.tests
{
    public class AC23_3 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC23_3()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 23.3.1 | Rol van account wordt succesvol gewijzigd naar Admin")]
        public void RoleChange_ToAdmin_Succeeds()
        {
            Log.Logger.Information("=== START: TC 23.3.1 | Rol van account wordt succesvol gewijzigd naar Admin ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin and target user accounts");
            DatabaseHelper.CreateUser("admin_user_6", "test_password", 2);  // Beheerder
            DatabaseHelper.CreateUser("target_user_2", "test_password", 4); // Niet-admin (patiënt)

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_6", baseUrl);

            POM.NavigateTo(baseUrl + "/Users");

            try
            {
                POM.ChangeRole("target_user_2", "Admin");

                Log.Logger.Information("Asserting that the dropdown now shows 'Admin'");
                var updatedSelect = new OpenQA.Selenium.Support.UI.SelectElement(driver.FindElements(By.CssSelector("tbody tr")).FirstOrDefault(r => r.Text.Contains("target_user_2")).FindElement(By.Name("NewRole")));
                Assert.Equal("Admin", updatedSelect.SelectedOption.Text);

                Log.Logger.Information("Asserting that success is reflected in database");
                var newRole = DatabaseHelper.GetUserRoleByUsername("target_user_2");
                Assert.Equal(2, newRole);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting admin and target users");
                DatabaseHelper.DeleteUser("admin_user_6");
                DatabaseHelper.DeleteUser("target_user_2");

                Log.Logger.Information("=== END: TC 23.3.1 ===");
            }
        }

        [Fact(DisplayName = "TC 23.3.2 | Foutmelding bij mislukte wijziging naar Admin")]
        public void RoleChange_ToAdmin_Fails_ShowsErrorMessage()
        {
            Log.Logger.Information("=== START: TC 23.3.2 | Foutmelding bij mislukte wijziging naar Admin ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin and target user accounts");
            DatabaseHelper.CreateUser("admin_user_7", "test_password", 2);  // Beheerder
            DatabaseHelper.CreateUser("target_user_3", "test_password", 4); // Niet-admin (patiënt)

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_7", baseUrl);

            POM.NavigateTo(baseUrl + "/Users");

            try
            {
                POM.ChangeRole("target_user_3", "Admin");

                POM.SimulateErrorTo(baseUrl + "/Users");

                Log.Logger.Information("Asserting that error message is displayed on page");
                var bodyText = driver.FindElement(By.TagName("body")).Text;
                Assert.Contains("Rolwijziging naar Admin mislukt. Probeer het later opnieuw.", bodyText);

                Log.Logger.Information("Asserting that role was NOT changed in database");
                var currentRole = DatabaseHelper.GetUserRoleByUsername("target_user_3");
                Assert.NotEqual(2, currentRole);

                Log.Logger.Information("Asserting that UI still shows the old role");
                var updatedSelect = new OpenQA.Selenium.Support.UI.SelectElement(driver.FindElements(By.CssSelector("tbody tr")).FirstOrDefault(r => r.Text.Contains("target_user_3")).FindElement(By.Name("NewRole")));
                Assert.NotEqual("Admin", updatedSelect.SelectedOption.Text);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting admin and target users");
                DatabaseHelper.DeleteUser("admin_user_7");
                DatabaseHelper.DeleteUser("target_user_3");

                Log.Logger.Information("=== END: TC 23.3.2 ===");
            }
        }

        [Fact(DisplayName = "TC 23.3.3 | Rol van account wordt succesvol gewijzigd naar Zorgverzekeraar")]
        public void RoleChange_ToZorgverzekeraar_Succeeds()
        {
            Log.Logger.Information("=== START: TC 23.3.3 | Rol van account wordt succesvol gewijzigd naar Zorgverzekeraar ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin and target user accounts");
            DatabaseHelper.CreateUser("admin_user_8", "test_password", 2);
            DatabaseHelper.CreateUser("target_user_4", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_8", baseUrl);

            POM.NavigateTo(baseUrl + "/Users");

            try
            {
                POM.ChangeRole("target_user_4", "Zorgverzekeraar");

                Log.Logger.Information("Asserting that the dropdown now shows 'Zorgverzekeraar'");
                var updatedSelect = new OpenQA.Selenium.Support.UI.SelectElement(driver.FindElements(By.CssSelector("tbody tr")).FirstOrDefault(r => r.Text.Contains("target_user_4")).FindElement(By.Name("NewRole")));
                Assert.Equal("Zorgverzekeraar", updatedSelect.SelectedOption.Text);

                Log.Logger.Information("Asserting that success is reflected in database");
                var newRole = DatabaseHelper.GetUserRoleByUsername("target_user_4");
                Assert.Equal(5, newRole);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting admin and target users");
                DatabaseHelper.DeleteUser("admin_user_8");
                DatabaseHelper.DeleteUser("target_user_4");

                Log.Logger.Information("=== END: TC 23.3.3 ===");
            }
        }

        [Fact(DisplayName = "TC 23.3.4 | Foutmelding bij mislukte wijziging naar Zorgverzekeraar")]
        public void RoleChange_ToZorgverzekeraar_Fails_ShowsErrorMessage()
        {
            Log.Logger.Information("=== START: TC 23.3.4 | Foutmelding bij mislukte wijziging naar Zorgverzekeraar ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin and target user accounts");
            DatabaseHelper.CreateUser("admin_user_9", "test_password", 2);
            DatabaseHelper.CreateUser("target_user_5", "test_password", 4);

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_9", baseUrl);

            POM.NavigateTo(baseUrl + "/Users");

            try
            {
                POM.ChangeRole("target_user_5", "Zorgverzekeraar");

                POM.SimulateErrorTo(baseUrl + "/Users");

                Log.Logger.Information("Asserting that error message is displayed on page");
                var bodyText = driver.FindElement(By.TagName("body")).Text;
                Assert.Contains("Rolwijziging naar Zorgverzekeraar mislukt. Probeer het later opnieuw.", bodyText);

                Log.Logger.Information("Asserting that role was NOT changed in database");
                var currentRole = DatabaseHelper.GetUserRoleByUsername("target_user_5");
                Assert.NotEqual(5, currentRole);

                Log.Logger.Information("Asserting that UI still shows the old role");
                var updatedSelect = new OpenQA.Selenium.Support.UI.SelectElement(driver.FindElements(By.CssSelector("tbody tr")).FirstOrDefault(r => r.Text.Contains("target_user_5")).FindElement(By.Name("NewRole")));
                Assert.NotEqual("Zorgverzekeraar", updatedSelect.SelectedOption.Text);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting admin and target users");
                DatabaseHelper.DeleteUser("admin_user_9");
                DatabaseHelper.DeleteUser("target_user_5");

                Log.Logger.Information("=== END: TC 23.3.4 ===");
            }
        }

        [Fact(DisplayName = "TC 23.3.5 | Rol van account wordt succesvol gewijzigd naar Arts")]
        public void RoleChange_ToArts_Succeeds()
        {
            Log.Logger.Information("=== START: TC 23.3.5 | Rol van account wordt succesvol gewijzigd naar Arts ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin and target user accounts");
            DatabaseHelper.CreateUser("admin_user_10", "test_password", 2);  // Beheerder
            DatabaseHelper.CreateUser("target_user_6", "test_password", 4); // Niet-arts (bijv. patiënt)

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_10", baseUrl);

            POM.NavigateTo(baseUrl + "/Users");

            try
            {
                POM.ChangeRole("target_user_6", "Arts");

                Log.Logger.Information("Asserting that the dropdown now shows 'Arts'");
                var updatedSelect = new OpenQA.Selenium.Support.UI.SelectElement(driver.FindElements(By.CssSelector("tbody tr")).FirstOrDefault(r => r.Text.Contains("target_user_6")).FindElement(By.Name("NewRole")));
                Assert.Equal("Arts", updatedSelect.SelectedOption.Text);

                Log.Logger.Information("Asserting that success is reflected in database");
                var newRole = DatabaseHelper.GetUserRoleByUsername("target_user_6");
                Assert.Equal(3, newRole);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting admin and target users");
                DatabaseHelper.DeleteUser("admin_user_10");
                DatabaseHelper.DeleteUser("target_user_6");

                Log.Logger.Information("=== END: TC 23.3.5 ===");
            }
        }

        [Fact(DisplayName = "TC 23.3.6 | Foutmelding bij mislukte wijziging naar Arts")]
        public void RoleChange_ToArts_Fails_ShowsErrorMessage()
        {
            Log.Logger.Information("=== START: TC 23.3.6 | Foutmelding bij mislukte wijziging naar Arts ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin and target user accounts");
            DatabaseHelper.CreateUser("admin_user_11", "test_password", 2);  // Beheerder
            DatabaseHelper.CreateUser("target_user_7", "test_password", 4); // Niet-arts (bijv. patiënt)

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_11", baseUrl);

            POM.NavigateTo(baseUrl + "/Users");

            try
            {
                POM.ChangeRole("target_user_7", "Arts");

                POM.SimulateErrorTo(baseUrl + "/Users");

                Log.Logger.Information("Asserting that error message is displayed on page");
                var bodyText = driver.FindElement(By.TagName("body")).Text;
                Assert.Contains("Rolwijziging naar Arts mislukt. Probeer het later opnieuw.", bodyText);

                Log.Logger.Information("Asserting that role was NOT changed in database");
                var currentRole = DatabaseHelper.GetUserRoleByUsername("target_user_7");
                Assert.NotEqual(3, currentRole);

                Log.Logger.Information("Asserting that UI still shows the old role");
                var updatedSelect = new OpenQA.Selenium.Support.UI.SelectElement(driver.FindElements(By.CssSelector("tbody tr")).FirstOrDefault(r => r.Text.Contains("target_user_7")).FindElement(By.Name("NewRole")));
                Assert.NotEqual("Arts", updatedSelect.SelectedOption.Text);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting admin and target users");
                DatabaseHelper.DeleteUser("admin_user_11");
                DatabaseHelper.DeleteUser("target_user_7");

                Log.Logger.Information("=== END: TC 23.3.6 ===");
            }
        }

        [Fact(DisplayName = "TC 23.3.7 | Rol van account wordt succesvol gewijzigd naar Patiënt")]
        public void RoleChange_ToPatient_Succeeds()
        {
            Log.Logger.Information("=== START: TC 23.3.7 | Rol van account wordt succesvol gewijzigd naar Patiënt ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin and target user accounts");
            DatabaseHelper.CreateUser("admin_user_12", "test_password", 2);  // Beheerder
            DatabaseHelper.CreateUser("target_user_8", "test_password", 3);  // Niet-patiënt (bijv. arts)

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_12", baseUrl);

            POM.NavigateTo(baseUrl + "/Users");

            try
            {
                POM.ChangeRole("target_user_8", "Patiënt");

                Log.Logger.Information("Asserting that the dropdown now shows 'Patiënt'");
                var updatedSelect = new OpenQA.Selenium.Support.UI.SelectElement(driver.FindElements(By.CssSelector("tbody tr")).FirstOrDefault(r => r.Text.Contains("target_user_8")).FindElement(By.Name("NewRole")));
                Assert.Equal("Patiënt", updatedSelect.SelectedOption.Text);

                Log.Logger.Information("Asserting that success is reflected in database");
                var newRole = DatabaseHelper.GetUserRoleByUsername("target_user_8");
                Assert.Equal(4, newRole);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting admin and target users");
                DatabaseHelper.DeleteUser("admin_user_12");
                DatabaseHelper.DeleteUser("target_user_8");

                Log.Logger.Information("=== END: TC 23.3.7 ===");
            }
        }

        [Fact(DisplayName = "TC 23.3.8 | Foutmelding bij mislukte wijziging naar Patiënt")]
        public void RoleChange_ToPatient_Fails_ShowsErrorMessage()
        {
            Log.Logger.Information("=== START: TC 23.3.8 | Foutmelding bij mislukte wijziging naar Patiënt ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin and target user accounts");
            DatabaseHelper.CreateUser("admin_user_13", "test_password", 2);  // Beheerder
            DatabaseHelper.CreateUser("target_user_9", "test_password", 3);  // Niet-patiënt (bijv. arts)

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_13", baseUrl);

            POM.NavigateTo(baseUrl + "/Users");

            try
            {
                POM.ChangeRole("target_user_9", "Patiënt");

                POM.SimulateErrorTo(baseUrl + "/Users");

                Log.Logger.Information("Asserting that error message is displayed on page");
                var bodyText = driver.FindElement(By.TagName("body")).Text;
                Assert.Contains("Rolwijziging naar Patiënt mislukt. Probeer het later opnieuw.", bodyText);

                Log.Logger.Information("Asserting that role was NOT changed in database");
                var currentRole = DatabaseHelper.GetUserRoleByUsername("target_user_9");
                Assert.NotEqual(4, currentRole);

                Log.Logger.Information("Asserting that UI still shows the old role");
                var updatedSelect = new OpenQA.Selenium.Support.UI.SelectElement(driver.FindElements(By.CssSelector("tbody tr")).FirstOrDefault(r => r.Text.Contains("target_user_9")).FindElement(By.Name("NewRole")));
                Assert.NotEqual("Patiënt", updatedSelect.SelectedOption.Text);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting admin and target users");
                DatabaseHelper.DeleteUser("admin_user_13");
                DatabaseHelper.DeleteUser("target_user_9");

                Log.Logger.Information("=== END: TC 23.3.8 ===");
            }
        }

        [Fact(DisplayName = "TC 23.3.9 | Rol van account wordt succesvol gewijzigd naar Apotheker")]
        public void RoleChange_ToPharmacist_Succeeds()
        {
            Log.Logger.Information("=== START: TC 23.3.9 | Rol van account wordt succesvol gewijzigd naar Apotheker ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin and target user accounts");
            DatabaseHelper.CreateUser("admin_user_14", "test_password", 2);  // Beheerder
            DatabaseHelper.CreateUser("target_user_10", "test_password", 3); // Niet-apotheker (bijv. arts)

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_14", baseUrl);

            POM.NavigateTo(baseUrl + "/Users");

            try
            {
                POM.ChangeRole("target_user_10", "Apotheker");

                Log.Logger.Information("Asserting that the dropdown now shows 'Apotheker'");
                var updatedSelect = new OpenQA.Selenium.Support.UI.SelectElement(driver.FindElements(By.CssSelector("tbody tr")).FirstOrDefault(r => r.Text.Contains("target_user_10")).FindElement(By.Name("NewRole")));
                Assert.Equal("Apotheker", updatedSelect.SelectedOption.Text);

                Log.Logger.Information("Asserting that success is reflected in database");
                var newRole = DatabaseHelper.GetUserRoleByUsername("target_user_10");
                Assert.Equal(1, newRole);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting admin and target users");
                DatabaseHelper.DeleteUser("admin_user_14");
                DatabaseHelper.DeleteUser("target_user_10");

                Log.Logger.Information("=== END: TC 23.3.9 ===");
            }
        }

        [Fact(DisplayName = "TC 23.3.10 | Foutmelding bij mislukte wijziging naar Apotheker")]
        public void RoleChange_ToPharmacist_Fails_ShowsErrorMessage()
        {
            Log.Logger.Information("=== START: TC 23.3.10 | Foutmelding bij mislukte wijziging naar Apotheker ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            Log.Logger.Information("Setup: Creating admin and target user accounts");
            DatabaseHelper.CreateUser("admin_user_15", "test_password", 2);  // Beheerder
            DatabaseHelper.CreateUser("target_user_11", "test_password", 3); // Niet-apotheker (bijv. arts)

            Log.Logger.Information("Setup: Authenticating admin via cookie injection");
            AuthHelper.AuthenticateUserViaCookie(driver, "admin_user_15", baseUrl);

            POM.NavigateTo(baseUrl + "/Users");

            try
            {
                POM.ChangeRole("target_user_11", "Apotheker");

                POM.SimulateErrorTo(baseUrl + "/Users");

                Log.Logger.Information("Asserting that error message is displayed on page");
                var bodyText = driver.FindElement(By.TagName("body")).Text;
                Assert.Contains("Rolwijziging naar Apotheker mislukt. Probeer het later opnieuw.", bodyText);

                Log.Logger.Information("Asserting that role was NOT changed in database");
                var currentRole = DatabaseHelper.GetUserRoleByUsername("target_user_11");
                Assert.NotEqual(1, currentRole);

                Log.Logger.Information("Asserting that UI still shows the old role");
                var updatedSelect = new OpenQA.Selenium.Support.UI.SelectElement(driver.FindElements(By.CssSelector("tbody tr")).FirstOrDefault(r => r.Text.Contains("target_user_11")).FindElement(By.Name("NewRole")));
                Assert.NotEqual("Apotheker", updatedSelect.SelectedOption.Text);

                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during test execution!");
                throw;
            }
            finally
            {
                Log.Logger.Information("Cleanup: Deleting admin and target users");
                DatabaseHelper.DeleteUser("admin_user_15");
                DatabaseHelper.DeleteUser("target_user_11");

                Log.Logger.Information("=== END: TC 23.3.10 ===");
            }
        }


        public void Dispose()
        {
            driver.Quit();
        }
    }
}
