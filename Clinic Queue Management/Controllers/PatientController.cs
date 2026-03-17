using Microsoft.AspNetCore.Mvc;

namespace Clinic_Queue_Management.Controllers
{
    public class PatientController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}