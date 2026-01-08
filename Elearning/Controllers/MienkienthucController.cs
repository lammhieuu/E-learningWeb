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

namespace Elearning.Controllers
{
    [RoutePrefix("api/mienkienthuc")]
    public class MienkienthucController : ApiController
    {
        private readonly ApplicationDbContext _context;

        public MienkienthucController()
        {
            _context = new ApplicationDbContext();
        }


        [Authorize(Roles = "admin, giáo viên")]
        [HttpGet, Route("danhsachmienkienthuc")]
        public async Task<IHttpActionResult> GetAll()
        {
            var list = await _context.mien_Kien_Thucs
                                     .Where(l => !l.IsDelete)
                                     .ToListAsync();
            return Ok(list);
        }

        // GET api/lophoc/xemdanhsachxoamem
        //[Authorize(Roles = "admin")]
        //[HttpGet, Route("danhsachmienkienthuc/daxoa")]
        //public async Task<IHttpActionResult> GetAllDelete()
        //{
        //    var list = await _context.lop_Hocs
        //                             .Where(l => l.IsDelete == true)
        //                             .ToListAsync();
        //    return Ok(list);
        //}

        [Authorize(Roles = "admin")]
        [HttpGet, Route("chitietmienkienthuc")]
        public async Task<IHttpActionResult> Get([FromUri(Name = "id_mienkienthuc")] int id)
        {
            var item = await _context.mien_Kien_Thucs
                                     .Where(l => l.IsDelete == false && l.Id_mien_kien_thuc == id)
                                     .FirstOrDefaultAsync();
            if (item == null)
                return NotFound();
            return Ok(item);
        }



        [Authorize(Roles = "admin")]
        [HttpPost, Route("taomienkienthuc")]
        public async Task<IHttpActionResult> Create([FromBody] Mien_kien_thuc model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Lấy userId từ claim đính kèm
            var ci = (ClaimsIdentity)User.Identity;
            var userId = ci.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            model.UserID = Guid.Parse(userId);
            model.Updateby = Guid.Parse(userId);
            model.Createby = Guid.Parse(userId);
            model.Modifyby = Guid.Parse(userId);
            model.Status = true;

            model.Modify_Date = DateTime.UtcNow;
            model.IsDelete = false;

            _context.mien_Kien_Thucs.Add(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }

        [Authorize(Roles = "admin")]
        [HttpPut, Route("suamienkienthuc")]
        public async Task<IHttpActionResult> Update([FromUri(Name = "id_mienkienthuc")] int id, [FromBody] Mien_kien_thuc model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (id != model.Id_mien_kien_thuc)
                return BadRequest("Không tìm thấy id");

            // Lấy exist và check
            var exist = await _context.mien_Kien_Thucs.FindAsync(id);
            if (exist == null || exist.IsDelete)
                return NotFound();

            // Lấy userId (GUID) từ claim
            var ci = (ClaimsIdentity)User.Identity;
            var userId = ci.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var userGuid = Guid.Parse(userId);

            // Cập nhật các trường
            exist.Ten_mien_kien_thuc = model.Ten_mien_kien_thuc;
            exist.Status = model.Status;
            exist.Updateby = userGuid;
            exist.Modifyby = userGuid;
            exist.Modify_Date = DateTime.UtcNow;

            _context.Entry(exist).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(exist);
        }

        [Authorize(Roles = "admin")]
        [HttpDelete, Route("xoamienkienthuc")]
        public async Task<IHttpActionResult> Delete([FromUri(Name = "id_mienkienthuc")] int id)
        {
            var exist = await _context.mien_Kien_Thucs.FindAsync(id);
            if (exist == null) return NotFound();
            if (exist.IsDelete) return BadRequest("Miền kiến thức này đã bị xóa trước đó.");

            // Chỉ coi là “đang dùng” nếu còn gắn với KHÓA HỌC CHƯA BỊ XÓA MỀM
            var isUsed = await (
                from mk in _context.mien_Kien_Thuc_Khoa_Hocs.AsNoTracking()
                join kh in _context.khoa_Hocs.AsNoTracking()
                    on mk.Id_khoahoc equals kh.Id_khoahoc
                where mk.Id_mien_kien_thuc == id
                      && !mk.IsDelete
                      && !kh.IsDelete
                select 1
            ).AnyAsync();

            if (isUsed)
                return BadRequest("Miền kiến thức này đang được sử dụng trong ít nhất một khóa học, không thể xóa.");

            // Lấy userId từ claim
            var ci = (ClaimsIdentity)User.Identity;
            var userId = ci.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            var userGuid = Guid.Parse(userId);

            // Xóa mềm
            exist.IsDelete = true;
            exist.Updateby = userGuid;
            exist.Modifyby = userGuid;
            exist.Modify_Date = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã xóa miền kiến thức thành công." });
        }


        [Authorize(Roles = "admin")]
        [HttpDelete, Route("xoamienkienthuc/hard")]
        public async Task<IHttpActionResult> HardDelete([FromUri(Name = "id_mienkienthuc")] int id)
        {

            var exist = await _context.mien_Kien_Thucs.FindAsync(id);
            if (exist == null)
                return NotFound();

            // Vẫn nên check xem có đang dùng không để tránh lỗi FK
            var isUsed = await (
                from mk in _context.mien_Kien_Thuc_Khoa_Hocs.AsNoTracking()
                join kh in _context.khoa_Hocs.AsNoTracking()
                    on mk.Id_khoahoc equals kh.Id_khoahoc
                where mk.Id_mien_kien_thuc == id
                      && !mk.IsDelete
                      && !kh.IsDelete
                select 1
            ).AnyAsync();

            if (isUsed)
                return BadRequest("Miền kiến thức này đang được sử dụng trong ít nhất một khóa học, không thể xóa cứng.");

            // Xóa cứng
            _context.mien_Kien_Thucs.Remove(exist);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã xóa cứng miền kiến thức thành công." });
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _context.Dispose();
            base.Dispose(disposing);
        }
    }
}
