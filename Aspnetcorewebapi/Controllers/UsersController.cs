using System.Configuration;
using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting.Internal;
using Newtonsoft.Json;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        public static IConfiguration Configuration;
        public UsersController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;
        }
        [HttpGet]
        public async Task<ActionResult> GetUserDetail(string userName, string Password)
        {
            var errMsg = "";
            string data = "";
            // how to get pasword via UserName Sql Pasword 
            var userPaword = await context.Users.Where(u => u.EmailId == userName).Select(u => u.Password).FirstOrDefaultAsync();

            bool isValid = BCrypt.Net.BCrypt.Verify(Password, userPaword);

            if (!isValid)
            {
                return BadRequest("Error: Incorrect password! ❌ Please enter the correct password.");
            }

            SQLHelper sh = new SQLHelper(Configuration);
            List<Users> objUserList = new List<Users>();
            try
            {
                objUserList = await sh.FillUserList(userName, Password, userPaword);
                if (objUserList.Count == 0)
                {
                    ErrorMessage objError = new ErrorMessage();
                    objError.isError = true;
                    objError.ErrMsg = "Invalid Credential";
                    //throw new Exception("Invalid Credential");
                    return BadRequest(objError);
                }
                else
                {
                    objUserList[0].msg = "Login successfull.";
                    data = JsonConvert.SerializeObject(objUserList).ToString();


                }

            }
            catch (ArgumentException e)
            {

            }
            return Ok(data);
        }

        //public async Task<ActionResult> GetUserDetail(string userName, string Password)
        //{
        //    string data = "";
        //    SQLHelper sh = new SQLHelper(Configuration);
        //    List<Users> objUserList = new List<Users>();

        //    try
        //    {
        //        var storedHashedPassword = objUserList[0].Email; // Get hashed password from DB

        //        // Verify the input password with the hashed password
        //        if (!BCrypt.Net.BCrypt.Verify(Password, storedHashedPassword))
        //        {
        //            return BadRequest(new { isError = true, ErrMsg = "Invalid Password" });
        //        }
        //        // Fetch user details from database based on userName
        //        objUserList = await sh.FillUserList(userName, Password);

        //        if (objUserList.Count == 0)
        //        {
        //            return BadRequest(new { isError = true, ErrMsg = "Invalid Username" });
        //        }
        //        // If password matches, continue login
        //        objUserList[0].msg = "Login successful.";
        //        data = JsonConvert.SerializeObject(objUserList);

        //        return Ok(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { isError = true, ErrMsg = "Internal Server Error", Details = ex.Message });
        //    }
        //}

    }
}


