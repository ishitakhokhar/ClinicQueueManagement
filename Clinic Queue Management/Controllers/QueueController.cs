using Clinic_Queue_Management.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace Clinic_Queue_Management.Controllers
{
    public class QueueController : BaseController
    {
        

        public async Task<IActionResult> Index(string date)
        {

            SetAuthorizationHeader();

            if (string.IsNullOrEmpty(date))
            {
                date = DateTime.Now.ToString("yyyy-MM-dd");
            }
                
            var response = await httpClient.GetAsync($"/queue?date={date}");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Access denied or invalid role";
                return View(new List<QueueModel>());
            }

            var json = await response.Content.ReadAsStringAsync();

            var queue = JsonSerializer.Deserialize<List<QueueModel>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(queue);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            SetAuthorizationHeader();

            var data = new { status = status };

            var json = JsonSerializer.Serialize(data);

            var request = new HttpRequestMessage(new HttpMethod("PATCH"), $"/queue/{id}")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            var response = await httpClient.SendAsync(request);

            return RedirectToAction("Index");
        }
    }
}