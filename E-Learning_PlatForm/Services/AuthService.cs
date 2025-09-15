using Azure.Core;
using E_Learning_PlatForm.Dto;
using E_Learning_PlatForm.Helper;
using E_Learning_PlatForm.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Mail;
using System.Net;
using System.Security.Claims;

using System.Text;

using System.Web;
using System.Security.Policy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;


namespace E_Learning_PlatForm.Services
{
    public class AuthService: IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly Jwt _jwt;
        private readonly IUrlHelper _urlHelper;
        private readonly IWebHostEnvironment _env;
       // private readonly CloudinaryService _cloudinaryService;
        public AuthService(
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager,
            IOptions<Jwt> jwt,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor,
            IUrlHelperFactory urlHelperFactory, IWebHostEnvironment env
          //  CloudinaryService cloudinaryService
        )
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _jwt = jwt.Value;
            _env = env;
          //  _cloudinaryService = cloudinaryService;

            // إعداد UrlHelper
            var actionContext = new ActionContext
            {
                HttpContext = httpContextAccessor.HttpContext,
                RouteData = httpContextAccessor.HttpContext?.GetRouteData() ?? new RouteData(),
                ActionDescriptor = new Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor()
            };
            _urlHelper = urlHelperFactory.GetUrlHelper(actionContext);
        }

        private async Task SendEmailAsync(string email, string subject, string message)
        {
            using var client = new SmtpClient(_configuration["EmailSettings:SmtpServer"], int.Parse(_configuration["EmailSettings:SmtpPort"]))
            {
                Credentials = new NetworkCredential(_configuration["EmailSettings:SmtpUser"], _configuration["EmailSettings:SmtpPass"]),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_configuration["EmailSettings:SmtpUser"]),
                Subject = subject,
                Body = message,
                IsBodyHtml = true
            };
            mailMessage.To.Add(email);

            await client.SendMailAsync(mailMessage);
        }
        private bool IsImage(IFormFile file)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return allowedExtensions.Contains(extension);
        }
        public static string GenerateRandomUserCode(int length = 6)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }



        public async Task<AuthModel> RegisterAsync(StudentSignUp studentSignUp)
        {
            var authModel = new AuthModel();

            // ✅ Check if email or username already exists
            if (await _userManager.FindByEmailAsync(studentSignUp.Email) is not null)
            {
                authModel.Message = "Email is already registered";
                return authModel;
            }

            if (await _userManager.FindByNameAsync(studentSignUp.UserName) is not null)
            {
                authModel.Message = "Username is already taken";
                return authModel;
            }

            // ✅ Handle Image upload
           

            // ✅ Create user object
            var user = new User
            {
                FullName = studentSignUp.FullName,
             
                UserName = studentSignUp.UserName,
                UserCode= GenerateRandomUserCode(),
                Email = studentSignUp.Email,
                PhoneNumber = studentSignUp.PhoneNumber,
                Gender = studentSignUp.Gender,
                Age = studentSignUp.Age,
                ParentPhoneNumber = studentSignUp.ParentPhoneNumber,
                Stage= studentSignUp.EducationalStage,
                Grade=studentSignUp.GradeLevel,
                SchoolName = studentSignUp.SchoolName,
               
                Role = Role.Student,
            };

            // ✅ Create user in Identity
            var result = await _userManager.CreateAsync(user, studentSignUp.Password);
            if (!result.Succeeded)
            {
                authModel.Message = string.Join(", ", result.Errors.Select(e => e.Description));
                return authModel;
            }

            // ✅ Add user to Student role
            await _userManager.AddToRoleAsync(user, "Student");

            // ✅ Generate email confirmation token
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirmationLink = _urlHelper.Action("ConfirmEmail", "Account",
                new { memberkey = user.Id, tokenresult = HttpUtility.UrlEncode(token) },
                _urlHelper.ActionContext.HttpContext.Request.Scheme);

            // ✅ Send email
            await SendEmailAsync(user.Email, "Confirm your email",
                $"<p>Please confirm your email by clicking the link below:</p><p><a href='{confirmationLink}'>Confirm Email</a></p>");

            // ✅ Return response
            authModel.IsAuthenticated = true;
            authModel.Email = user.Email;
            authModel.Username = user.UserName;
            authModel.Message = "Registration successful. Please check your email to confirm.";
            authModel.Roles = new List<string> { "Student" };
            authModel.Id= user.Id;

            return authModel;
        }

        public async Task<AuthModel> RegisterAsync(TeacherSignUpDto teacherSign)
        {
            // Check if email or username already exists
            if (await _userManager.FindByEmailAsync(teacherSign.Email) is not null)
                return new AuthModel { Message = "Email is already registered" };

            if (await _userManager.FindByNameAsync(teacherSign.UserName) is not null)
                return new AuthModel { Message = "Username is already taken" };

            // Prepare the user entity
            string? imagePath = null;

            if (teacherSign.Image != null && teacherSign.Image.Length > 0)
            {
                if (!IsImage(teacherSign.Image))
                    return new AuthModel { Message = "Only image files are allowed for profile photo." };

                var folderPath = Path.Combine(_env.WebRootPath, "ProfileImages");
                Directory.CreateDirectory(folderPath);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(teacherSign.Image.FileName);
                var fullPath = Path.Combine(folderPath, uniqueFileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await teacherSign.Image.CopyToAsync(stream);
                }

                imagePath = "/ProfileImages/" + uniqueFileName;
            }

            string? IdimagePath = null;

            if (teacherSign.IdImage != null && teacherSign.IdImage.Length > 0)
            {
                if (!IsImage(teacherSign.IdImage))
                    return new AuthModel { Message = "Only image files are allowed for Id photo." };
                var folderPath = Path.Combine(_env.WebRootPath, "IdImages");

                Directory.CreateDirectory(folderPath); // يتأكد إنه موجود

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(teacherSign.IdImage.FileName);
                var fullPath = Path.Combine(folderPath, uniqueFileName);
                Console.WriteLine(fullPath);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await teacherSign.Image.CopyToAsync(stream);
                }

                IdimagePath = "/IdImages/" + uniqueFileName; // ده اللي هيتحط في الداتا بيز
            }

            var user = new User
            {
                FullName = teacherSign.FullName,
              
                UserName = teacherSign.UserName,
                Email = teacherSign.Email,
                PasswordHash = teacherSign.Password, // You should hash it later
                UserCode= GenerateRandomUserCode(),
                PhoneNumber = teacherSign.PhoneNumber,
                Gender = teacherSign.Gender,
                Age = teacherSign.Age,

                SchoolName = teacherSign.SchoolName,
                DepartmentId=teacherSign.DepartmentId,
              
            ImagePath = imagePath,
            IdImagePath= IdimagePath,
                Bio = teacherSign.Bio,
                Role = Role.Teacher,
            };

            // Create the user
            var result = await _userManager.CreateAsync(user, teacherSign.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new AuthModel { Message = errors };
            }

            // Add user to role
            await _userManager.AddToRoleAsync(user, "Teacher");


            // Generate JWT token
            var jwtToken = await CreateJwtToken(user);

            return new AuthModel
            {
                Email = user.Email,
                Expireon = jwtToken.ValidTo,
                IsAuthenticated = true,
                Roles = new List<string> { "Teacher" },
                Token = new JwtSecurityTokenHandler().WriteToken(jwtToken),
                Username = user.UserName,
                Id = user.Id,
            };
        }
        public async Task<AuthModel> RegisterAsync(AddAdminDto dto)
        {
            var authModel = new AuthModel();

            // ✅ Check if email or username already exists
            if (await _userManager.FindByEmailAsync(dto.Email) is not null)
            {
                authModel.Message = "Email is already registered";
                return authModel;
            }

            if (await _userManager.FindByNameAsync(dto.UserName) is not null)
            {
                authModel.Message = "Username is already taken";
                return authModel;
            }

            // ✅ Handle Image upload


            // ✅ Create user object
            var user = new User
            {
                FullName = dto.FullName,
                UserCode=GenerateRandomUserCode(),
                UserName = dto.UserName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Gender = dto.Gender,
                Age = dto.Age,
               
           

                Role = Role.Admin,
            };

            // ✅ Create user in Identity
            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                authModel.Message = string.Join(", ", result.Errors.Select(e => e.Description));
                return authModel;
            }

            // ✅ Add user to Student role
            await _userManager.AddToRoleAsync(user, "Admin");

            // ✅ Generate email confirmation token
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirmationLink = _urlHelper.Action("ConfirmEmail", "Account",
                new { memberkey = user.Id, tokenresult = HttpUtility.UrlEncode(token) },
                _urlHelper.ActionContext.HttpContext.Request.Scheme);

            // ✅ Send email
            await SendEmailAsync(user.Email, "Confirm your email",
                $"<p>Please confirm your email by clicking the link below:</p><p><a href='{confirmationLink}'>Confirm Email</a></p>");

            // ✅ Return response
            authModel.IsAuthenticated = true;
            authModel.Email = user.Email;
            authModel.Username = user.UserName;
            authModel.Message = "Registration successful. Please check your email to confirm.";
            authModel.Roles = new List<string> { "Admin" };
            authModel.Id = user.Id;

            return authModel;
        }

        public async Task<AuthModel> LoginAsync(AuthLogin model)
        {
            var authModel = new AuthModel();

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is null || !await _userManager.CheckPasswordAsync(user, model.Password))
            {
                authModel.Message = "Email or Password is incorrect!";
                return authModel;
            }
            if (!user.EmailConfirmed)
            {
                authModel.Message = "Account not confirmed. Please check your email to confirm your account.";
                return authModel;
            }

            var jwtSecurityToken = await CreateJwtToken(user);
            var rolesList = await _userManager.GetRolesAsync(user);

            authModel.IsAuthenticated = true;
            authModel.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            authModel.Email = user.Email;
            authModel.Username = user.UserName;
            authModel.Expireon = jwtSecurityToken.ValidTo;
            authModel.Roles = rolesList.ToList();
            authModel.Id= user.Id;

            return authModel;
        }
        public async Task<string> AddRoleAsync(AddRoleModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user is null || !await _roleManager.RoleExistsAsync(model.Role))
                return "Invalid user ID or Role";

            if (await _userManager.IsInRoleAsync(user, model.Role))
                return "User already assigned to this role";

            var result = await _userManager.AddToRoleAsync(user, model.Role);

            return result.Succeeded ? string.Empty : "Sonething went wrong";
        }
        private async Task<JwtSecurityToken> CreateJwtToken(User user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);
            var roleClaims = roles.Select(role => new Claim("roles", role)).ToList();

            var claims = new[]
  {
    new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
    new Claim(JwtRegisteredClaimNames.Email, user.Email),
    new Claim(ClaimTypes.NameIdentifier, user.Id) // ✅ التعديل هنا
}
  .Union(userClaims)
  .Union(roleClaims);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            return new JwtSecurityToken(
                issuer: _jwt.Issure,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(_jwt.DurationDays),
                signingCredentials: signingCredentials
            );
        }
    }
}
