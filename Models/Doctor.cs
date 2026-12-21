using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicApp.Models;


public class Doctor
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public List<Appointment> Appointments { get; set; } = new();

    public AppUser User { get; set; } = null!;
}
