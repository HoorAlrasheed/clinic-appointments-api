using System;

namespace ClinicApp.Helpers;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string SigningKey { get; set; } = null!;
    public int AccessTokenMinutes { get; set; }
}
