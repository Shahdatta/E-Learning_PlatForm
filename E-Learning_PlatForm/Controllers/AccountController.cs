using E_Learning_PlatForm.Data;
using E_Learning_PlatForm.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Net.Mail;
using System.Net;
using E_Learning_PlatForm.Dto;
using System.Web;
using E_Learning_PlatForm.Helper;
using E_Learning_PlatForm.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace E_Learning_PlatForm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private new List<string> _allowedextension = new List<string> { ".jpg", ".jpeg", ".tif", ".png" };
        private long postersize = 1048567;
        private IOptions<Jwt> _jwt;
        private object _logger;
       private readonly IAuthService authService;
        public AccountController(UserManager<User> usermanager, IConfiguration configuration, AppDbContext context, IAuthService authService)
        {
            _userManager = usermanager;
            this.configuration = configuration;
            _context = context;
            _authService = authService;
        }

        private readonly AppDbContext _context;
        private readonly IAuthService _authService;
        private readonly UserManager<User> _userManager;
        private readonly IConfiguration configuration;
        private async Task SendEmailAsync(string email, string subject, string message)
        {
            using var client = new SmtpClient(configuration["EmailSettings:SmtpServer"], int.Parse(configuration["EmailSettings:SmtpPort"]))
            {
                Credentials = new NetworkCredential(configuration["EmailSettings:SmtpUser"], configuration["EmailSettings:SmtpPass"]),
                EnableSsl = true
            };


            var mailMessage = new MailMessage
            {
                From = new MailAddress(configuration["EmailSettings:SmtpUser"]),
                Subject = subject,
                Body = message,
                IsBodyHtml = true
            };
            mailMessage.To.Add(email);

            await client.SendMailAsync(mailMessage);

        }
        [HttpPost("StudentRegister")]
        public async Task<IActionResult> SRegisterAsync([FromForm] StudentSignUp model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.RegisterAsync(model);

            if (!result.IsAuthenticated)

                return BadRequest(result.Message);

            return Ok(result);
        }
        [HttpPost("TeacherRegister")]
        public async Task<IActionResult> TRegisterAsync([FromForm] TeacherSignUpDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.RegisterAsync(model);

            if (!result.IsAuthenticated)
                return BadRequest(result.Message);

            return Ok(result);
        }
        [HttpPost("AdminRegister")]
        public async Task<IActionResult> ARegisterAsync([FromForm] AddAdminDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.RegisterAsync(model);

            if (!result.IsAuthenticated)
                return BadRequest(result.Message);

            return Ok(result);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromForm] AuthLogin model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.LoginAsync(model);

            if (!result.IsAuthenticated)
                return BadRequest(result.Message);

            return Ok(result);
        }
        [HttpPost("AddRole")]
        public async Task<IActionResult> AddRoleAsync([FromBody] AddRoleModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.AddRoleAsync(model);

            if (!string.IsNullOrEmpty(result))
                return BadRequest(result);

            return Ok(model);
        }
      
      

        [HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail(string memberkey, string tokenresult)
        {
            var user = await _userManager.FindByIdAsync(memberkey);
            if (user == null) return NotFound("User not found.");
            if (user.EmailConfirmed)
            {
                return Ok("the email has been confirmed");
            }
            //var result = await _userManager.ConfirmEmailAsync(user,tokenresult);
            var decodedToken = HttpUtility.UrlDecode(tokenresult);
            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);

            if (result.Succeeded) return Ok("Email confirmed successfully.");

            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return BadRequest($"Email confirmation failed. Errors: {errors}");
        }
        [HttpPost("ResendConfirmEmail")]
        public async Task<IActionResult> ResendEmailConfirmation([FromBody] string userEmail)
        {
            var user = await _userManager.FindByEmailAsync(userEmail);

            if (user == null)
                return NotFound("User not found.");

            if (user.EmailConfirmed)
                return BadRequest("Email is already confirmed.");

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = HttpUtility.UrlEncode(token);

            var confirmationLink = $"https://yourfrontend.com/ConfirmEmail?memberkey={user.Id}&tokenresult={encodedToken}";

            // هنا تبعتي اللينك بالإيميل
            await SendEmailAsync(user.Email, "Confirm your email",
                $"Click the link to confirm your email: <a href='{confirmationLink}'>Confirm Email</a>");

            return Ok("Confirmation email resent.");
        }

        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword([FromForm] string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
            {
                return BadRequest("User not found or email not confirmed.");
            }

            // Generate reset token
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = HttpUtility.UrlEncode(token);

            // Dynamically generate the reset password link based on current request
            var callbackUrl = Url.Action(
                "ResetPassword",
                "Account",
                new { email = email, token = encodedToken },
                protocol: Request.Scheme
            //host: Request.Host.ToString()
            );

            //// Send the reset email
            //await SendEmailAsync(user.Email, "Reset Password",$"To Reset Password enter this code: {callbackUrl}");
            string Code = $"The Code of reset Password is : {encodedToken}";
            await SendEmailAsync(user.Email, "Reset Password", Code);

            // Optionally return the link in the response for testing
            return Ok(new
            {
                Message = "Password reset link has been sent to your email.",
                ResetLink = callbackUrl,  // for testing, remove in production
                Token = encodedToken       // for testing, remove in production
            });
        }

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword([FromForm] ResetPasswordDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Find the user by email
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return BadRequest("User not found.");

            // Decode the token to handle URL-encoded values
            var decodedToken = HttpUtility.UrlDecode(model.Token);

            // Attempt to reset the password with the decoded token
            var result = await _userManager.ResetPasswordAsync(user, decodedToken, model.NewPassword);

            if (result.Succeeded)
                return Ok("Password has been reset successfully.");

            // Handle errors if password reset fails
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return BadRequest(ModelState);
        }
        [HttpGet("Departments")]
        public async Task<IActionResult> GetDepartments()
        {
            var departments = await _context.Departments
                .OrderBy(d => d.Name)
                .Select(d => new
                {
                    d.Id,
                    d.Name,

                })
                .ToListAsync();

            if (departments == null || !departments.Any())
                return NotFound("No departments found.");

            return Ok(departments);
        }
        [HttpPost("ChangePassword/{UserId}")]
        public async Task<IActionResult> ChangePassword([FromForm] ChangePasswordDTO request, string UserId)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid request.");

            // var userId = HttpContext.Session.GetString("UserId");

            var user = await _userManager.Users
                .Where(u => u.Id == UserId && u.EmailConfirmed)
                .FirstOrDefaultAsync();

            if (user == null)
                return NotFound("User not found or email not confirmed.");

            var passwordHasher = new PasswordHasher<User>();
            var verificationResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword);

            if (verificationResult == PasswordVerificationResult.Failed)
                return BadRequest("Current password is incorrect.");

            var newPasswordHash = passwordHasher.HashPassword(user, request.NewPassword);

            user.PasswordHash = newPasswordHash;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description);
                return BadRequest(new { Errors = errors });
            }

            return Ok("Password changed successfully.");
        }



    }
}
