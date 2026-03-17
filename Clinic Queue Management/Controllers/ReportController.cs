using Clinic_Queue_Management.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;


namespace Clinic_Queue_Management.Controllers
{
    public class ReportController : BaseController
    {


        public IActionResult Add(int appointmentId)
        {
            ViewBag.AppointmentId = appointmentId;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(int appointmentId, ReportModel model)
        {
            SetAuthorizationHeader();

            var json = JsonSerializer.Serialize(new
            {
                diagnosis = model.diagnosis,
                testRecommended = model.testRecommended,
                remarks = model.remarks
            });

            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync($"/reports/{appointmentId}", content);

            return RedirectToAction("Queue", "Doctor");
        }
    }
}