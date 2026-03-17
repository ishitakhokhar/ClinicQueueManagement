namespace Clinic_Queue_Management.Models
{
    public class PrescriptionModel
    {
        public int id { get; set; }
        public int appointmentId { get; set; }
        public int doctorId { get; set; }

        public List<MedicineModel> medicines { get; set; }

        public string notes { get; set; }

        public DateTime createdAt { get; set; }

        public AppointmentShort appointment { get; set; }
        public DoctorInfo doctor { get; set; }
    }

    public class MedicineModel
    {
        public string name { get; set; }
        public string dosage { get; set; }
        public string duration { get; set; }
    }

    public class AppointmentShort
    {
        public DateTime appointmentDate { get; set; }
        public string timeSlot { get; set; }
    }

    public class DoctorInfo
    {
        public string name { get; set; }
    }
}