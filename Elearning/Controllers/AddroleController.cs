using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.ModelBinding;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OAuth;
using Elearning.Models;
using Elearning.Providers;
using Elearning.Results;
using System.Linq;
namespace Elearning.Controllers
{
    [RoutePrefix("api/userroles")]
    public class UserRolesController : ApiController
    {
        public class UserRole
        {
            public string UserId { get; set; }
            public string RoleId { get; set; }
        }

        private ApplicationUserManager _userManager;
        private ApplicationRoleManager _roleManager;

        public ApplicationUserManager UserManager
            => _userManager ?? Request.GetOwinContext().GetUserManager<ApplicationUserManager>();
        public ApplicationRoleManager RoleManager
            => _roleManager ?? Request.GetOwinContext().GetUserManager<ApplicationRoleManager>();

        // GET api/userroles/{userId}
        [HttpGet, Route("{userId}")]
        public async Task<IHttpActionResult> GetUserRoles(string userId)
        {
            var user = await UserManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var roles = await UserManager.GetRolesAsync(userId);
            return Ok(roles);  // trả về list<string> role names
        }

        // POST api/userroles  (gán role)
        [HttpPost, Route("")]
        public async Task<IHttpActionResult> AddRole([FromBody] UserRole dto)
        {
            var user = await UserManager.FindByIdAsync(dto.UserId);
            if (user == null) return NotFound();

            var role = await RoleManager.FindByIdAsync(dto.RoleId);
            if (role == null) return BadRequest("Role không tồn tại.");

            // Kiểm tra user đã có đúng role này chưa
            if (await UserManager.IsInRoleAsync(dto.UserId, role.Name))
                return BadRequest("User đã có role này.");

            // Kiểm tra nếu user đã có vai trò bất kỳ → không cho thêm nữa
            var currentRoles = await UserManager.GetRolesAsync(dto.UserId);
            if (currentRoles.Any())
            {
                return BadRequest("User đã có vai trò. Không thể thêm vai trò khác.");
            }

            var result = await UserManager.AddToRoleAsync(dto.UserId, role.Name);
            if (!result.Succeeded)
                return BadRequest(string.Join(", ", result.Errors));

            return Ok($"Đã gán vai trò '{role.Name}' cho user.");
        }


        // DELETE api/userroles  (bỏ role)
        [HttpDelete, Route("")]
        public async Task<IHttpActionResult> RemoveRole([FromBody] UserRole dto)
        {
            var user = await UserManager.FindByIdAsync(dto.UserId);
            if (user == null) return NotFound();

            var role = await RoleManager.FindByIdAsync(dto.RoleId);
            if (role == null) return BadRequest("Role không tồn tại.");

            if (!await UserManager.IsInRoleAsync(dto.UserId, role.Name))
                return BadRequest("User chưa có role này.");

            var result = await UserManager.RemoveFromRoleAsync(dto.UserId, role.Name);
            if (!result.Succeeded)
                return BadRequest(string.Join(", ", result.Errors));

            return Ok($"Removed role '{role.Name}' from user.");
        }
    }
}
