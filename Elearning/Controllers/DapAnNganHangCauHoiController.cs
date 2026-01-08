using Elearning.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Data.Entity;

namespace Elearning.Controllers
{
    [RoutePrefix("api/dapan_nh_cauhoi")]
    public class DapAnNganHangCauHoiController : ApiController
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        
        [Authorize(Roles = "admin, giáo viên")]
        [HttpGet, Route("danhsachdapan")]
        public async Task<IHttpActionResult> GetAll()
        {
            var list = await _context.dap_An_Ngan_Hang_Cau_Hois
                                     .Where(x => !x.IsDelete)
                                     .ToListAsync();
            return Ok(list);
        }

        // GET api/lophoc/xemdanhsachxoamem
        //[Authorize(Roles = "admin")]
        //[HttpGet, Route("danhsachdapan/daxoa")]
        //public async Task<IHttpActionResult> GetAllDelete()
        //{
        //    var list = await _context.lop_Hocs
        //                             .Where(l => l.IsDelete == true)
        //                             .ToListAsync();
        //    return Ok(list);
        //}

        // hàm lấy userid
        private bool TryGetUserGuid(out Guid userGuid)
        {
            var ci = (ClaimsIdentity)User.Identity;
            var str = ci.FindFirst("userId")?.Value;
            return Guid.TryParse(str, out userGuid);
        }

        [Authorize(Roles = "admin, giáo viên")]
        [HttpPost, Route("taodapan")]
        public async Task<IHttpActionResult> Create([FromBody] Dap_an_ngan_hang_cau_hoi model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!TryGetUserGuid(out var userGuid))
                return Unauthorized();

            
            model.Createby = userGuid;
            model.Updateby = userGuid;
            model.Modifyby = userGuid;
            model.Modify_Date = DateTime.UtcNow;
            model.IsDelete = false;

            _context.dap_An_Ngan_Hang_Cau_Hois.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        //lấy đáp án theo câu hỏi
        [Authorize(Roles = "admin, giáo viên")]
        [HttpGet, Route("danhsachdapan_cauhoi")]
        public async Task<IHttpActionResult> GetByCauHoi([FromUri(Name = "id_cauhoi")] int id_cauhoi)
        {
            var list = await _context.dap_An_Ngan_Hang_Cau_Hois
                                     .Where(d => d.Id_cauhoi == id_cauhoi && !d.IsDelete)
                                     .OrderBy(d => d.Thu_tu_dap_an)
                                     .ToListAsync();

            return Ok(list);
        }


        [Authorize(Roles = "admin, giáo viên")]
        [HttpPut, Route("suadapan")]
        public async Task<IHttpActionResult> Update([FromUri(Name = "id_dapan")] int id, [FromBody] Dap_an_ngan_hang_cau_hoi model)

        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!TryGetUserGuid(out var userGuid))
                return Unauthorized();

            var exist = await _context.dap_An_Ngan_Hang_Cau_Hois.FindAsync(id);
            if (exist == null || exist.IsDelete) return NotFound();

            // Cập nhật các field
            exist.Thu_tu_dap_an = model.Thu_tu_dap_an;
            exist.Noi_dung = model.Noi_dung;
            exist.La_dap_an = model.La_dap_an;
            //exist.Id_cauhoi = model.Id_cauhoi;

            // Cập nhật audit
            exist.Updateby = userGuid;
            exist.Modifyby = userGuid;
            exist.Modify_Date = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(exist);
        }

        // DELETE api/dapan/5             — xóa mềm
        [Authorize(Roles = "admin, giáo viên")]
        [HttpDelete, Route("xoadapan")]
        public async Task<IHttpActionResult> SoftDelete([FromUri(Name = "id_dapan")] int id)
        {
            if (!TryGetUserGuid(out var userGuid))
                return Unauthorized();

            var exist = await _context.dap_An_Ngan_Hang_Cau_Hois.FindAsync(id);

            if (exist == null)
                return NotFound();

            if (exist.IsDelete)
                return BadRequest("Đáp án này đã bị xóa trước đó.");

            // Soft-delete
            exist.IsDelete = true;
            exist.Updateby = userGuid;
            exist.Modifyby = userGuid;
            exist.Modify_Date = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã xóa đáp án thành công." });
        }


        // DELETE api/dapan/hard/5        — xóa cứng
        [Authorize(Roles = "admin, giáo viên")]
        [HttpDelete, Route("xoadapan/hard")]
        public async Task<IHttpActionResult> HardDelete([FromUri(Name = "id_dapan")] int id)

        {
            if (!TryGetUserGuid(out var userGuid))
                return Unauthorized();

            var exist = await _context.dap_An_Ngan_Hang_Cau_Hois.FindAsync(id);
            if (exist == null) return NotFound();

            _context.dap_An_Ngan_Hang_Cau_Hois.Remove(exist);
            await _context.SaveChangesAsync();
            return StatusCode(HttpStatusCode.NoContent);
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _context.Dispose();
            base.Dispose(disposing);
        }
    }
}

