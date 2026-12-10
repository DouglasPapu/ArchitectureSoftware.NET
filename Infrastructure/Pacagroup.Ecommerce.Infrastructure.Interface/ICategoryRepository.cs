using Pacagroup.Ecommerce.Domain.Entity;

namespace Pacagroup.Ecommerce.Infrastructure.Interface
{
    public interface ICategoryRepository
    {
        
        Task<IEnumerable<Category>> GetAll();

    }
}