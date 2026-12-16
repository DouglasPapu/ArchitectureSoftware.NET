using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.UsesCases;
using Pacagroup.Ecommerce.Transversal.Common;
using Swashbuckle.AspNetCore.Annotations;

namespace Pacagroup.Ecommerce.Service.WebApi.Controllers.v3
{
    [Authorize]
    [EnableRateLimiting("fixedWindow")]          
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")] //Decorador
    [SwaggerTag("Operaciones relacionadas con clientes")]
    [ApiVersion("3.0")]
    public class DiscountController : ControllerBase
    {       
        private readonly IDiscountApplication _discountApplication;

        public DiscountController(IDiscountApplication discountApplication)
        {
            _discountApplication = discountApplication;
        }


        [HttpPost("Create")]
        [SwaggerOperation(
            Summary = "Registra un descuento",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Descuento registrado", typeof(Response<bool>))]
        public async Task<IActionResult> Create([FromBody] DiscountDTO discountDTO)
        {
            if(discountDTO == null)
            return BadRequest();

            var response = await _discountApplication.Create(discountDTO);

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }

        [HttpPut("Update/{id}")]
        [SwaggerOperation(
            Summary = "Actualizar un descuento",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Descuento actualizado", typeof(Response<bool>))]
        public async Task<IActionResult> Update(int id, [FromBody] DiscountDTO discountDTO)
        {
            
            var discountDTOExists = await _discountApplication.Get(id);

            if (discountDTOExists.Data is null)
            {
                return NotFound(discountDTOExists.Message);
            }

            if(discountDTO == null)
                return BadRequest();

            var response = await _discountApplication.Update(discountDTO);

            if(response.IsSuccess)
                return Ok(response);

            else 
                return BadRequest(response.Message);
        }


        [HttpDelete("Delete/{id}")]
        [SwaggerOperation(
            Summary = "Eliminar un descuento dado un ID",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Descuento eliminado", typeof(Response<bool>))]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _discountApplication.Delete(id);

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }


        [HttpGet("Get/{id}")]
        [SwaggerOperation(
            Summary = "Obtiene un descuento",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Descuento encontrado", typeof(Response<bool>))]
        [RequestTimeout("CustomPolicy")]
        public async Task<IActionResult> Get(int id)
        {
            var response = await _discountApplication.Get(id, HttpContext.RequestAborted);

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }

        [HttpGet("GetAll")]
        [SwaggerOperation(
            Summary = "Obtiene todos los descuentos",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Descuentos encontrados", typeof(Response<bool>))]
        public async Task<IActionResult> GetAll()
        {
            var response = await _discountApplication.GetAll(HttpContext.RequestAborted); //notificamos cuando se cancela la petición

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }



        [HttpGet("GetAllWithPagination")]
        [SwaggerOperation(
            Summary = "Obtiene todos los descuentos de forma paginada",
            Description = "Retorna un objeto generico con el resultado de la operación"
        )]
        [SwaggerResponse(200, "Descuentos encontrados", typeof(ResponsePagination<IEnumerable<DiscountDTO>>))]
        public async Task<IActionResult> GetAllWithPagination([FromQuery] int pageNumber, int pageSize)
        {
            var response = await _discountApplication.GetAllWithPagination(pageNumber, pageSize);

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }

    }
}