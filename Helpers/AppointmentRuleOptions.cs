using System;

namespace ClinicApp.Helpers;

public class AppointmentRuleOptions
{
    public const string SectionName = "AppointmentRuleOptions";

    public int MaxAdvanceDays { get; set; }

    public DateTime MaxAdvanceDate => DateTime.Now.AddDays(MaxAdvanceDays);
}
