using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;
using MMA.tests.Utils;

namespace MMA.tests
{
    public class ACX_Y : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly string baseUrl = "https://localhost:44382";

        public ACX_Y()
        {
            // Arrange
            var options = new ChromeOptions();
            driver = new ChromeDriver(options);

            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        [Fact(DisplayName = "TC X.Y.Z | Dit is een test template")]
        public void LoginPage_IsAccessible()
        {

        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}