using AutoMapper;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface;
using Pacagroup.Ecommerce.Domain.Interface;
using Pacagroup.Ecommerce.Transversal.Common;

namespace Pacagroup.Ecommerce.Application.Main
{
    public class CategoryApplication : ICategoryApplication
    {   

        private readonly ICategoryDomain _categoryDomain;
        private readonly IMapper _mapper;

        public CategoryApplication(ICategoryDomain categoryDomain, IMapper mapper)
        {
            _categoryDomain = categoryDomain;
            _mapper = mapper;
        }


        public async Task<Response<IEnumerable<CategoryDTO>>> GetAll()
        {
            
            var response = new Response<IEnumerable<CategoryDTO>>();

            try
            {

                var categories = await _categoryDomain.GetAll();
                response.Data = _mapper.Map<IEnumerable<CategoryDTO>>(categories);

                if (response.Data != null)
                {
                    response.IsSuccess = true;
                    response.Message = "Consulta Exitosa!!!";
                }

            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }

            return response;

        }
    }
}