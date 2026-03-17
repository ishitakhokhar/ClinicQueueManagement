namespace Clinic_Queue_Management.Models
{
    public class PrescriptionMedicineModel
    {

        public int id { get; set; }

        public int prescriptionId { get; set; }

        public string medicineName { get; set; }

        public string dosage { get; set; }

        public string duration { get; set; }



    }
}
