using System.Text;
using System.Text.Json;
using AutoMapper;
using Microsoft.Extensions.Caching.Distributed;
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

        private readonly IDistributedCache _distributedCache;

        public CategoryApplication(ICategoryDomain categoryDomain, IMapper mapper, IDistributedCache distributedCache)
        {
            _categoryDomain = categoryDomain;
            _mapper = mapper;
            _distributedCache = distributedCache;
        }


        public async Task<Response<IEnumerable<CategoryDTO>>> GetAll()
        {
            
            var response = new Response<IEnumerable<CategoryDTO>>();
            var cacheKey = "categoriesList";

            try
            {
                var redisCategories = await _distributedCache.GetAsync(cacheKey);

                if (redisCategories is not null)
                {
                    response.Data = JsonSerializer.Deserialize<IEnumerable<CategoryDTO>>(redisCategories);
                }
                else
                {
                    var categories = await _categoryDomain.GetAll();
                    response.Data = _mapper.Map<IEnumerable<CategoryDTO>>(categories);

                    if (response.Data is not null)
                    {
                        var serializedCategories = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(response.Data));
                        var options = new DistributedCacheEntryOptions()
                                        .SetAbsoluteExpiration(DateTime.Now.AddHours(8))
                                        .SetSlidingExpiration(TimeSpan.FromMinutes(60));

                        await _distributedCache.SetAsync(cacheKey, serializedCategories, options);
                    }
                }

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