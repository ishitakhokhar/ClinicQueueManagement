namespace Clinic_Queue_Management.Models
{
    public class ReportModel
    {
        public int id { get; set; }

        public string diagnosis { get; set; }
        public string testRecommended { get; set; }
        public string remarks { get; set; }

        public int appointmentId { get; set; }
        public int doctorId { get; set; }

        public DateTime createdAt { get; set; }

        public DoctorInfo doctor { get; set; }
        public AppointmentShort appointment { get; set; }
    }
}