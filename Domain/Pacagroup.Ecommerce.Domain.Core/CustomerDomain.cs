using Pacagroup.Ecommerce.Domain.Entity;
using Pacagroup.Ecommerce.Domain.Interface;

namespace Pacagroup.Ecommerce.Domain.Core;

public class CustomerDomain : ICustomerDomain
{
    public Task<bool> DeleteAsync(string customerId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Customer>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<bool> GetAsync(string customerId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> InsertAsync(Customer customer)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateAsync(Customer customer)
    {
        throw new NotImplementedException();
    }
}
