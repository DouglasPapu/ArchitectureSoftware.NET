using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.UsesCases;
using Pacagroup.Ecommerce.Transversal.Common;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.RateLimiting;

namespace Pacagroup.Ecommerce.Service.WebApi.Controllers.v2
{
    [Authorize] 
    [EnableRateLimiting("fixedWindow")]   
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [SwaggerTag("Operaciones relacionadas con categorias")]
    [ApiVersion("2.0")]
    public class CategoryController : ControllerBase
    {

        private readonly ICategoryApplication _categoryApplication;

        public CategoryController(ICategoryApplication categoryApplication)
        {
            _categoryApplication = categoryApplication;
        }

        [HttpGet("GetAll")]
        [SwaggerOperation(
            Summary = "Obtiene todas las categorias",
            Description = "Retorna un objeto generico con el resultado de la operación",
            OperationId = "GetAll",
            Tags = new string[] { "GetAll" }
        )]
        [SwaggerResponse(200, "Categorias encontradas", typeof(Response<IEnumerable<CategoryDTO>>))]
        [SwaggerResponse(404, "No encontró categorías", typeof(Response<IEnumerable<CategoryDTO>>))]
        public async Task<IActionResult> GetAllAsync()
        {
            var response = await _categoryApplication.GetAll();

            if(response.IsSuccess) return Ok(response);

            return BadRequest(response.Message);
        }

    }
}