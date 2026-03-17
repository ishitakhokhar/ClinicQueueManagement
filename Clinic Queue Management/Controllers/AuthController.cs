using Clinic_Queue_Management.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace Clinic_Queue_Management.Controllers
{
    public class AuthController : Controller
    {
        private readonly HttpClient _httpClient;

        public AuthController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://cmsback.sampaarsh.cloud");
        }
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(UserModel model)
        {
            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("auth/login", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Invalid username or password";
                return View();
            }

            var responseJson = await response.Content.ReadAsStringAsync();

            var loginResponse = JsonSerializer.Deserialize<LoginResponse>(
                responseJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            if (loginResponse == null || string.IsNullOrEmpty(loginResponse.token))
            {
                ViewBag.Error = "Login failed";
                return View();
            }

            
            HttpContext.Session.Clear();

            
            HttpContext.Session.SetString("Token", loginResponse.token);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, loginResponse.user.name),
                new Claim(ClaimTypes.Role, loginResponse.user.role) 
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            var role = loginResponse.user.role;

            if (role == "admin")
                return RedirectToAction("Clinic", "Admin");

            if (role == "receptionist")
                return RedirectToAction("Index", "Queue");

            if (role == "doctor")
                return RedirectToAction("Queue", "Doctor");

            if (role == "patient")
                return RedirectToAction("Dashboard", "Patient");


            return RedirectToAction("Login");
        }
        public async Task<IActionResult> Logout()
        {
            
            HttpContext.Session.Clear();
            
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

    }
}
