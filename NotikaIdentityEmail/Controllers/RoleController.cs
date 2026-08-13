using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotikaIdentityEmail.Entities;
using NotikaIdentityEmail.Models.IdentityModels;

namespace NotikaIdentityEmail.Controllers
{

    
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;

        public RoleController(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> RoleList()
        {
            var values= await _roleManager.Roles.ToListAsync();
            return View(values);
        }
        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public IActionResult CreateRole()
        {
            return View();
        }
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public async Task< IActionResult> CreateRole(CreateRoleViewModel model)
        {
            IdentityRole role= new IdentityRole()
            {
                Name= model.RoleName
            };
            await _roleManager.CreateAsync(role);
            return RedirectToAction("RoleList");
        }
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> DeleteRole(string id)
        {
           var value = await _roleManager.Roles.FirstOrDefaultAsync(x => x.Id==id);
            if (value != null)
            {
                await _roleManager.DeleteAsync(value);
            }
            return RedirectToAction("RoleList");
        }
        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> UpdateRole(string id)
        {
            var value= await _roleManager.Roles.FirstOrDefaultAsync(x=>x.Id==id);
            if (value == null)
            {
                return RedirectToAction("RoleList");
            }
            UpdateRoleViewModel updateRoleViewModel = new UpdateRoleViewModel()
            {
                RoleId = value.Id,
                RoleName = value.Name
            };
            return View(updateRoleViewModel);
        }
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]

        public async Task<IActionResult> UpdateRole(UpdateRoleViewModel model)
        {
            var value = await _roleManager.Roles.FirstOrDefaultAsync(x=> x.Id== model.RoleId);
            value.Name=model.RoleName;
            await _roleManager.UpdateAsync(value);

            return RedirectToAction("RoleList");
        }
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> UserList()
        {
            var users = await _userManager.Users.ToListAsync();
            var model = new List<UserWithRolesViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                model.Add(new UserWithRolesViewModel
                {
                    User = user,
                    Roles = roles.ToList()
                });
            }

            return View(model);
            
        }
        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> AssignRole(string id)
        {
            var user= await _userManager.Users.FirstOrDefaultAsync(x=>x.Id==id);
            TempData["userId"] = user.Id;
            var roles=await _roleManager.Roles.ToListAsync();
            var userRoles = await _userManager.GetRolesAsync(user);
            List<RoleAssignViewModel> roleAssignViewModels = new List<RoleAssignViewModel>();
            foreach(var item in roles)
            {
                RoleAssignViewModel model = new RoleAssignViewModel();
                model.RoleId = item.Id;
                model.RoleName = item.Name;
                model.RoleExist = userRoles.Contains(item.Name);
                roleAssignViewModels.Add(model);
            }
            return View(roleAssignViewModels);

        }
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public async Task<IActionResult> AssignRole(List<RoleAssignViewModel> model)
        {
            var userId = TempData["userId"].ToString();
            var user = await _userManager.Users.FirstOrDefaultAsync(x=>x.Id==userId);
            foreach(var item in model)
            {
                if (item.RoleExist)
                {
                    await _userManager.AddToRoleAsync(user, item.RoleName);
                }
                else
                {
                    await _userManager.RemoveFromRoleAsync(user, item.RoleName);
                }
            }
            return RedirectToAction("UserList");
        }
    }
}
