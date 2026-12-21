using ClinicApp.Models;
using Scalar.AspNetCore;
using ClinicApp.DTOs;
using ClinicApp.Services;
using Microsoft.AspNetCore.Mvc;
using ClinicApp.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.Configure<AppointmentRuleOptions>(
    builder.Configuration.GetSection(AppointmentRuleOptions.SectionName)
);
var jwtConfig = builder.Configuration.GetSection(JwtOptions.SectionName);
builder.Services.Configure<JwtOptions>(jwtConfig);

var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ClinicAppContext>(
    options => options.UseSqlite(connStr)
);

builder.Services.AddIdentity<AppUser, IdentityRole>()
                .AddEntityFrameworkStores<ClinicAppContext>();

var jwt = jwtConfig.Get<JwtOptions>()!;
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwt.SigningKey)),
        ValidateLifetime = true,
        ValidateIssuer = false,
        ValidateAudience = false,
    };
});


// DI Container
builder.Services.AddScoped<AppointmentService>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddSingleton<ProfilePhotoStorage>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();


await AdminSeeder.SeedAdminUserAsync(app);

app.Run();

