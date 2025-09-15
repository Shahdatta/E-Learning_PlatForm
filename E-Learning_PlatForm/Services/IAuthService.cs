using E_Learning_PlatForm.Dto;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;

namespace E_Learning_PlatForm.Services
{
    public interface IAuthService
    {
        Task<AuthModel> RegisterAsync(StudentSignUp newUser);
        Task<AuthModel> RegisterAsync(TeacherSignUpDto newUser);
        Task<AuthModel> RegisterAsync(AddAdminDto newUser);
        Task<AuthModel> LoginAsync(AuthLogin login);
        Task<string> AddRoleAsync(AddRoleModel model);
    }
}
