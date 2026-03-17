namespace Clinic_Queue_Management.Models
{
    public class AppointmentModel
    {
        public int id { get; set; }
        public DateTime appointmentDate { get; set; }
        public string timeSlot { get; set; }
        public string status { get; set; }

        public int patientId { get; set; }
        public int clinicId { get; set; }

        public DateTime createdAt { get; set; }

        public QueueEntryModel queueEntry { get; set; }
    }

    public class QueueEntryModel
    {
        public int id { get; set; }
        public int tokenNumber { get; set; }
        public string status { get; set; }

        public DateTime queueDate { get; set; }

        public int appointmentId { get; set; }

        public AppointmentInfo appointment { get; set; }
    }

    public class AppointmentInfo
    {
        public PatientInfo patient { get; set; }
    }

    public class PatientInfo
    {
        public string name { get; set; }
        public string phone { get; set; }
    }
}