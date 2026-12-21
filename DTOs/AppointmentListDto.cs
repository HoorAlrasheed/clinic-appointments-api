using System;

namespace ClinicApp.DTOs;

public class AppointmentListDto
{
    public List<AppointmentReadDto> Data { get; set; } = new();

    public AppointmentQueryDto Query { get; set; } = null!;
}
