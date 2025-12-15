using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DemoOauth.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // STEP 1: Redirect user to Google
        [HttpGet("google")]
        public IActionResult GoogleLogin()
        {
            var properties = new AuthenticationProperties
            {
                RedirectUri = "/auth/google-callback"
            };

            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        // STEP 2: Google redirects here (USER IS AUTHENTICATED NOW)
        [HttpGet("google-callback")]
        [Authorize]
        public IActionResult GoogleCallBack()
        {
            // User is authenticated here
            var token = JwtHelper.GenerateToken(User, _configuration);

            //  Redirect to MVC frontend with JWT
            return Redirect(
                $"https://localhost:7211/Account/Welcome?token={token}"
            );
        }
    }
}
