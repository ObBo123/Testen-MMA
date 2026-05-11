using OpenQA.Selenium;

namespace MMA.tests.Utils
{
    internal class POM {
        private readonly IWebDriver _driver;

        public POM(IWebDriver driver)
        {
            _driver = driver;
        }

        public void DeleteCookies()
        {
            Log.Logger.Information("Setup: Deleting all cookies");
            _driver.Manage().Cookies.DeleteAllCookies();
        }

        public void NavigateTo(string url)
        {
            Log.Logger.Debug("Navigatin to: " + url);
            _driver.Navigate().GoToUrl(url);
        }

        public void SimulateErrorTo(string url)
        {
            Log.Logger.Debug("Simulating error by navigatin to: " + url + "/error");
            _driver.Navigate().GoToUrl(url + "/error");
        }

        public void ClickButton(string name, string id)
        {
            Log.Logger.Information("Clicking button '" + name + "'");
            _driver.FindElement(By.Id(id)).Click();
        }

        public void ClickCSS(string name, string selector)
        {
            Log.Logger.Information("Clicking button '" + name + "'");
            _driver.FindElement(By.CssSelector(selector)).Click();
        }

        public void ClickName(string name, string Name)
        {
            Log.Logger.Information("Clicking button '" + name + "'");
            _driver.FindElement(By.Name(Name)).Click();
        }

        public void Login(string username = null, string password = null)
        {
            Log.Logger.Information("Executing login with test credentials");

            Log.Logger.Debug("Entering username: " + username);
            _driver.FindElement(By.Id("Username")).SendKeys(username);

            Log.Logger.Debug("Entering password: " + password);
            _driver.FindElement(By.Id("Password")).SendKeys(password);

            Log.Logger.Information("Clicking button 'Login'");
            _driver.FindElement(By.Name("btn-login")).Click();
        }

        public void AddMedication(string name, string? dosage, string intake)
        {
            Log.Logger.Debug("Adding medication '" + name + " " + dosage + " " + intake +"' to prescription");
            _driver.FindElement(By.Id("SelectedMedicineId")).SendKeys(name);
            _driver.FindElement(By.Id("Quantity")).SendKeys(dosage);
            _driver.FindElement(By.Id("intake-time")).SendKeys(intake);
        }

        public void ChangeRole(string target, string role)
        {
            Log.Logger.Information("Locating row for target user: " + target);
            var targetRow = _driver.FindElements(By.CssSelector("tbody tr")).FirstOrDefault(r => r.Text.Contains(target));
            Assert.NotNull(targetRow);

            Log.Logger.Information("Selecting new role '" + role + "' from dropdown");
            var roleSelect = targetRow.FindElement(By.Name("NewRole"));
            var selectElement = new OpenQA.Selenium.Support.UI.SelectElement(roleSelect);
            selectElement.SelectByText(role);

            ClickCSS("Change", "button.btn-primary");
        }
    }
}
