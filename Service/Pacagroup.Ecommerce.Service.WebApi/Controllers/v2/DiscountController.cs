using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.UsesCases;
using Pacagroup.Ecommerce.Transversal.Common;


namespace Pacagroup.Ecommerce.Service.WebApi.Controllers.v2
{
    [Authorize]
    [EnableRateLimiting("fixedWindow")]          
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")] //Decorador
    [Tags("Operaciones relacionadas con clientes")]
    [ApiVersion("2.0")]
    public class DiscountController : ControllerBase
    {       
        private readonly IDiscountApplication _discountApplication;

        public DiscountController(IDiscountApplication discountApplication)
        {
            _discountApplication = discountApplication;
        }


        [HttpPost("Create")]
        [EndpointSummary("Registra un descuento")]
        [ProducesResponseType(typeof(Response<bool>), StatusCodes.Status200OK)]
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
        [EndpointSummary("Actualizar un descuento")]
        [ProducesResponseType(typeof(Response<bool>), StatusCodes.Status200OK)]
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
        [EndpointSummary("Eliminar un descuento dado un ID")]
        [ProducesResponseType(typeof(Response<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _discountApplication.Delete(id);

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }


        [HttpGet("Get/{id}")]
        [EndpointSummary("Obtiene un descuento")]
        [ProducesResponseType(typeof(Response<bool>), StatusCodes.Status200OK)]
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
        [EndpointSummary("Obtiene todos los descuentos")]
        [ProducesResponseType(typeof(Response<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _discountApplication.GetAll(HttpContext.RequestAborted); //notificamos cuando se cancela la petición

            if(response.IsSuccess)
                return Ok(response);
            else 
                return BadRequest(response.Message);
        }



        [HttpGet("GetAllWithPagination")]
        [EndpointSummary("Obtiene todos los descuentos de forma paginada")]
        [ProducesResponseType(typeof(ResponsePagination<IEnumerable<DiscountDTO>>), StatusCodes.Status200OK)]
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