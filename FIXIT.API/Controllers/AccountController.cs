using FIXIT.API.Helpers;
using FIXIT.BLL.DTOs.IdentityDTOs;
using FIXIT.BLL.Identity.Service.Contract;
using FIXIT.DAL.Models.IdentityG;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FIXIT.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase//BaseApiController//
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IAuthService _authService;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManger,
            IAuthService authService)
        {
            _userManager = userManager;
            _signInManager = signInManger;
            _authService = authService;
        }

        [HttpPost("login")] //Post : /api/Account/login
        public async Task<ActionResult<UserDto>>Login(LoginDto model)
        {
            //check email correct 
            var user = await _userManager.FindByEmailAsync(model.Email);
            if(user ==null) return Unauthorized(new ApiResponse(401,"Invalid Login "));
            //check password correct 
            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if(!result.Succeeded)return Unauthorized(new ApiResponse(401, "Invalid Login "));

            return Ok(new UserDto()
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                token=await _authService.CreateTokenAsync(user,_userManager)

            }); //end of Ok
        }

        [HttpPost("register")] //Post : /api/Account/register
        public async Task<ActionResult<RegisterDto>> Register(RegisterDto model)
        {//email not used by another - build user object from Register Dto
            var user = new ApplicationUser()
            {
                DisplayName = model.DisplayName,
                Email=model.Email,
                UserName = model.Email.Split("@")[0],
                PhoneNumber=model.Phone

            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if(!result.Succeeded) return BadRequest(new ApiValidationErrorResponse() {Error =result.Errors });
            return Ok(new UserDto()
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                token = await _authService.CreateTokenAsync(user, _userManager)
            });
        
        }

    }

    
}
