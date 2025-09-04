using System.Net.Mail;
using System.Net;
using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DocumentFormat.OpenXml.Spreadsheet;
using static Aspnetcorewebapi.Controllers.LoginUsers;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ForgetPassword : ControllerBase
    {
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly Ado_dbContext context;
        public IConfiguration? Configuration;

        public ForgetPassword(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration, Ado_dbContext context)
        {
            _hostingEnvironment = hostingEnvironment;
            this.context = context;
            Configuration = configuration;

        }

        [HttpPost("Opt-Send-Mail")]
        public async Task<ActionResult> SendOTPEmail(string Email)
        {
            var UserEmail = await context.Users.SingleOrDefaultAsync(u => u.EmailId == Email);

            if (UserEmail == null || string.IsNullOrEmpty(UserEmail.EmailId))
            {
                return BadRequest("Email not Found");
            }

            string senderEmail = "Wamiqueshaikh111@gmail.com"; // Replace with your email
            string senderPassword = "pdibytrfjvbcqvlj"; // Replace with your email password

            // Generate OTP
            string otp = GenerateOTP();

            DateTime currentDate = DateTime.Now;
            string TodayDate = currentDate.ToString("yyyy/MM/dd");
            var newTableRecord = new Otp
            {
                Otp1 = otp,
                Email = Email,
                CreatedDate = Convert.ToDateTime(TodayDate)
            };
            context.Otps.Add(newTableRecord);
            await context.SaveChangesAsync();

            SmtpClient smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(senderEmail, senderPassword),
                EnableSsl = true
            };

            // Create the email message
            MailMessage mailMessage = new MailMessage(senderEmail, Email)
            {
                //Subject = "Your OTP Code",
                //Body = $"Your OTP code is: {otp}",
                //IsBodyHtml = false
                Subject = "Your One-Time Password (OTP) Code",
                Body = $@"<p>Dear User,</p>
                <p>We have received a request to verify your identity. Below is your One-Time Password (OTP) for authentication:</p>
               <p style='font-weight: bold; font-size: 18px;'>Your OTP Code: <span style='color: #007bff;'>{otp}</span></p>
               <p>This OTP is valid for a limited time only. Please enter it promptly to complete your process.</p>
               <p>If you did not request this code, please disregard this message.</p>
               <p>Thank you for using our service!</p>
               <p>Best regards,</p>
               <p>Saisatwik Technologies Private Limited</p>",
                IsBodyHtml = true
            };

            try
            {
                // Send the email
                await Task.Run(() => smtpClient.Send(mailMessage));
                Console.WriteLine("OTP sent successfully to " + Email);

                // Return success response
                return Ok(new { message = "OTP sent successfully!" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending OTP: {ex.Message}");

                // Return error response
                return BadRequest(new { message = $"Error sending OTP: {ex.Message}" });
            }
        }
        [HttpGet]
        public string GenerateOTP()
        {
            Random random = new Random();
            string otp = random.Next(100000, 999999).ToString(); // 6-digit OTP
            return otp;
        }

        [HttpPost("Otp-Save")]
        public async Task<ActionResult> SaveOpt(string OTP, string Email)
        {
            var existingOtp = await context.Otps.FirstOrDefaultAsync(o => o.Otp1 == OTP);

            if (existingOtp == null)
            {
                return BadRequest("Otp Is Incorrect");
            }
            //context.Otps.Remove(existingOtp);
            //await context.SaveChangesAsync();
            return Ok("OTP validate successfully.");
        }

        //[HttpPost("Otp-Save")]
        //public async Task<ActionResult> SaveOpt(string OTP, string Email)
        //{
        //    DateTime currentDate = DateTime.Now;
        //    string TodayDate = currentDate.ToString("yyyy/MM/dd");

        //    // Check if an OTP already exists for the given email
        //    var existingOtp = await context.Otps.FirstOrDefaultAsync(o => o.Email == Email);

        //    if (existingOtp != null)
        //    {
        //        // If OTP exists for the email, update the existing record
        //        existingOtp.Otp1 = OTP;
        //        existingOtp.CreatedDate = Convert.ToDateTime(TodayDate);
        //        context.Otps.Update(existingOtp);
        //    }
        //    else
        //    {
        //        // If OTP does not exist, create a new record
        //        var newTableRecord = new Otp
        //        {
        //            Otp1 = OTP,
        //            Email = Email,
        //            CreatedDate = Convert.ToDateTime(TodayDate)
        //        };
        //        context.Otps.Add(newTableRecord);
        //    }

        //    // Save changes to the database
        //    await context.SaveChangesAsync();

        //    return Ok("OTP saved or updated successfully.");
        //}

        [HttpPost("ChangePasword")] 
        public async Task<ActionResult> ChangePassword(string Email, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                return BadRequest("Password and Confirm Password do not match.");
            }

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
            var user = await context.Users.SingleOrDefaultAsync(u => u.EmailId == Email);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var GetOtp = await context.Otps.FirstOrDefaultAsync(o => o.Email == Email);
            if (GetOtp == null)
            {
                return BadRequest("Otp do not match");
            }
           
            user.Password = hashedPassword;
            context.Otps.Remove(GetOtp);
            await context.SaveChangesAsync();
            return Ok("Password Change successfully.");
        }
    }

}

