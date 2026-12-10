using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Pacagroup.Ecommerce.Application.Interface;

namespace Pacagroup.Ecommerce.Service.WebApi.Controllers.v2
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("2.0")]
    public class CategoryController : ControllerBase
    {

        private readonly ICategoryApplication _categoryApplication;

        public CategoryController(ICategoryApplication categoryApplication)
        {
            _categoryApplication = categoryApplication;
        }

        public async Task<IActionResult> GetAllAsync()
        {
            var response = await _categoryApplication.GetAll();

            if(response.IsSuccess) return Ok(response);

            return BadRequest(response.Message);
        }

    }
}