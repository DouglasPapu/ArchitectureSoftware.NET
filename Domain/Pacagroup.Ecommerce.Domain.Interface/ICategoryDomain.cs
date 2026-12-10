using Pacagroup.Ecommerce.Domain.Entity;

namespace Pacagroup.Ecommerce.Domain.Interface
{
    public interface ICategoryDomain
    {
        Task<IEnumerable<Category>> GetAll();
    }
}