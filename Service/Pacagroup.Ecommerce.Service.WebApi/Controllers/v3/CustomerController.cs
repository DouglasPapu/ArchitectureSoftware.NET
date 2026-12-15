using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Swashbuckle.AspNetCore.Annotations;
using MediatR;
using Pacagroup.Ecommerce.Application.UseCases.Customers.Commands.CreateCustomerCommand;
using Pacagroup.Ecommerce.Transversal.Common;
using Pacagroup.Ecommerce.Application.UseCases.Customers.Commands.UpdateCustomerCommand;
using Pacagroup.Ecommerce.Application.UseCases.Customers.Queries.GetCustomerQuery;
using Pacagroup.Ecommerce.Application.UseCases.Customers.Commands.DeleteCustomerCommand;
using Pacagroup.Ecommerce.Application.UseCases.Customers.Queries.GetAllCustomerQuery;
using Pacagroup.Ecommerce.Application.UseCases.Customers.Queries.GetAllWithPaginationCustomerQuery;
using Pacagroup.Ecommerce.Application.DTO;

namespace Pacagroup.Ecommerce.Service.WebApi.Controllers.v3
{
    [Authorize]
    [EnableRateLimiting("fixedWindow")]      
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [SwaggerTag("Operaciones relacionadas con clientes")]
    [ApiVersion("3.0")]
    public class CustomerController : ControllerBase
    {

        private readonly IMediator _mediator;

        public CustomerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("Insert")]
        [SwaggerOperation(
            Summary = "Registra un cliente",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Cliente registrado", typeof(Response<bool>))]
        public async Task<IActionResult> Insert([FromBody] CreateCustomerCommand command)
        {
            if(command == null)
            return BadRequest();

            var response = await _mediator.Send(command);

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }

        [HttpPut("Update/{customerId}")]
        [SwaggerOperation(
            Summary = "Actualizar un cliente",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Cliente actualizado", typeof(Response<bool>))]
        public async Task<IActionResult> Update([FromRoute] string customerId, [FromBody] UpdateCustomerCommand command)
        {

            var customerDTO = await _mediator.Send(new GetCustomerQuery() { CustomerId =  customerId } );

            if(customerDTO.Data == null)
                return BadRequest();

            if(command is null)
                return BadRequest();

            if(!customerId.Equals(customerDTO.Data.CustomerId))
                 return BadRequest();

            var response = await _mediator.Send(command);

            if(response.IsSuccess)
                return Ok(response);

            else 
                return BadRequest(response.Message);
        }


        [HttpDelete("Delete/{customerId}")]
        [SwaggerOperation(
            Summary = "Eliminar un cliente dado un ID",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Cliente eliminado", typeof(Response<bool>))]
        public async Task<IActionResult> Delete([FromRoute] string customerId)
        {
            if(String.IsNullOrEmpty(customerId))
                return BadRequest();

            var response = await _mediator.Send( new DeleteCustomerCommand() { CustomerId = customerId } );

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }


        [HttpGet("Get/{customerId}")]
        [SwaggerOperation(
            Summary = "Obtiene un cliente",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Cliente encontrado", typeof(Response<bool>))]
        public async Task<IActionResult> Get([FromRoute] string customerId)
        {
            if(String.IsNullOrEmpty(customerId))
                return BadRequest();

            var response = await _mediator.Send(new GetCustomerQuery(){ CustomerId = customerId  } );

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }

        [HttpGet("GetAll")]
        [SwaggerOperation(
            Summary = "Obtiene todos los clientes",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Clientes encontrados", typeof(Response<bool>))]
        public async Task<IActionResult> GetAll()
        {
            var response = await _mediator.Send(new GetAllCustomerQuery());

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }


        [HttpGet("GetAllWithPagination")]
        [SwaggerOperation(
            Summary = "Obtiene todos los clientes de forma paginada",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Clientes encontrados", typeof(ResponsePagination<IEnumerable<CustomerDTO>>))]
        public async Task<IActionResult> GetAllWithPagination([FromQuery] int pageNumber, int pageSize)
        {
            var response = await _mediator.Send(new GetAllWithPaginationCustomerQuery() { PageNumber = pageNumber, PageSize = pageSize } );

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }

    }
}