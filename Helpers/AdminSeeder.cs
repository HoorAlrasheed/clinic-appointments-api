using System;
using ClinicApp.Models;
using Microsoft.AspNetCore.Identity;

namespace ClinicApp.Helpers;

public class AdminSeeder
{
    public static async Task SeedAdminUserAsync(WebApplication app)
    {
        var scope = app.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        var adminEmail = app.Configuration["SeedAdmin:Email"]!;
        var adminPassword = app.Configuration["SeedAdmin:Password"]!;

        var user = await userManager.FindByEmailAsync(adminEmail);

        if (user is not null) return;

        user = new AppUser
        {
            Email = adminEmail,
            UserName = adminEmail
        };

        var result = await userManager.CreateAsync(user, adminPassword);

        if (!result.Succeeded)
        {
            throw new Exception("Failed to seed admin user!!");
        }

        result = await userManager.AddToRoleAsync(user, AppRoles.APP_ADMIN.ToString());

        if (!result.Succeeded)
        {
            throw new Exception("Failed to assign admin role!!");
        }
    }
}
