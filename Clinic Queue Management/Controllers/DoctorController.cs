using Clinic_Queue_Management.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace Clinic_Queue_Management.Controllers
{
    public class DoctorController : BaseController
    {
        
        public async Task<IActionResult> Queue()
        {
            SetAuthorizationHeader();

            var response = await httpClient.GetAsync("/doctor/queue");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Access denied (Doctor only)";
                return View(new List<DoctorQueueModel>());
            }

            var json = await response.Content.ReadAsStringAsync();

            var queue = JsonSerializer.Deserialize<List<DoctorQueueModel>>(json,new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(queue);
        }
        public IActionResult Add(int appointmentId)
        {
            ViewBag.AppointmentId = appointmentId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(int appointmentId, PrescriptionModel model)
        {
            SetAuthorizationHeader();

            var requestData = new
            {
                medicines = model.medicines,
                notes = model.notes
            };

            var json = JsonSerializer.Serialize(requestData);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync($"/prescriptions/{appointmentId}", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                ViewBag.Error = error;
                return View();
            }

            return RedirectToAction("Queue", "Doctor");
        }

        [HttpPost]
        public async Task<IActionResult> Add(int appointmentId, ReportModel model)
        {
            SetAuthorizationHeader();

            var requestData = new
            {
                diagnosis = model.diagnosis,
                testRecommended = model.testRecommended,
                remarks = model.remarks
            };

            var json = JsonSerializer.Serialize(requestData);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync($"/reports/{appointmentId}", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                ViewBag.Error = error;
                return View();
            }

            return RedirectToAction("Queue", "Doctor");
        }
    }
}