using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Pacagroup.Ecommerce.Application.UseCases.Users.Commands.CreateUserTokenCommand;

namespace Pacagroup.Ecommerce.Service.WebApi.Controllers.v3
{
    [Authorize] //a nivel de clase, todos los métodos necesitan un JWT válido.
    [Route("api/v{version:apiVersion}/[controller]")] //Decorador
    [ApiController]
    [Tags("Operaciones de Autenticación")]
    [ApiVersion("3.0")]
    public class AuthController : ControllerBase
    {

        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [AllowAnonymous]
        [HttpPost("Authenticate")]
        [EndpointSummary("Autentica un usuario y genera token")]
        public async Task<IActionResult> Authenticate([FromBody] CreateUserTokenCommand command)
        {
            var response = await _mediator.Send(command);

            if (response.IsSuccess)
                return Ok(response);

            return Unauthorized(response);
        }

    }
}