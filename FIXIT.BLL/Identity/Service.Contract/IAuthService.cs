using FIXIT.DAL.Models.IdentityG;
using Microsoft.AspNetCore.Identity;

namespace FIXIT.BLL.Identity.Service.Contract
{
    public interface IAuthService
    {
        Task<string> CreateTokenAsync(ApplicationUser user,UserManager<ApplicationUser> userManger);

    }
}
