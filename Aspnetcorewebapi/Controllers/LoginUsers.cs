using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using static Aspnetcorewebapi.Controllers.LoginUsers;
using DocumentFormat.OpenXml.Spreadsheet;
using NuGet.Protocol.Plugins;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginUsers : ControllerBase
    {
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        public IConfiguration? Configuration;

        public LoginUsers(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;

        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] UserLogins UserLogins)
        {
            var role = UserLogins.Role;
            if (UserLogins == null)
            {
                return BadRequest("UserDetails is missing.");
            }
            var existingUser = await context.Users.SingleOrDefaultAsync(u => u.EmailId == UserLogins.Email);
            if (existingUser != null)
            {
                return BadRequest("Email ID already exists.");
            }
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(UserLogins.Pasword);
            var NewUserDetailsDetail = new User
            {
                Username = UserLogins.UserName,
                Password = hashedPassword,
                EmailId = UserLogins.Email
            };

            // Add the new trip details to the database and save
            await context.Users.AddAsync(NewUserDetailsDetail);
            await context.SaveChangesAsync();
            var insertedUser = await context.Users.SingleOrDefaultAsync(u => u.EmailId == UserLogins.Email);
            if (insertedUser == null)
            {
                return StatusCode(500, "User insertion failed.");
            }
            if (string.IsNullOrEmpty(UserLogins.Role))
            {
                return BadRequest("Role is required.");
            }

            // Create role mapping
            var roleMapping = new TUserRoleMapping
            {
                UserId = insertedUser.Id,  
                RoleId = Convert.ToInt32(UserLogins.Role) 
            };

            await context.TUserRoleMappings.AddAsync(roleMapping);
            await context.SaveChangesAsync();
            return Ok(new { Message = "Data Inserted Successfully",});
        }

        public class UserLogins
        {
            public string UserName { get; set; }
            public string Pasword { get; set; }
            public string Email { get; set; }
            public string Role { get; set; }
        }

        [HttpGet("RoleData")]
        public async Task<IActionResult> GetRoleData()
        {
            var RoleGetData = await context.TRoles.ToListAsync();

            if (RoleGetData == null)
            {
                return Ok("Data Not found: ");
            }
            return Ok(RoleGetData);
        }

    }

}
