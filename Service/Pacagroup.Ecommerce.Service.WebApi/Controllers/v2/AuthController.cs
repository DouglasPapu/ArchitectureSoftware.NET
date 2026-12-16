using Microsoft.AspNetCore.Mvc;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.UsesCases;
using Microsoft.AspNetCore.Authorization;
using Asp.Versioning;

namespace Pacagroup.Ecommerce.Services.WebApi.Controllers.v2
{
    [Authorize] //a nivel de clase, todos los métodos necesitan un JWT válido.
    [Route("api/v{version:apiVersion}/[controller]")] //Decorador
    [ApiController]
    [Tags("Operaciones de Autenticación")]
    [ApiVersion("2.0")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthApplication _authApplication;

        public AuthController(IAuthApplication authApplication)
        {
            _authApplication = authApplication;
        }

        [AllowAnonymous] //permite usarlo sin token
        [HttpPost("SignUp")]
        [EndpointSummary("Registra un nuevo usuario")]
        public async Task<IActionResult> SignUpAsync([FromBody] SignUpDTO SignUpDTO)
        {
            var response = await _authApplication.SignUpAsync(SignUpDTO);

            if (response.IsSuccess)
                return Ok(response);

            return BadRequest(response);
        }

        [AllowAnonymous]
        [HttpPost("SignIn")]
        [EndpointSummary("Autentica un usuario y genera token")]
        public async Task<IActionResult> SignInAsync([FromBody] SignInDTO SignInDTO)
        {
            var response = await _authApplication.SignInAsync(SignInDTO);

            if (response.IsSuccess)
                return Ok(response);

            return Unauthorized(response);
        }
    }
}
