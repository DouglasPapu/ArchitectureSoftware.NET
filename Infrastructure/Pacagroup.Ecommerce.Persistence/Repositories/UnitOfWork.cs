using Pacagroup.Ecommerce.Application.Interface.Persistence;
using Pacagroup.Ecommerce.Persistence.Contexts;

namespace Pacagroup.Ecommerce.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly ApplicationDbContext _applicationdDBContext;

        public ICustomerRepository Customers { get; }

        public IUserRepository Users { get; }

        public ICategoryRepository Categories { get; }

        public IDiscountRepository Discounts { get; }


        public UnitOfWork(ApplicationDbContext applicationdDBContext, ICustomerRepository customers, IUserRepository users, ICategoryRepository categories, IDiscountRepository discounts)
        {
            _applicationdDBContext = applicationdDBContext;
            Customers = customers;
            Users = users;
            Categories = categories;
            Discounts = discounts;
        }

        public async Task<int> Save(CancellationToken cancellationToken)
        {
            return await _applicationdDBContext.SaveChangesAsync(cancellationToken);
        }

        public void Dispose()
        {
            //Garbage Collector
            System.GC.SuppressFinalize(this);
        }


    }
}