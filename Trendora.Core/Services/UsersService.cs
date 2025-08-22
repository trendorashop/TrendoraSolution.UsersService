using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trendora.Core.DTO;
using Trendora.Core.Entities;
using Trendora.Core.RepositoryContracts;
using Trendora.Core.ServiceContract;

namespace Trendora.Core.Services
{
    public class UsersService : IUsersService
    {
        private readonly IUsersRepository _usersRepository;

        private readonly IMapper _mapper;

        public UsersService(IUsersRepository usersRepository, IMapper mapper)
        {
                _usersRepository = usersRepository;
                _mapper = mapper;
        }
        public async Task<AuthenticationResponse?> Login(LoginRequest loginRequest)
        {
            ApplicationUser? user =  await _usersRepository.GetUserByEmailAndByPassword(loginRequest.Email, 
                loginRequest.Password);
            if (user == null)
            {
                return null;
            }

            //return new AuthenticationResponse(user.UserID,user.Email,
            // user.PersonName, user.Gender, "token", Success:true);

            return _mapper.Map<AuthenticationResponse>(user) with
            { Success = true, Token = "token" };

        }

        public async Task<AuthenticationResponse?> Register(RegisterRequest registerRequest)
        {
            //Create a new ApplicationUser object from Registration
            ApplicationUser user = _mapper.Map<ApplicationUser>(registerRequest);

            ApplicationUser? registerUser = await _usersRepository.AddUser(user);
            if (registerUser == null)
            {
                return null;
            }
            //return new AuthenticationResponse(
            //    registerUser.UserID,
            //    registerUser.Email,
            //    registerUser.PersonName,
            //    registerUser.Gender,
            //    "token",
            //    Success: true
            //    );

            return _mapper.Map<AuthenticationResponse>(registerUser) with
            { Success = true, Token = "token" };

        }
    }
}
