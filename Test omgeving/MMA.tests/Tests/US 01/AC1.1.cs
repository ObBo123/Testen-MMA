using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using MMA.tests.Utils;

namespace MMA.tests
{
    public class AC1_1 : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public AC1_1()
        {
            // Arrange
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            driver = new ChromeDriver(options);
        }

        [Fact(DisplayName = "TC 1.1.1 | Er is een inlogpagina te zien")]
        public void LoginPage_IsAccessible()
        {
            Log.Logger.Information("=== START: TC 1.1.1 | Er is een inlogpagina te zien ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            try
            {          
                POM.NavigateTo(baseUrl + "/home");

                POM.ClickName("Inloggen", "btn-login");

                Log.Logger.Information("Asserting URL contains '/login'...");
                Assert.Contains("/login", driver.Url.ToLower());
                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occured during the execution of this test!");
                throw;
            }
            finally
            {
                Log.Logger.Information("=== END: TC 1.1.1 ===");
            }
        }

        [Fact(DisplayName = "TC 1.1.2 | Er is geen inlogpagina te zien")]
        public void LoginPage_Shows404()
        {
            Log.Logger.Information("=== START: TC 1.1.2 | Er is geen inlogpagina te zien ===");
            var POM = new POM(driver);

            POM.DeleteCookies();

            try
            {
                POM.NavigateTo(baseUrl + "/home");

                POM.ClickName("Inloggen", "btn-login");

                POM.SimulateErrorTo(baseUrl + "/login");

                Log.Logger.Information("Asserting URL contains '/404'...");
                Assert.Contains("/404", driver.Url.ToLower());
                Log.Logger.Information("Passed");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "An error occurred during the execution of this test!");
                throw;
            }
            finally
            {
                Log.Logger.Information("=== END: TC 1.1.2 ===");
            }
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}