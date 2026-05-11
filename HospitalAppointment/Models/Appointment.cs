using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalAppointment.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public string PatientName { get; set; } = string.Empty; 

        public DateOnly Date { get; set; }

        public TimeOnly Time { get; set; }

        public int DoctorId { get; set; }
        [ForeignKey(nameof(DoctorId))]
        public  Doctor Doctors { get; set; }
    }
}
