using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trendora.Core.DTO;
using Trendora.Core.Entities;
using Trendora.Core.RepositoryContracts;
using Trendora.Infrastructure.DbContext;

namespace Trendora.Infrastructure.Repository
{
    internal class UserRepository : IUsersRepository
    {
        private readonly DapperDbContext _dbContext;

        public UserRepository(DapperDbContext dbContext)
        {
            _dbContext = dbContext; 
        }
        public async Task<ApplicationUser?> AddUser(ApplicationUser user)
        {
            user.UserID = Guid.NewGuid();

            string query = @"INSERT INTO public.""Users""(""UserID"",""Email"",""PersonName"",""Gender"",""Password"") 
                           VALUES (@UserID,@Email,@PersonName,@Gender,@Password)";
           int rowCountAffected  = await _dbContext.DbConnection.ExecuteAsync(query,user);

            if (rowCountAffected > 0)
            {
                return user;
            }
            else
            {
                return null;
            }
            
        }

        public async Task<ApplicationUser?> GetUserByEmailAndByPassword
            (string? email, string? password)
        {

            string query = "SELECT * FROM public.\"Users\" WHERE \"Email\"=@Email AND \"Password\"=@Password";

            var parameters = new { Email = email, Password = password };
            ApplicationUser? user = await
            _dbContext.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(query, parameters);

            return user;
        }


    }
}
