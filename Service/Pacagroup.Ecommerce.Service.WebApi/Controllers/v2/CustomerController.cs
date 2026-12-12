using Microsoft.AspNetCore.Mvc;
using Pacagroup.Ecommerce.Application.Interface.UsesCases;
using Pacagroup.Ecommerce.Application.DTO;
using Swashbuckle.AspNetCore.Annotations;
using Pacagroup.Ecommerce.Transversal.Common;
using Microsoft.AspNetCore.Authorization;
using Asp.Versioning;
using Microsoft.AspNetCore.RateLimiting;

namespace Pacagroup.Ecommerce.Service.WebApi.Controllers.v2
{

    [Authorize]
    [EnableRateLimiting("fixedWindow")]      
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")] //Decorador
    [SwaggerTag("Operaciones relacionadas con clientes")]
    [ApiVersion("2.0")]
    public class CustomerController : ControllerBase
    {
        
        private readonly ICustomerApplication _customerApplication;

        public CustomerController(ICustomerApplication customerApplication)
        {
            this._customerApplication = customerApplication;
        }

        [HttpPost("InsertAsync")]
        [SwaggerOperation(
            Summary = "Registra un cliente",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Cliente registrado", typeof(Response<bool>))]
        public async Task<IActionResult> InsertAsync([FromBody] CustomerDTO customerDTO)
        {
            if(customerDTO == null)
            return BadRequest();

            var response = await _customerApplication.InsertAsync(customerDTO);

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }

        [HttpPut("UpdateAsync/{customerId}")]
        [SwaggerOperation(
            Summary = "Actualizar un cliente",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Cliente actualizado", typeof(Response<bool>))]
        public async Task<IActionResult> UpdateAsync([FromRoute] string customerId, [FromBody] CustomerDTO customerDTO)
        {
            if(customerDTO == null)
                return BadRequest();


            if(!customerId.Equals(customerDTO.CustomerId))
                 return BadRequest();

            var response = await _customerApplication.UpdateAsync(customerDTO);

            if(response.IsSuccess)
                return Ok(response);

            else 
                return BadRequest(response.Message);
        }


        [HttpDelete("DeleteAsync/{customerId}")]
        [SwaggerOperation(
            Summary = "Eliminar un cliente dado un ID",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Cliente eliminado", typeof(Response<bool>))]
        public async Task<IActionResult> DeleteAsync([FromRoute] string customerId)
        {
            if(String.IsNullOrEmpty(customerId))
                return BadRequest();

            var response = await _customerApplication.DeleteAsync(customerId);

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }


        [HttpGet("GetAsync/{customerId}")]
        [SwaggerOperation(
            Summary = "Obtiene un cliente",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Cliente encontrado", typeof(Response<bool>))]
        public async Task<IActionResult> GetAsync([FromRoute] string customerId)
        {
            if(String.IsNullOrEmpty(customerId))
                return BadRequest();

            var response = await _customerApplication.GetAsync(customerId);

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }

        [HttpGet("GetAllAsync")]
        [SwaggerOperation(
            Summary = "Obtiene todos los clientes",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Clientes encontrados", typeof(Response<bool>))]
        public async Task<IActionResult> GetAllAsync()
        {
            var response = await _customerApplication.GetAllAsync();

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }


        [HttpGet("GetAllWithPaginationAsync")]
        [SwaggerOperation(
            Summary = "Obtiene todos los clientes de forma paginada",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Clientes encontrados", typeof(ResponsePagination<IEnumerable<CustomerDTO>>))]
        public async Task<IActionResult> GetAllWithPaginationAsync([FromQuery] int pageNumber, int pageSize)
        {
            var response = await _customerApplication.GetAllWithPaginationAsync(pageNumber, pageSize);

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }


    }
}