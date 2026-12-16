using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.UsesCases;
using Pacagroup.Ecommerce.Transversal.Common;
using Microsoft.AspNetCore.RateLimiting;

namespace Pacagroup.Ecommerce.Service.WebApi.Controllers.v2
{
    [Authorize] 
    [EnableRateLimiting("fixedWindow")]   
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Tags("Operaciones relacionadas con categorias")]
    [ApiVersion("2.0")]
    public class CategoryController : ControllerBase
    {

        private readonly ICategoryApplication _categoryApplication;

        public CategoryController(ICategoryApplication categoryApplication)
        {
            _categoryApplication = categoryApplication;
        }

        [HttpGet("GetAll")]
        [EndpointSummary("Obtiene todas las categorias")]
        [ProducesResponseType(typeof(Response<IEnumerable<CategoryDTO>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<IEnumerable<CategoryDTO>>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllAsync()
        {
            var response = await _categoryApplication.GetAll();

            if(response.IsSuccess) return Ok(response);

            return BadRequest(response.Message);
        }

    }
}