using Pacagroup.Ecommerce.Infrastructure.Interface;

namespace Pacagroup.Ecommerce.Infrastructure.Repository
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