using System.ComponentModel.DataAnnotations;
using ClinicApp.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.Models
{

    [Index(nameof(Status))]
    [Index(nameof(ScheduledAt))]
    public class Appointment
    {
        public int Id { get; set; }

        public int DoctorId { get; set; }

        public int PatientId { get; set; }

        public DateTime ScheduledAt { get; set; }

        public string Status { get; set; } = "Scheduled";


        public Doctor Doctor { get; set; }  = null!;


        public AppointmentReadDto ToReadDto()
        {
            return new AppointmentReadDto
            {
                Id = Id,
                DoctorId = DoctorId,
                DoctorName = Doctor.Name,
                PatientId = PatientId,
                ScheduledAt = ScheduledAt,
                Status = Status,
            };
        }
    }
    
}