using Clinic_Queue_Management.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace Clinic_Queue_Management.Controllers
{
    public class AdminController : BaseController
    {
        public async Task<IActionResult> Clinic()
        {
            SetAuthorizationHeader();

            var response = await httpClient.GetAsync("/admin/clinic");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Failed to load clinic data";
                return View();
            }

            var json = await response.Content.ReadAsStringAsync();

            var clinic = JsonSerializer.Deserialize<ClinicModel>(json,new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(clinic);
        }

        public async Task<IActionResult> Users()
        {
            SetAuthorizationHeader();

            var response = await httpClient.GetAsync("/admin/users");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Failed to load clinic data";
                return View();
            }

            var json = await response.Content.ReadAsStringAsync();

            var users = JsonSerializer.Deserialize<List<AdminUserModel>>(json,new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(users);
        }

        public IActionResult CreateUser()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateUser(AdminUserModel model)
        {
            SetAuthorizationHeader();


            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync("/admin/users", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Email already exists";
            }

            var usersResponse = await httpClient.GetAsync("/admin/users");
            var usersJson = await usersResponse.Content.ReadAsStringAsync();

            var users = JsonSerializer.Deserialize<List<AdminUserModel>>(usersJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View("Users", users);
        }
    }
}


        