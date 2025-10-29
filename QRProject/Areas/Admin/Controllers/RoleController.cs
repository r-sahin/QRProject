using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRProject.Models;
using QRProject.ViewModels;

namespace QRProject.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;

        public RoleController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.Select(x => new RoleViewModel()
            {
                Id= x.Id,
                RoleName = x.Name,
                CreatedDate=x.CreatedTime,
                CreatedPerson=x.CreatedPerson,
                UpdatedPerson=x.UpdatedPerson,
                UpdatedDate=x.UpdatedTime
            }).ToListAsync();
            return View(roles);
        }
        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public IActionResult AddRole()
        {
            return View();
        }
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public async Task<IActionResult> AddRole(RoleViewModel role)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var createdBy = user.NameSurname;
           
            var result = await _roleManager.CreateAsync(new()
            {
                Name = role.RoleName,
                CreatedTime=DateTime.Now,
                CreatedPerson=createdBy,
                
            });
            if(!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Bir hata oluştu");
            }
            return Json(new
            {
                success=true,
                message="Rol ekleme işlemi başarılı!"
            });
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete]
        public async Task<IActionResult> DeleteRole(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role is null)
                return Json(new { success = false, message = "Silinecek rol bulunamamıştır!" });

            var result = await _roleManager.DeleteAsync(role);
            if (!result.Succeeded)
                return Json(new { success = false, message = result.Errors.Select(x => x.Description).First() });

            return Json(new { success = true, message = "Rol silme işlemi başarılı" });

        }

        [Authorize(Roles ="SuperAdmin")]
        [HttpPost]
        public async Task<IActionResult> UpdateRole(RoleViewModel model)
        {
            var user = await _userManager.FindByNameAsync(User!.Identity!.Name);
            var updatedBy = user.NameSurname;
            var getrole=await _roleManager.FindByIdAsync(model.Id);
            if (getrole is null)
                return Json(new { success = false, message = "Güncellenecek rol bulunamamıştır!" });
            getrole.Name = model.RoleName;
            getrole.UpdatedPerson = updatedBy;
            getrole.UpdatedTime= DateTime.Now;
            
            var result=await _roleManager.UpdateAsync(getrole);
            if(!result.Succeeded)
                return Json(new { success = false, message=result.Errors.Select(x=>x.Description).First() });
            return Json(new { success = true, message = "Rol güncelleme işlemi başarılı!" });
        }
        [Authorize(Roles ="SuperAdmin,Admin")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userManager.Users.ToListAsync();

            var model = new List<UserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                model.Add(new UserViewModel
                {
                    Id = user.Id,
                    NameSurname = user.NameSurname,
                    Email = user.Email,
                    CreatedPerson = user.CreatedPerson,
                    CreatedTime = user.CreatedTime,
                    Roles = roles.ToList()
                });
            }

            var allRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
            ViewBag.AllRoles = allRoles;

            return View(model);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public IActionResult AssignRole([FromBody] AssignRoleViewModel model)
        {
            var user = _userManager.Users.FirstOrDefault(u => u.Id == model.UserId);
            if (user == null)
            {
                return NotFound(new { message = "Kullanıcı bulunamadı." });
            }

            foreach (var role in model.Roles)
            {
                if (_userManager.IsInRoleAsync(user, role).Result)
                {
                    return BadRequest(new { message = $"'{role}' rolü zaten atanmış." });
                }
            }

            var result = _userManager.AddToRolesAsync(user, model.Roles).Result;

            if (result.Succeeded)
            {
                return Ok(new { message = "Rol başarıyla atandı." });
            }

            return BadRequest(new { message = "Rol atama sırasında bir hata oluştu." });
        }
        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public IActionResult GetAllRoles()
        {
            var roles = _roleManager.Roles.Select(r => r.Name).ToList();
            return Json(roles);
        }

        [Authorize(Roles ="SuperAdmin")]
        [HttpPost]
        public async Task<IActionResult> RemoveRoles([FromBody] RemoveRoleViewModel request)
        {
            if (string.IsNullOrEmpty(request.UserId) || request.Roles == null || !request.Roles.Any())
            {
                return BadRequest(new { message = "Geçersiz istek verisi." });
            }

            var user = await _userManager.FindByIdAsync(request.UserId);
            if (user == null)
            {
                return NotFound(new { message = "Kullanıcı bulunamadı." });
            }

            var result = await _userManager.RemoveFromRolesAsync(user, request.Roles);
            if (result.Succeeded)
            {
                return Ok(new { message = "Roller başarıyla kaldırıldı." });
            }

            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return BadRequest(new { message = $"Roller kaldırılırken hata oluştu: {errors}" });
        }




    }
}
