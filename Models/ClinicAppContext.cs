using System;
using ClinicApp.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.Models;

public class ClinicAppContext : IdentityDbContext<AppUser>
{
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<Doctor> Doctors { get; set; }


    public ClinicAppContext(DbContextOptions<ClinicAppContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Appointment>()
                    .Property(a => a.Status)
                    .HasDefaultValue(AppointmentStatuses.Scheduled.ToString());
        

        modelBuilder.Entity<Appointment>()
                    .HasOne(a => a.Doctor)
                    .WithMany(d => d.Appointments)
                    .OnDelete(DeleteBehavior.Restrict);
        

        modelBuilder.Entity<Doctor>()
                    .HasData([
                       new Doctor { Id = 101, Name = "Wael"}, 
                       new Doctor { Id = 102, Name = "Fahad"},
                       new Doctor { Id = 103, Name = "Sarah"},
                    ]);

        modelBuilder.Entity<IdentityRole>()
                    .HasData([
                       new IdentityRole {
                           Id = "9b976cc8-48ec-4c54-bcc0-f2c6dd6714ba",
                           Name = AppRoles.APP_ADMIN.ToString(),
                           NormalizedName = AppRoles.APP_ADMIN.ToString(),
                           ConcurrencyStamp = "9b976cc8-48ec-4c54-bcc0-f2c6dd6714ba"
                       },
                       new IdentityRole {
                           Id = "a49542f0-4bb8-4924-9930-d7e5562e480d",
                           Name = AppRoles.DOCTOR.ToString(),
                           NormalizedName = AppRoles.DOCTOR.ToString(),
                           ConcurrencyStamp = "a49542f0-4bb8-4924-9930-d7e5562e480d"
                       },
                       new IdentityRole {
                           Id = "c11924d4-7f52-4a8b-9bd3-5c64df387e6c",
                           Name = AppRoles.FRONT_OFFICE.ToString(),
                           NormalizedName = AppRoles.FRONT_OFFICE.ToString(),
                           ConcurrencyStamp = "c11924d4-7f52-4a8b-9bd3-5c64df387e6c"
                       },
                    ]);
    }
}
