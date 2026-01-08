using Elearning.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Data.Entity;
using System.Security.Claims;

namespace Elearning.Controllers
{
    [Authorize(Roles = "admin")]
    [RoutePrefix("api/dmketquathi")]
    public class DM_ket_qua_thiController : ApiController
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();
        // danh mục kết quả thi
        [HttpGet, Route("danhmucketquathi")]
        public async Task<IHttpActionResult> GetAll()
        {
            var list = await _context.dm_Ket_Qua_This
                .Where(x => !x.IsDelete)
                .Select(x => new {
                    x.Id_ket_qua_thi,
                    x.Ten_ket_qua_thi,
                    x.CreateBy,
                    x.UpdateBy,
                    x.ModifyBy
                })
                .ToListAsync();
            return Ok(list);
        }
        // tạo kết quả thi
        [HttpPost, Route("taoketquathi")]
        public async Task<IHttpActionResult> Create([FromBody] DM_ket_qua_thi model)
        {
            if (model == null)
                return BadRequest("Dữ liệu không hợp lệ.");

            if (string.IsNullOrWhiteSpace(model.Ten_ket_qua_thi))
                return BadRequest("Tên kết quả thi không được để trống.");

            var ci = (ClaimsIdentity)User.Identity;
            if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

    
            model.CreateBy = userGuid;
            model.IsDelete = false;
            model.UpdateBy = userGuid;
            model.ModifyBy = userGuid;

            _context.dm_Ket_Qua_This.Add(model);
            await _context.SaveChangesAsync();
            return Ok();
        }
        // sửa kết quả thi
        [HttpPut, Route("suaketquathi")]
        public async Task<IHttpActionResult> Update([FromUri(Name = "id_ket_qua_thi")] int id, [FromBody] DM_ket_qua_thi model)
        {
            if (model == null)
                return BadRequest("Dữ liệu không hợp lệ.");
            if (string.IsNullOrWhiteSpace(model.Ten_ket_qua_thi))
                return BadRequest("Tên kết quả thi không được để trống.");

            var entity = await _context.dm_Ket_Qua_This.FindAsync(id);
            if (entity == null)
                return NotFound();

            var ci = (ClaimsIdentity)User.Identity;
            if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            
            entity.Ten_ket_qua_thi = model.Ten_ket_qua_thi.Trim();
            entity.ModifyBy = userGuid;
            entity.UpdateBy = userGuid;
        

            await _context.SaveChangesAsync();
            return Ok(entity);
        }

        // xóa mềm
        [Authorize(Roles = "admin, giáo viên")]
        [HttpDelete, Route("xoaketquathi")]
        public async Task<IHttpActionResult> SoftDelete([FromUri(Name = "id_ket_qua_thi")] int id)
        {
            var entity = await _context.dm_Ket_Qua_This.FindAsync(id);
            if (entity == null)
                return NotFound();

            if (entity.IsDelete)
                return BadRequest("Kết quả thi này đã bị xóa trước đó.");

            var ci = (ClaimsIdentity)User.Identity;
            if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            entity.IsDelete = true;
            entity.UpdateBy = userGuid;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Kết quả thi đã được xóa mềm thành công." });
        }

        // xóa cứng
        [HttpDelete, Route("xoacungketquathi")]
        public async Task<IHttpActionResult> HardDelete([FromUri(Name = "id_ket_qua_thi")] int id)
        {
            var entity = await _context.dm_Ket_Qua_This.FindAsync(id);
            if (entity == null)
                return NotFound();

            var ci = (ClaimsIdentity)User.Identity;
            if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            _context.dm_Ket_Qua_This.Remove(entity);
            await _context.SaveChangesAsync();

            return StatusCode(System.Net.HttpStatusCode.NoContent);
        }



    }
}
