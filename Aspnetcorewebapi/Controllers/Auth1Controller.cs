using Aspnetcorewebapi.Models;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;



namespace Aspnetcorewebapi.Controllers
{
    // [Authorize]
    [ApiController]
    [Route("auth")]
    public class Auth1Controller : Controller
    {
        //[HttpGet("login")]
        //public IActionResult Login()
        //{
        //    return Challenge(new AuthenticationProperties
        //    {
        //        RedirectUri = "/auth/callback"
        //    }, OpenIdConnectDefaults.AuthenticationScheme);

        //}
        //}
        private readonly Ado_dbContext context;
        public Auth1Controller(Ado_dbContext context )//Transportation_Management.Service.JWT_Token jWT_Token)
        {
            //_hostingEnvironment = hostingEnvironment;
            this.context = context;
            

            // this.jWT_Token = jWT_Token;
        }

        [HttpGet("login")]
        public IActionResult Login()
        {
            var props = new AuthenticationProperties
            {
                RedirectUri = "/auth/callback" /*"https://192.168.29.29:7192/auth/callback" *///"/auth/callback"
            };


            return Challenge(props, OpenIdConnectDefaults.AuthenticationScheme);
        }




        // [Authorize]
        [HttpGet("callback")]
        public async Task<IActionResult> Callback()
        {
            var result = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            if (!result.Succeeded)
            {
                var error = result.Failure?.Message;
                Console.WriteLine("Auth failed: " + error);
                //return Unauthorized(new { Message = "Authentication failed." });
                return Content(@"
            <html>
                <head><title>Secondary Scheme Portal</title></head>
                <body style='display: flex; align-items: center; justify-content: center; height: 100vh; font-family: Arial, sans-serif; background-color: #f9f9f9;'>
                    <div>
                        <h2 style='color: red; center;'>No Access, Please Contact Application Owner</h2>
                    </div>
                </body>
            </html>", "text/html");
            }

        var email = result.Principal.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(email))
                return Unauthorized(new { Message = "Email not found in token." });

            HttpContext.Session.SetString("user_email", email);
            HttpContext.Session.SetString("sso_complete", "true");

            var user = await context.Users.FirstOrDefaultAsync(u => u.EmailId == email);
            if (user == null)
                //return Unauthorized(new { Message = "User not found in DB. No Access, Please contact Application Owner" });
                //return Unauthorized(new { Message = "No Access, Please Contact Application Owner" });
            return Content(@"
            <html>
                <head><title>Secondary Scheme Portal</title></head>
                <body style='display: flex; align-items: center; justify-content: center; height: 100vh; font-family: Arial, sans-serif; background-color: #f9f9f9;'>
                    <div>
                        <h2 style='color: red; text-align: center;'>No Access, Please Contact Application Owner</h2>
                        
                    </div>
                </body>
            </html>", "text/html");

            var userId = user.Id.ToString(); // Ensure user.Id is convertible to int
            //var userId = Convert.ToInt32(user.Id); // Ensure user.Id is convertible to int

            var existingTokens = context.UserTokens.Where(t => t.UserId == Convert.ToInt32(userId));
            context.UserTokens.RemoveRange(existingTokens);
            await context.SaveChangesAsync();


            var jwt = Service.JwtTokenGenerator.GenerateToken(user.Id.ToString(), email, out DateTime expiresAt);

            // Save token in DB
            var userToken = new UserTokens
            {
                UserId = user.Id,
                Token = jwt,
                IssuedAt = DateTime.UtcNow,
                ExpiresAt = expiresAt
            };

            context.UserTokens.Add(userToken);
            await context.SaveChangesAsync();
            // Devlopment
            //return Redirect($"https://localhost:3000/token/token={jwt}");
            //QA
            //return Redirect($"https://devscheme.merinoindia.com/token/token={jwt}");
            //Production
            return Redirect($"https://sscheme.merinoindia.com/token/token={jwt}");

        }

        //private async Task<IActionResult> ProcessLogin(string email)
        //{
        //    if (string.IsNullOrEmpty(email))
        //        return BadRequest(new { Message = "Email is missing." });

        //    var user = await context.LoginTbls
        //        .FirstOrDefaultAsync(u => u.Email == email);

        //    if (user == null || string.IsNullOrEmpty(user.Password))
        //        return Unauthorized(new { Message = "Invalid user." });

        //    var roleIds = user.Roles.Split(',').ToList();
        //    var roleNames = await context.user_Roles
        //                                 .Where(r => roleIds.Contains(r.Id.ToString()))
        //                                 .Select(r => r.Role_Name)
        //                                 .ToArrayAsync();

        //    var plant = user.Plant_Code.Split(',').ToList();
        //    var plantname = await context.Plant_Masters
        //                                 .Where(r => plant.Contains(r.Plant_Code))
        //                                 .Select(r => r.Plant_Name)
        //                                 .ToArrayAsync();

        //    var userResponse = new
        //    {
        //        UserId = user.User_Id,
        //        Username = user.Username,
        //        Email = user.Email,
        //        Roles = roleNames,
        //        TransporterSAPCode = user.TransporterSAPCode,
        //        Plant = plantname
        //    };

        //    // Optional: generate your JWT if needed here
        //    // var jwt = JwtTokenGenerator.GenerateToken(user.User_Id.ToString(), email);

        //    return Ok(new { userResponse, Message = "Login via SSO successful" });
        //}

        //[HttpGet("userinfo")]
        //public async Task<IActionResult> GetUserInfo([FromQuery] string token = null)
        //{
        //    string email = null;



        //    // Check if session is valid (browser-based SSO flow)
        //    if (HttpContext.Session.GetString("sso_complete") == "true")
        //    {
        //        email = HttpContext.Session.GetString("user_email");
        //        HttpContext.Session.Remove("sso_complete"); // optional one-time
        //    }
        //    // Fallback: token-based access
        //    else if (!string.IsNullOrEmpty(token))
        //    {
        //        var sessionToken = HttpContext.Session.GetString("sso_token");
        //        if (sessionToken == token)
        //        {
        //            email = HttpContext.Session.GetString("user_email");
        //        }
        //        else
        //        {
        //            return Unauthorized(new { Message = "Invalid or expired token." });
        //        }
        //    }

        //    if (string.IsNullOrEmpty(email))
        //    {
        //        return Unauthorized(new { Message = "Unauthorized. Please log in via SSO." });
        //    }

        //    var user = await context.LoginTbls.FirstOrDefaultAsync(u => u.Email == email);
        //    if (user == null)
        //        return Unauthorized(new { Message = "User not found." });

        //    var roleIds = user.Roles.Split(',').ToList();
        //    var roleNames = await context.user_Roles
        //                                 .Where(r => roleIds.Contains(r.Id.ToString()))
        //                                 .Select(r => r.Role_Name)
        //                                 .ToArrayAsync();

        //    var plantCodes = user.Plant_Code.Split(',').ToList();
        //    var plantNames = await context.Plant_Masters
        //                                  .Where(p => plantCodes.Contains(p.Plant_Code))
        //                                  .Select(p => p.Plant_Name)
        //                                  .ToArrayAsync();

        //    var userResponse = new
        //    {
        //        UserId = user.User_Id,
        //        Username = user.Username,
        //        Email = user.Email,
        //        Roles = roleNames,
        //        TransporterSAPCode = user.TransporterSAPCode,
        //        Plant = plantNames
        //    };

        //    return Ok(new { userResponse, Message = "User info fetched successfully." });
        //}






        [HttpGet("userinfo")]
        public async Task<IActionResult> GetUserInfo([FromQuery] string token = null)
        {
            
            string email = null;

            // Check session-based (browser login)
            if (HttpContext.Session.GetString("sso_complete") == "true")
            {
                email = HttpContext.Session.GetString("user_email");
                HttpContext.Session.Remove("sso_complete");
            }
            // Check token from DB
            else if (!string.IsNullOrEmpty(token))
            {
                var tokenEntry = await context.UserTokens
                    .FirstOrDefaultAsync(t => t.Token == token && t.ExpiresAt > DateTime.UtcNow);

                if (tokenEntry == null)
                    return Unauthorized(new { Message = "Invalid or expired token." });

                var user = await context.Users
                    .FirstOrDefaultAsync(u => Convert.ToInt32(u.Id) == tokenEntry.UserId);

                if (user == null)
                    return Unauthorized(new { Message = "User not found." });

                email = user.EmailId;
            }

            if (string.IsNullOrEmpty(email))
                return Unauthorized(new { Message = "Unauthorized. Please log in via SSO." });

            var userDetails = await context.Users.FirstOrDefaultAsync(u => u.EmailId == email);
            if (userDetails == null)
                return Unauthorized(new { Message = "User not found." });

            var role = await context.TUserRoleMappings.Where(e=>e.UserId ==Convert.ToInt32(userDetails.Id)).Select(e=>e.RoleId).FirstOrDefaultAsync();



            // var roleIds = userDetails.Roles.Split(',').ToList();

            var roleName = await context.TRoles
                .Where(r => r.RoleId == role)
                .Select(r => r.Role)
                .FirstOrDefaultAsync();
            //var plantCodes = userDetails.Plant_Code.Split(',').ToList();
            //var plantNames = await context.Plant_Masters
            //                              .Where(p => plantCodes.Contains(p.Plant_Code))
            //                              .Select(p => p.Plant_Name)
            //                              .ToArrayAsync();

            var userResponse = new
            {
                UserId = userDetails.Id,
                Username = userDetails.Username,
                Email = userDetails.EmailId,
                Roles = roleName,
                //TransporterSAPCode = userDetails.TransporterSAPCode,
                //Plant = plantNames
            };

            return Ok(new { userResponse, Message = "User info fetched successfully." });
        }





        //[HttpGet("userinfo")]
        //        public async Task<IActionResult> GetUserInfo()
        //        

        //            var ssoComplete = HttpContext.Session.GetString("sso_complete");
        //            if (ssoComplete != "true")
        //            {
        //                return Unauthorized(new { Message = "Access denied. Please log in via SSO." });
        //            }

        //            // Option 1: Get email from session
        //            var email = HttpContext.Session.GetString("user_email");

        //            // Option 2: Or get from claims if using cookies
        //            // var email = User.FindFirst(ClaimTypes.Email)?.Value;

        //            if (string.IsNullOrEmpty(email))
        //                return Unauthorized(new { Message = "No email found. Please login via SSO." });

        //            var user = await context.LoginTbls.FirstOrDefaultAsync(u => u.Email == email);
        //            if (user == null || string.IsNullOrEmpty(user.Password))
        //                return Unauthorized(new { Message = "Invalid user." });

        //            var roleIds = user.Roles.Split(',').ToList();
        //            var roleNames = await context.user_Roles
        //                                         .Where(r => roleIds.Contains(r.Id.ToString()))
        //                                         .Select(r => r.Role_Name)
        //                                         .ToArrayAsync();

        //            var plantCodes = user.Plant_Code.Split(',').ToList();
        //            var plantNames = await context.Plant_Masters
        //                                          .Where(p => plantCodes.Contains(p.Plant_Code))
        //                                          .Select(p => p.Plant_Name)
        //                                          .ToArrayAsync();

        //            var userResponse = new
        //            {
        //                UserId = user.User_Id,
        //                Username = user.Username,
        //                Email = user.Email,
        //                Roles = roleNames,
        //                TransporterSAPCode = user.TransporterSAPCode,
        //                Plant = plantNames
        //            };

        //            return Ok(new { userResponse, Message = "User info fetched successfully" });
        //        }


        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            return Ok(new { Email = email });
        }
    }
}
