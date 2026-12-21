using System;
using System.ComponentModel.DataAnnotations;
using ClinicApp.Helpers;

namespace ClinicApp.DTOs;

public class AccountCreateDto
{
    [EmailAddress]
    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    [Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    [EnumDataType(typeof(AppRoles))]
    public string Role { get; set; } = null!;

    public int? DoctorId { get; set; }

}
