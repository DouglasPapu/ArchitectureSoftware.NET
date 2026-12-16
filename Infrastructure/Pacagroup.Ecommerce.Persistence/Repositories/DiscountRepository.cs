using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Pacagroup.Ecommerce.Application.Interface.Persistence;
using Pacagroup.Ecommerce.Domain.Entities;
using Pacagroup.Ecommerce.Persistence.Contexts;
using Pacagroup.Ecommerce.Persistence.Mocks;

namespace Pacagroup.Ecommerce.Persistence.Repositories
{
    public class DiscountRepository : IDiscountRepository
    {

        protected readonly ApplicationDbContext _applicationDbContext;

        public DiscountRepository(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }


        #region Métodos Asíncronos

        public async Task<bool> InsertAsync(Discount entity)
        {
             await _applicationDbContext.AddAsync(entity);
             return true;
        }

        public async Task<bool> UpdateAsync(Discount discount)
        {        
            var entity = await _applicationDbContext.Set<Discount>().AsNoTracking().SingleOrDefaultAsync(x => x.Id.Equals(discount.Id));
            if(entity is null) return false;

            entity.Name = discount.Name;
            entity.Description = discount.Description;
            entity.Percent = discount.Percent;
            entity.Status = discount.Status;

             _applicationDbContext.Update(entity);
             return true;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var entity = await _applicationDbContext.Set<Discount>().AsNoTracking().SingleOrDefaultAsync(x => x.Id == int.Parse(id));
            if(entity is null) return false;

            _applicationDbContext.Remove(entity);
            return true;
        }


        public async Task<List<Discount>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _applicationDbContext.Set<Discount>().AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task<Discount> GetAsync(int id, CancellationToken cancellationToken)
        {
            return await _applicationDbContext.Set<Discount>().AsNoTracking().SingleOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);
        }
        

        public async Task<int> CountAsync()
        {
             return await Task.Run(() => 1000);
        }

        public async Task<IEnumerable<Discount>> GetAllWithPaginationAsync(int pageNumber, int pageSize)
        {
           var faker = new DiscountGellAllWithPaginationAsyncBogusConfig();
           var result = await Task.Run(() => faker.Generate(1000));

           return result.Skip((pageNumber - 1) * pageSize).Take(pageSize);
        }

        public Task<Discount?> GetAsync(string customerId)
        {
            throw new NotImplementedException();
        }
        
        public Task<IEnumerable<Discount>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        #endregion  Métodos Asícronos
    }
}