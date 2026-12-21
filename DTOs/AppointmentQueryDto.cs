

using System.ComponentModel.DataAnnotations;

namespace ClinicApp.DTOs
{

    public class AppointmentQueryDto
    {
        public int? DoctorId { get; set; }

        public int? PatientId { get; set; }

        public DateTime? ScheduledFrom { get; set; }

        public DateTime? ScheduledTo { get; set; }

        public string? Status { get; set; }


        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 5;

        public int TotalRows { get; set; }

        public int TotalPages => (int) Math.Ceiling(TotalRows / (double) PageSize);

        public bool HasNext => Page < TotalPages;

        public bool HasPrevious => Page > 1;

        public int SkipRows => (Page - 1) * PageSize;
    }
    
}