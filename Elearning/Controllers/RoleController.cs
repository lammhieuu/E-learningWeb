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
    [RoutePrefix("api/roles")]
    public class RolesController : ApiController
    {
        private ApplicationRoleManager _roleManager;
        public RolesController()
        {
        }
        public RolesController(ApplicationRoleManager roleManager)
        {
            _roleManager = roleManager;
        }
        public ApplicationRoleManager RoleManager
            => _roleManager ?? Request.GetOwinContext().GetUserManager<ApplicationRoleManager>();

        // GET api/roles
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            var roles = RoleManager.Roles
                .Select(r => new { r.Id, r.Name })
                .ToList();
            return Ok(roles);
        }

        // GET api/roles/{id}
        [HttpGet, Route("")]
        public async Task<IHttpActionResult> GetById([FromUri(Name = "id_role")] string id)
        {
            var role = await RoleManager.FindByIdAsync(id);
            if (role == null) return NotFound();
            return Ok(new { role.Id, role.Name });
        }

        // POST api/roles
        [HttpPost, Route("")]
        public async Task<IHttpActionResult> Create([FromBody] IdentityRole model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Name))
                return BadRequest("Role name is required.");

            var result = await RoleManager.CreateAsync(new IdentityRole(model.Name));
            if (!result.Succeeded)
                return BadRequest(string.Join(", ", result.Errors));

            var created = await RoleManager.FindByNameAsync(model.Name);
            return Created($"/api/roles/{created.Id}", new { created.Id, created.Name });
        }

        // PUT api/roles/{id}
        [HttpPut, Route("")]
        public async Task<IHttpActionResult> Update([FromUri(Name = "id_role")] string id, [FromBody] IdentityRole model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Name))
                return BadRequest("Role name is required.");

            var role = await RoleManager.FindByIdAsync(id);
            if (role == null) return NotFound();

            role.Name = model.Name;
            var result = await RoleManager.UpdateAsync(role);
            if (!result.Succeeded)
                return BadRequest(string.Join(", ", result.Errors));

            return StatusCode(System.Net.HttpStatusCode.NoContent);
        }

        // DELETE api/roles/{id}
        [HttpDelete, Route("")]
        public async Task<IHttpActionResult> Delete([FromUri(Name = "id_role")] string id)
        {
            var role = await RoleManager.FindByIdAsync(id);
            if (role == null) return NotFound();

            var result = await RoleManager.DeleteAsync(role);
            if (!result.Succeeded)
                return BadRequest(string.Join(", ", result.Errors));

            return StatusCode(System.Net.HttpStatusCode.NoContent);
        }
    }
}