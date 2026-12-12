using Pacagroup.Ecommerce.Domain.Entities;

namespace Pacagroup.Ecommerce.Application.Interface.Persistence
{
    public interface ICategoryRepository
    {
        
        Task<IEnumerable<Category>> GetAll();

    }
}