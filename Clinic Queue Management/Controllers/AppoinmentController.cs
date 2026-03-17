using Clinic_Queue_Management.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace Clinic_Queue_Management.Controllers
{
    public class AppointmentController : BaseController
    {
        
        public IActionResult Book()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Book(AppointmentModel model)
        {
            SetAuthorizationHeader();

            var selectedDate = model.appointmentDate == default
                ? DateTime.Now
                : model.appointmentDate;

            var requestData = new
            {
                appointmentDate = selectedDate.ToString("yyyy-MM-dd"),
                timeSlot = model.timeSlot
            };

            var json = JsonSerializer.Serialize(requestData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync("/appointments", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                ViewBag.Error = "Time slot already booked or invalid date";
                return View();
            }

            return RedirectToAction("MyAppointments");
        }

        public async Task<IActionResult> MyAppointments()
        {
            SetAuthorizationHeader();

            var response = await httpClient.GetAsync("/appointments/my");

            var json = await response.Content.ReadAsStringAsync();

            var appointments = JsonSerializer.Deserialize<List<AppointmentModel>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(appointments);
        }

        public async Task<IActionResult> Details(int id)
        {
            SetAuthorizationHeader();

            var response = await httpClient.GetAsync($"/appointments/{id}");

            var json = await response.Content.ReadAsStringAsync();

            var appointment = JsonSerializer.Deserialize<AppointmentModel>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(appointment);
        }
    }
}