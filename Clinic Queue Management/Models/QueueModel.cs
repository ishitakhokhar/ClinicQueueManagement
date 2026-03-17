namespace Clinic_Queue_Management.Models
{
    public class QueueModel
    {
        public int id { get; set; }
        public int tokenNumber { get; set; }
        public string status { get; set; }

        public DateTime queueDate { get; set; }

        public int appointmentId { get; set; }

        public AppointmentInfo appointment { get; set; }
    }
}