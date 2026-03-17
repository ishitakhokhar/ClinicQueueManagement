using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;

namespace Clinic_Queue_Management.Controllers
{
    public class BaseController : Controller
    {
        protected readonly HttpClient httpClient;
        
        public BaseController()
        {
            httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://cmsback.sampaarsh.cloud");

        }

        protected void SetAuthorizationHeader()
        {
            var token = HttpContext.Session.GetString("Token");

            httpClient.DefaultRequestHeaders.Authorization = null;

            if (!string.IsNullOrEmpty(token))
            {
                httpClient.DefaultRequestHeaders.Authorization =new AuthenticationHeaderValue("Bearer", token);
            }
        }

        protected bool IsRole(params string[] roles)
        {
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(role))
                return false;

            return roles.Contains(role);
        }

        protected bool Admin() => IsRole("Admin");
        protected bool Patient() => IsRole("Patient");
        protected bool Receptionist() => IsRole("Receptionist");
        protected bool Doctor() => IsRole("Doctor");
    }
}
