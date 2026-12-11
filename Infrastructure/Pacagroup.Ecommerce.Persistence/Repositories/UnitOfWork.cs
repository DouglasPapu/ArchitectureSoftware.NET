using Pacagroup.Ecommerce.Application.Interface.Persistence;

namespace Pacagroup.Ecommerce.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        public ICustomerRepository Customers { get; }

        public IUserRepository Users { get; }

        public ICategoryRepository Categories { get; }

        public UnitOfWork(ICustomerRepository customers, IUserRepository users, ICategoryRepository categories)
        {
            this.Customers = customers;
            this.Users = users;
            this.Categories = categories;
        }

        public void Dispose()
        {
            //Garbage Collector
            System.GC.SuppressFinalize(this);
        }
    }
}