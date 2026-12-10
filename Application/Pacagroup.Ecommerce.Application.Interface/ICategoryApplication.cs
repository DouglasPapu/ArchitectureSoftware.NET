using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Transversal.Common;

namespace Pacagroup.Ecommerce.Application.Interface
{
    public interface ICategoryApplication
    {
        Task<Response<IEnumerable<CategoryDTO>>> GetAll();
    }
}