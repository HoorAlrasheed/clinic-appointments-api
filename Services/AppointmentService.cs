using System;
using ClinicApp.DTOs;
using ClinicApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.Services;

public class AppointmentService
{
    private readonly ClinicAppContext context;

    public AppointmentService(ClinicAppContext context)
    {
        this.context = context;
    }

    public AppointmentListDto GetMany(AppointmentQueryDto query)
    {


        var initQuery = context.Appointments
                    .Include(a => a.Doctor)
                    .Where(a => query.DoctorId == null || a.DoctorId == query.DoctorId)
                    .Where(a => query.PatientId == null || a.PatientId == query.PatientId)
                    .Where(a => query.Status == null || a.Status == query.Status)
                    .Where(a => query.ScheduledFrom == null || a.ScheduledAt >= query.ScheduledFrom)
                    .Where(a => query.ScheduledTo == null || a.ScheduledAt <= query.ScheduledTo);

        query.TotalRows = initQuery.Count();

        var appointments = initQuery
                    .OrderBy(a => a.Id)
                    .Skip(query.SkipRows)
                    .Take(query.PageSize)
                    .Select(a => a.ToReadDto())
                    .ToList();

        return new AppointmentListDto
        {
            Data = appointments,
            Query = query
        };
    }

    public AppointmentReadDto? GetOne(int id)
    {
        var fromDB = context.Appointments.Include(a => a.Doctor).SingleOrDefault(a => a.Id == id);

        if (fromDB == null)
        {
            return null;
        }

        return fromDB.ToReadDto();
    }


    public AppointmentReadDto Create(AppointmentCreateDto fromReq)
    {
        var toDB = fromReq.ToModel();
        toDB.Status = "Scheduled";

        context.Appointments.Add(toDB);
        context.SaveChanges();
        context.Entry(toDB).Reference(a => a.Doctor).Load();

        return toDB.ToReadDto();
    }


    public AppointmentReadDto? Update(int id, AppointmentUpdateDto fromReq)
    {
        var fromDB = context.Appointments.Include(a => a.Doctor).SingleOrDefault(a => a.Id == id);

        if (fromDB == null)
        {
            return null;
        }

        
        fromDB.Status = fromReq.Status ?? fromDB.Status;    
        fromDB.ScheduledAt = fromReq.ScheduledAt ?? fromDB.ScheduledAt;
        context.SaveChanges();

        return fromDB.ToReadDto();
    } 
}
