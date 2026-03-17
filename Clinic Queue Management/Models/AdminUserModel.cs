namespace Clinic_Queue_Management.Models
{
    public class AdminUserModel
    {
        public int id { get; set; }

        public string name { get; set; }

        public string email { get; set; }

        public string password { get; set; }

        public string role { get; set; }

        public string phone { get; set; }

        public DateTime createdAt { get; set; }
    }
}