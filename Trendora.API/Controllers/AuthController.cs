using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Trendora.API.Filter;
using Trendora.Core.DTO;
using Trendora.Core.ServiceContract;

namespace Trendora.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUsersService _usersService;
        private readonly IValidator<LoginRequest> _validators;
        public AuthController(IUsersService usersService, IValidator<LoginRequest> validator)
        {
            _usersService = usersService;
            _validators = validator;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest
            registerRequest)
        {
            //Check for invalid registerRequest
            if (registerRequest == null)
            {
                return BadRequest("Invalid registration data");
            }
            //Call the UsersService to handle registration
            AuthenticationResponse?
                 authenticationResponse = await _usersService.Register(registerRequest);
            if (authenticationResponse == null ||
                authenticationResponse.Success == false)
            {
                return BadRequest(authenticationResponse);

            }
            return Ok(authenticationResponse);
        }

        [HttpPost("login")]
        [ServiceFilter(typeof(ValidationFilter<LoginRequest>))]
        public async Task<IActionResult> Login(LoginRequest loginRequest)
        {
            var authenticationResponse = await _usersService.Login(loginRequest);
            if (authenticationResponse == null || authenticationResponse.Success == false)
            {
                return Unauthorized(authenticationResponse);
            }

            return Ok(authenticationResponse);
        }
    }
}
