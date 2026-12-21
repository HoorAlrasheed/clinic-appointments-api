using System.Security.Claims;
using ClinicApp.DTOs;
using ClinicApp.Helpers;
using ClinicApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly AccountService service;

        public AccountsController(AccountService service)
        {
            this.service = service;
        }


        [HttpPost("Login")]
        [ProducesResponseType<AccountTokenDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Login(AccountLoginDto fromReq)
        {
            AccountTokenDto dto;
            try {
                dto = await service.LoginAsync(fromReq);
            } catch(Exception ex)
            {
                return NotFound(ex.Message);
            }

            return Ok(dto);
        }


        [HttpPost("Create")]
        [ProducesResponseType<AccountReadDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "APP_ADMIN")]
        public async Task<ActionResult> Create(AccountCreateDto fromReq)
        {
            AccountReadDto dto;
            try {
                dto = await service.CreateAsync(fromReq);
            } catch(Exception ex)
            {
                ModelState.AddModelError(nameof(dto.Email), ex.Message);
                return ValidationProblem(ModelState);
            }
            
            return Created($"/accounts/{dto.Id}", dto);
        }


        [HttpDelete("{id:guid}")]
        [ProducesResponseType<AccountReadDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "APP_ADMIN")]
        public async Task<ActionResult> Delete(string id)
        {
            AccountReadDto dto;
            try {
                dto = await service.DeleteAsync(id);
            } catch(Exception ex)
            {
                return NotFound(ex.Message);
            }
            
            return Ok(dto);
        }


        [HttpGet("{id:guid}/photo")]
        [Authorize]
        public async Task<IActionResult> GetPhoto(Guid id, CancellationToken cancellationToken)
        {
            if (!CanManagePhoto(id)) return StatusCode(StatusCodes.Status403Forbidden);

            var photo = await service.GetPhotoAsync(id.ToString(), cancellationToken);
            if (photo is null) return NotFound();

            Response.Headers.CacheControl = "private, no-store";
            Response.Headers.XContentTypeOptions = "nosniff";
            return File(photo.Value.Content, photo.Value.ContentType);
        }

        [HttpPut("{id:guid}/photo")]
        [Authorize]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(ProfilePhotoStorage.MaxRequestBytes)]
        public async Task<IActionResult> ReplacePhoto()
        {
            var id = Guid.Parse((string)RouteData.Values["id"]!);
            if (!CanManagePhoto(id)) return StatusCode(StatusCodes.Status403Forbidden);

            if (!Request.HasFormContentType) return StatusCode(StatusCodes.Status415UnsupportedMediaType);

            var cancellationToken = HttpContext.RequestAborted;
            IFormCollection form;
            try
            {
                form = await Request.ReadFormAsync(cancellationToken);
            }
            catch (InvalidDataException)
            {
                return BadRequest("Invalid multipart upload.");
            }
            catch (BadHttpRequestException ex) when (ex.StatusCode == StatusCodes.Status413PayloadTooLarge)
            {
                return StatusCode(StatusCodes.Status413PayloadTooLarge, "Upload exceeds the 2 MiB file limit.");
            }

            if (form.Count != 0 || form.Files.Count != 1 || form.Files[0].Name != "photo" || form.Files[0].Length == 0)
                return BadRequest("Provide one non-empty file in the photo field.");

            var file = form.Files[0];
            if (file.Length > ProfilePhotoStorage.MaxFileBytes)
                return StatusCode(StatusCodes.Status413PayloadTooLarge, "Upload exceeds the 2 MiB file limit.");

            var result = await service.ReplacePhotoAsync(id.ToString(), file, cancellationToken);
            return result switch
            {
                AccountService.PhotoUpdateResult.InvalidImage =>
                    BadRequest($"Provide a valid JPEG or PNG image up to {ProfilePhotoStorage.MaxImageMegapixels} megapixels."),
                AccountService.PhotoUpdateResult.AccountNotFound => NotFound(),
                _ => NoContent()
            };
        }

        [HttpDelete("{id:guid}/photo")]
        [Authorize]
        public async Task<IActionResult> RemovePhoto(Guid id, CancellationToken cancellationToken)
        {
            if (!CanManagePhoto(id)) return StatusCode(StatusCodes.Status403Forbidden);

            return await service.RemovePhotoAsync(id.ToString(), cancellationToken) ? NoContent() : NotFound();
        }

        private bool CanManagePhoto(Guid id) =>
            User.IsInRole(nameof(AppRoles.APP_ADMIN)) || User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString();
    }
}
