using Pacagroup.Ecommerce.Infrastructure.Interface;

namespace Pacagroup.Ecommerce.Infrastructure.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        public ICustomerRepository Customers { get; }

        public IUserRepository Users { get; }

        public UnitOfWork(ICustomerRepository customers, IUserRepository users)
        {
            this.Customers = customers;
            this.Users = users;
        }

        public void Dispose()
        {
            //Garbage Collector
            System.GC.SuppressFinalize(this);
        }
    }
}