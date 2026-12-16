using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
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
    [Tags("Operaciones relacionadas con clientes")]
    [ApiVersion("3.0")]
    public class CustomerController : ControllerBase
    {

        private readonly IMediator _mediator;

        public CustomerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("Insert")]
        [EndpointSummary("Registra un cliente")]
        [ProducesResponseType(typeof(Response<bool>), StatusCodes.Status200OK)]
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
        [EndpointSummary("Actualizar un cliente")]
        [ProducesResponseType(typeof(Response<bool>), StatusCodes.Status200OK)]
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
        [EndpointSummary("Eliminar un cliente dado un ID")]
        [ProducesResponseType(typeof(Response<bool>), StatusCodes.Status200OK)]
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
        [EndpointSummary("Obtiene un cliente")]
        [ProducesResponseType(typeof(Response<bool>), StatusCodes.Status200OK)]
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
        [EndpointSummary("Obtiene todos los clientes")]
       [ProducesResponseType(typeof(Response<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _mediator.Send(new GetAllCustomerQuery());

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }


        [HttpGet("GetAllWithPagination")]
        [EndpointSummary("Obtiene todos los clientes de forma paginada")]
        [ProducesResponseType(typeof(ResponsePagination<IEnumerable<CustomerDTO>>), StatusCodes.Status200OK)]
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