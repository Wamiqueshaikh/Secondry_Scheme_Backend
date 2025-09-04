using Microsoft.AspNetCore.Mvc;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WindowActiveDirectory : ControllerBase
    {
        private readonly ActiveDirectoryService _activeDirectoryService;

        // Inject ActiveDirectoryService into the controller through the constructor
        public WindowActiveDirectory(ActiveDirectoryService activeDirectoryService)
        {
            _activeDirectoryService = activeDirectoryService;
        }

        [HttpPost("validate")]
        public IActionResult ValidateUser([FromBody] UserCredentials credentials)
        {
            if (credentials == null || string.IsNullOrEmpty(credentials.Username) || string.IsNullOrEmpty(credentials.Password))
            {
                return BadRequest(new { message = "Username or password cannot be empty." });
            }

            var isValid = _activeDirectoryService.ValidateUser(credentials.Username, credentials.Password);

            if (isValid)
            {
                return Ok(new { message = "Authentication successful." });
            }
            else
            {
                return Unauthorized(new { message = "Invalid username or password." });
            }
        }
    }


    public class UserCredentials
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

}
