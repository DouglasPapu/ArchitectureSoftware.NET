using Dapper;
using Microsoft.AspNetCore.Identity;
using Pacagroup.Ecommerce.Domain.Entities;
using Pacagroup.Ecommerce.Persistence.Contexts;
using Pacagroup.Ecommerce.Application.Interface.Persistence;
using System.Data;

namespace Pacagroup.Ecommerce.Persistence.Repositories
{
    public class UsersRepository : IUserRepository
    {
        private readonly DapperContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UsersRepository(DapperContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<bool> CheckPasswordAsync(User user, string password)
        {
            var result = _passwordHasher.VerifyHashedPassword(user, user.passwordHash!, password);
            return await Task.FromResult(result == PasswordVerificationResult.Success);
        }

        public async Task<bool> CreateUserAsync(User user, string password)
        {
            using var connection = _context.CreateConnection();
            var query = "UsersInsert";
            var parameters = new DynamicParameters();
            parameters.Add("Id", Guid.NewGuid().ToString());
            parameters.Add("FirstName", user.firstName);
            parameters.Add("LastName", user.lastName);
            parameters.Add("Email", user.email);
            parameters.Add("UserName", user.userName);
            parameters.Add("PasswordHash", _passwordHasher.HashPassword(user, password));

            var result = await connection.ExecuteAsync(query, param: parameters, commandType: CommandType.StoredProcedure);

            return result > 0;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            using var connection = _context.CreateConnection();
            var query = "UsersGetByEmail";
            var parameters = new DynamicParameters();
            parameters.Add("Email", email);

            var user = await connection.QuerySingleOrDefaultAsync<User>(query, param: parameters, commandType: CommandType.StoredProcedure);

            return user;
        }
    }
}
