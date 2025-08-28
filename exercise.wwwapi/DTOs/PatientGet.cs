using exercise.wwwapi.DTOs;
using exercise.wwwapi.Models;

namespace exercise.wwwapi.DTOs
{
    public class PatientGet
    {
        public string FullName { get; set; }
        public ICollection<PatientAppointmentGet> Appointments { get; set; } = new List<PatientAppointmentGet>();
    }
}
