using System;
using System.ComponentModel.DataAnnotations;

namespace ClinicApp.DTOs;

public class AccountReadDto
{
    public string Id { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string Role { get; set; } = null!;

}
