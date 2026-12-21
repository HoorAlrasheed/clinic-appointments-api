

using System.ComponentModel.DataAnnotations;
using ClinicApp.Models;
using ClinicApp.Helpers;

namespace ClinicApp.DTOs
{

    public class AppointmentCreateDto
    {
        [Range(100, int.MaxValue, ErrorMessage = "DoctorId field values is out of range (min 100)")]
        public int DoctorId { get; set; }

        [Range(1000, int.MaxValue)]
        public int PatientId { get; set; }

        [FutureDate(ErrorMessage = "Schedule date can't be a past date")]
        [BelowMaxDate]
        public DateTime ScheduledAt { get; set; }


        public Appointment ToModel()
        {
            return new Appointment
            {
                DoctorId = DoctorId,
                PatientId = PatientId,
                ScheduledAt = ScheduledAt,
            };
        }
    }
    
}