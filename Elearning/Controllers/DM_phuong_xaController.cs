using Elearning.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace Elearning.Controllers
{
    [RoutePrefix("api/DM_phuong_xa")]
    public class DM_phuong_xaController : ApiController
    {

        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        // thêm phường xã
        [Authorize(Roles = "admin")]
        [HttpPost, Route("themphuongxa")]
        [ResponseType(typeof(DM_phuong_xa))]
        public async Task<IHttpActionResult> CreatePhuongXa(
            int id_tinh_thanh_pho,
            [FromBody] DM_phuong_xa model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Lấy userId từ claim
            var identity = User.Identity as ClaimsIdentity;
            if (!Guid.TryParse(identity?.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            model.Id_tinh_thanh_Pho = id_tinh_thanh_pho;
            model.IsDelete = false;
            model.CreateBy = userGuid;
            model.UpdateBy = userGuid;

            _context.dM_Phuong_Xas.Add(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }

        // sửa phưỡng xã
        [HttpPut, Route("suaphuongxa")]
        [Authorize(Roles = "admin")]
        [ResponseType(typeof(DM_phuong_xa))]
        public async Task<IHttpActionResult> UpdatePhuongXa(
            [FromUri] int id_phuong_xa,
            [FromBody] DM_phuong_xa model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Lấy userId từ claim
            var identity = User.Identity as ClaimsIdentity;
            if (!Guid.TryParse(identity?.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            // Tìm bản ghi cần sửa
            var existing = await _context.dM_Phuong_Xas.FindAsync(id_phuong_xa);
            if (existing == null)
                return NotFound();

            // Cập nhật các trường được phép
            existing.Ten_phuong_xa = model.Ten_phuong_xa;
            existing.UpdateBy = userGuid;
            

            _context.Entry(existing).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(existing);
        }

        // xóa mềm
        [HttpDelete, Route("xoamemphuongxa")]
        [Authorize(Roles = "admin")]
        public async Task<IHttpActionResult> SoftDeletePhuongXa([FromUri] int id_phuong_xa)
        {
            // 1. Kiểm tra có user nào đang dùng phường/xã này không
            bool inUse = await _context.Users
                                       .AnyAsync(u => u.Id_phuong_xa == id_phuong_xa);
            if (inUse)
                return BadRequest($"Không thể xóa (soft) vì có người dùng đang thuộc phường/xã Id={id_phuong_xa}.");

            // 2. Lấy userId từ claim
            var identity = User.Identity as ClaimsIdentity;
            if (!Guid.TryParse(identity?.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            // 3. Lấy entity và soft-delete
            var entity = await _context.dM_Phuong_Xas.FindAsync(id_phuong_xa);
            if (entity == null)
                return NotFound();

            entity.IsDelete = true;
            entity.UpdateBy = userGuid;
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return StatusCode(HttpStatusCode.NoContent);
        }

        // xóa cứng
        [HttpDelete, Route("xoacungphuongxa")]
        [Authorize(Roles = "admin")]
        public async Task<IHttpActionResult> HardDeletePhuongXa([FromUri] int id_phuong_xa)
        {
            // 1. Kiểm tra có user nào đang dùng phường/xã này không
            bool inUse = await _context.Users
                                       .AnyAsync(u => u.Id_phuong_xa == id_phuong_xa);
            if (inUse)
                return BadRequest($"Không thể xóa (hard) vì có người dùng đang thuộc phường/xã Id={id_phuong_xa}.");

            // 2. Lấy entity và hard-delete
            var entity = await _context.dM_Phuong_Xas.FindAsync(id_phuong_xa);
            if (entity == null)
                return NotFound();

            _context.dM_Phuong_Xas.Remove(entity);
            await _context.SaveChangesAsync();

            return StatusCode(HttpStatusCode.NoContent);
        }





    }
}
