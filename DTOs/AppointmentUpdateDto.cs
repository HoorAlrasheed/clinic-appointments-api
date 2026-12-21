

using System.ComponentModel.DataAnnotations;
using ClinicApp.Helpers;

namespace ClinicApp.DTOs
{

    public class AppointmentUpdateDto
    {
        [FutureDate(ErrorMessage = "Schedule date can't be a past date")]
        [BelowMaxDate]
        public DateTime? ScheduledAt { get; set; }

        [EnumDataType(typeof(AppointmentStatuses), ErrorMessage = "Value must be one of those (Scheduled, Completed, Cancelled, NoShow)")]
        // [RegularExpression("Scheduled|Completed|Cancelled|NoShow")]
        public string? Status { get; set; }
    }
    
}