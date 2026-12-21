using System;

namespace ClinicApp.DTOs;

public class AccountTokenDto
{
    public string Token { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }
}
