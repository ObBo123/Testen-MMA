using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using MySqlConnector;
using OpenQA.Selenium;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MMA.tests.Utils
{
    public static class AuthHelper
    {
        private static string connectionString =
            "server=localhost;port=3306;database=mma;user=root;password=password123;";

        public static string GenerateAuthCookie(MySqlConnection conn, string username)
        {
            Log.Logger.Information("Generating authentication cookie");

            Log.Logger.Debug("Executing query: SELECT UserID, UserRoleID FROM users WHERE Username = @u");
            Log.Logger.Debug("@u: " + username);
            var cmd = new MySqlCommand("SELECT UserID, UserRoleID FROM users WHERE Username = @u", conn);
            cmd.Parameters.AddWithValue("@u", username);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) throw new Exception("User not found in DB");

            var userId = reader.GetInt32("UserID");
            var roleId = reader.GetInt32("UserRoleID");

            Log.Logger.Information("Generating claims list");
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim("UserRole", roleId.ToString()),
                new Claim(ClaimTypes.Role, roleId.ToString())
            };

            Log.Logger.Information("Finalising cookie");
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authTicket = new AuthenticationTicket(
                new ClaimsPrincipal(claimsIdentity),
                CookieAuthenticationDefaults.AuthenticationScheme);

            var protector = DataProtectionProvider.Create("MMAApp")
                .CreateProtector("Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationMiddleware", "Cookies", "v2");

            var format = new TicketDataFormat(protector);
            var cookieValue = format.Protect(authTicket);

            return cookieValue;
        }

        public static void AuthenticateUserViaCookie(IWebDriver driver, string username, string baseUrl)
        {
            var POM = new POM(driver);

            Log.Logger.Information($"Authenticating user '{username}' via cookie injection");

            using (var conn = new MySqlConnection(connectionString))
            {
                Log.Logger.Information("Opening conenction");
                conn.Open();

                var cookieValue = GenerateAuthCookie(conn, username);

                POM.NavigateTo(baseUrl);

                driver.Manage().Cookies.AddCookie(new Cookie(".AspNetCore.Cookies", cookieValue));
                driver.Navigate().Refresh();

                Log.Logger.Information($"User '{username}' is now authenticated in browser session");
            }
        }

    }
}