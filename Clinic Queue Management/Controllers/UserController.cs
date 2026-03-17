using Microsoft.AspNetCore.Mvc;

namespace Clinic_Queue_Management.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}