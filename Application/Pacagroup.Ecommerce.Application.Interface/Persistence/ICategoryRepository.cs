using Pacagroup.Ecommerce.Domain.Entity;

namespace Pacagroup.Ecommerce.Application.Interface.Persistence
{
    public interface ICategoryRepository
    {
        
        Task<IEnumerable<Category>> GetAll();

    }
}