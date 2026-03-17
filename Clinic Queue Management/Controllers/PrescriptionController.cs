using Clinic_Queue_Management.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;


namespace Clinic_Queue_Management.Controllers
{
    public class PrescriptionController : BaseController
    {


        public IActionResult Add(int appointmentId)
        {
            ViewBag.AppointmentId = appointmentId;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(int appointmentId, PrescriptionModel model)
        {
            SetAuthorizationHeader();

            var json = JsonSerializer.Serialize(new
            {
                medicines = model.medicines,
                notes = model.notes
            });

            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync($"/prescriptions/{appointmentId}", content);

            return RedirectToAction("Queue", "Doctor");
        }
    }
}