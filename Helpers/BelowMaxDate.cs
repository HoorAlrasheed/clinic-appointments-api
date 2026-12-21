using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace ClinicApp.Helpers;

public class BelowMaxDate : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is not DateTime dateValue)
            return ValidationResult.Success;

        var options = context.GetService<IOptionsMonitor<AppointmentRuleOptions>>();

        if (options is null)
            throw new InvalidOperationException("Appointment rule options are missing");

        var rules = options.CurrentValue;

        if (dateValue > rules.MaxAdvanceDate)
            return new ValidationResult($"Schedule date can't be after date {rules.MaxAdvanceDate}");


        return ValidationResult.Success;
    }
}
