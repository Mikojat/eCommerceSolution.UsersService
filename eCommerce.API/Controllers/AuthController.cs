using eCommerce.Core.DTO;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers
{
    [Route("api/[controller]")] //api/auth
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userservice;

        public AuthController(IUserService userservice)
        {
            _userservice = userservice;
        }

        [HttpPost("register")] //POST api/auth/register
        public async Task<IActionResult> Register(RegisterRequest registerRequest)
        {
            if(registerRequest == null)
            {
                return BadRequest("Invalid registration data");
            }

            AuthenticationResponce? authenticationResponce = await _userservice.Register(registerRequest);

            if (authenticationResponce == null || authenticationResponce.Success == false)
            {
                return BadRequest(authenticationResponce);
            }
            return Ok(authenticationResponce);
        }

        [HttpPost("login")]
        public async Task<IActionResult>Login(LoginRequest loginRequest)
        {
            if(loginRequest == null)
            {
                return BadRequest("Invalide login data");
            }

            AuthenticationResponce? authenticationResponse = await _userservice.Login(loginRequest);

            if(authenticationResponse == null || authenticationResponse.Success == false)
            {
                return Unauthorized(authenticationResponse);
            }

            return Ok(authenticationResponse);
        }
    }
}
