using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trendora.Core.Entities;

namespace Trendora.Core.RepositoryContracts
{
    public interface IUsersRepository
    {

        Task<ApplicationUser?> AddUser(ApplicationUser user);
        Task<ApplicationUser?>GetUserByEmailAndByPassword
            (string? email, string? password);

    }
}
