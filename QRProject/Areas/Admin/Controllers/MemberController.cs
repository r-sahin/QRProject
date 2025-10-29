using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRProject.Areas.Admin.Models;
using QRProject.Models;
using QRProject.Services;
using QRProject.ViewModels;
using System.Security.Claims;

namespace QRProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MemberController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly AppDbContext _appDbContext;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly EmailService _emailService;


        public MemberController(UserManager<AppUser> userManager, AppDbContext context, SignInManager<AppUser> signInManager, EmailService emailService, RoleManager<AppRole> roleManager)
        {
            _userManager = userManager;
            _appDbContext = context;
            _signInManager = signInManager;
            _emailService = emailService;
            _roleManager = roleManager;
        }
        [Authorize(Roles = "SuperAdmin,Admin")]
        [HttpGet]
        public IActionResult Signup()
        {
            return View();
        }
        [Authorize(Roles = "SuperAdmin,Admin")]
        [HttpPost]
        public async Task<IActionResult> Signup(SignupViewModel model)
        {

            var loggedInUser = await _userManager.FindByIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var user = new AppUser
            {
                UserName = model.UserName,
                Email = model.Email,
                NameSurname=model.NameSurname,
                CreatedPerson=loggedInUser.NameSurname,
                CreatedTime=DateTime.Now
            };
            var signupUser = await _userManager.CreateAsync(user, model.Password);
            if (!signupUser.Succeeded)
            {
                var errorMessages = signupUser.Errors.Select(e => e.Description).ToList();
                return Json(new
                {
                    success = false,
                    message = errorMessages
                });
            }
            return Json(new
            {
                success = true,
                message = "Üyelik işlemi başarılı bir şekilde gerçekleşti!"
            });
        }

        [HttpGet]
        public IActionResult Signin()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Signin(SigninViewModel model,string returnUrl=null)
        {
           
            returnUrl = returnUrl ?? Url.Action("ParticipantList", "Participant", new {area="Admin"});
            var currentUser = await _userManager.FindByEmailAsync(model.Email);
            if (currentUser == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Email veya şifre yanlış"
                });
            }
            var signinResult = await _signInManager.PasswordSignInAsync(currentUser, model.Password, true, true);
            if (!signinResult.Succeeded)
            {
                return Json(new
                {
                    success = false,
                    message = "Email veya şifre yanlış"
                });
            }
          
            return Json(new
            {
                success = true,
                message = "Giriş yapma işlemi başarılı",
                redirectUrl = returnUrl
            });

        }

        [HttpGet]
        public async Task<IActionResult> ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            var hasUser = await _userManager.FindByEmailAsync(model.Email);
            if (hasUser == null)
            {
                return BadRequest("Bu email adresine sahip kullanıcı bulunamadı!");
            }

            var passwordResetToken = await _userManager.GeneratePasswordResetTokenAsync(hasUser);

            var passwordResetLink = Url.Action("ResetPassword", "Member", new { userId = hasUser.Id, Token = passwordResetToken }, HttpContext.Request.Scheme);

            await _emailService.SendResetPasswordEmail(passwordResetLink, hasUser.Email);

            return Ok("Şifre Yenileme linki e-posta adresinize gönderilmiştir.");
        }

        [HttpGet]
        public IActionResult ResetPassword(string userId, string token)
        {
            TempData["user_id"] = userId;
            TempData["token"] = token;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            var userId = TempData["user_id"];
            var token = TempData["token"];

            if (userId == null && token == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Bir hata meydana geldi. Lütfen tekrar deneyiniz."
                });
            }

            var hasUser = await _userManager.FindByIdAsync(userId!.ToString());
            if (hasUser == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Kullanıcı bulunamadı!"
                });
            }

            var result = await _userManager.ResetPasswordAsync(hasUser, token!.ToString(), model.Password);

            if (result.Succeeded)
            {
                return Json(new
                {
                    success = true,
                    message = "Şifreniz başarıyla yenilenmiştir!"
                });
            }

            var errorMessages = result.Errors.Select(e => e.Description).ToList();

            return Json(new
            {
                success = false,
                message = errorMessages
            });
        }

        public async Task Logout()
        {
            var user=await _userManager.GetUserAsync(User);

            await _signInManager.SignOutAsync();
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }


        [Authorize(Roles = "SuperAdmin,Admin")]
        [HttpDelete]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
                return Ok();
            else
                return BadRequest(result.Errors);
        }

        
    }
}
