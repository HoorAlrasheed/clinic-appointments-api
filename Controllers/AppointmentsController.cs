using ClinicApp.DTOs;
using ClinicApp.Helpers;
using ClinicApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ClinicApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppointmentService service;

        public AppointmentsController(
            AppointmentService service
        )
        {
            this.service = service;
        }
        

        [HttpGet]
        [ProducesResponseType<AppointmentListDto>(StatusCodes.Status200OK)]
        public ActionResult GetMany([FromQuery] AppointmentQueryDto query)
        {
            return Ok(service.GetMany(query));
        }


        [HttpGet("{id:int}")]
        [ProducesResponseType<AppointmentReadDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public ActionResult GetOne(int id)
        {
            var dto = service.GetOne(id);

            if (dto == null)
            {
                return NotFound();
            }

            return Ok(dto);
        }


        [HttpPost]
        [ProducesResponseType<AppointmentReadDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "APP_ADMIN,FRONT_OFFICE")]
        public ActionResult Create(AppointmentCreateDto fromReq)
        {
            var dto = service.Create(fromReq);
            return Created($"/appointments/{dto.Id}", dto);
        }


        [HttpPatch("{id:int}")]
        [ProducesResponseType<AppointmentReadDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "APP_ADMIN,FRONT_OFFICE")]
        public ActionResult Update(int id, AppointmentUpdateDto fromReq)
        {

            var dto = service.Update(id, fromReq);

            if (dto == null)
            {
                return NotFound();
            }

            return Ok(dto);
        }


    }
}
