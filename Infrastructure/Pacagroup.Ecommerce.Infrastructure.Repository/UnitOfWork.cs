using Pacagroup.Ecommerce.Infrastructure.Interface;

namespace Pacagroup.Ecommerce.Infrastructure.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        public ICustomerRepository Customers { get; }

        public UnitOfWork(ICustomerRepository customers)
        {
            this.Customers = customers;
        }

        public void Dispose()
        {
            //Garbage Collector
            System.GC.SuppressFinalize(this);
        }
    }
}