using Elearning.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;
using System.Data.Entity;

namespace Elearning.Controllers
{
    [RoutePrefix("api/dapan_dethikhoahoc")]
    public class DapanDethiKhoahocController : ApiController
    {
        private readonly ApplicationDbContext _context;

        public DapanDethiKhoahocController()
        {
            _context = new ApplicationDbContext();
        }

        // GET api/dapan_dethikhoahoc
        [HttpGet, Route("danhsachdapan")]
        public async Task<IHttpActionResult> GetCauHoiVaDapAn()
        {
            var list = await _context.dapan_Dethi_Khoahocs
                .Where(x => !x.IsDelete && !x.Cauhoi_Dethi_Khoahoc.IsDelete)
                .Select(x => new
                {
                    CauHoi = new
                    {
                        x.Cauhoi_Dethi_Khoahoc.Id_cauhoi,
                        x.Cauhoi_Dethi_Khoahoc.Noi_dung,
                        x.Cauhoi_Dethi_Khoahoc.Diem,
                        x.Cauhoi_Dethi_Khoahoc.Ghi_chu
                    },
                    DapAn = new
                    {
                        x.Id,
                        x.Thu_tu_dap_an,
                        x.Noi_dung,
                        x.La_dap_an
                    }
                })
                .ToListAsync();

            return Ok(list);
        }



        // GET api/dapan_dethikhoahoc/{id}
        //[HttpGet, Route("{id:int}")]
        //public async Task<IHttpActionResult> GetById(int id)
        //{
        //    var item = await _context.dapan_Dethi_Khoahocs
        //        .Include(a => a.Cauhoi_Dethi_Khoahoc)
        //        .FirstOrDefaultAsync(a => a.Id == id && !a.IsDelete);
        //    if (item == null) return NotFound();
        //    return Ok(item);
        //}

        // GET api/dapan_dethikhoahoc/bycauhoi?id_cauhoi=5
        [HttpGet, Route("danhsachdapan_cauhoi")]
        public async Task<IHttpActionResult> GetByCauHoi([FromUri(Name = "id_cauhoi")] int id_cauhoi)
        {
            var list = await _context.dapan_Dethi_Khoahocs
                 .Where(x => !x.IsDelete && !x.Cauhoi_Dethi_Khoahoc.IsDelete && x.Id_cauhoi == id_cauhoi)
                 .Select(x => new
                 {
                         x.Id,
                         x.Thu_tu_dap_an,
                         x.Noi_dung,
                         x.La_dap_an

                 })
                 .ToListAsync();

            return Ok(list);
        }

        // POST api/dapan_dethikhoahoc?cauhoi=5
        [HttpPost, Route("taodapandethi")]
        public async Task<IHttpActionResult> Create(
            [FromBody] Dapan_dethi_khoahoc model,
            [FromUri(Name = "cauhoi")] int id_cauhoi)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var ci = (ClaimsIdentity)User.Identity;
            var uid = Guid.Parse(ci.FindFirst("userId")?.Value ?? Guid.Empty.ToString());
            var now = DateTime.UtcNow;

            model.Id_cauhoi = id_cauhoi;
            model.Createby = uid;
            model.Updateby = uid;
            model.Modifyby = uid;
            model.Modify_Date = now;
            model.IsDelete = false;
            //model.UserID = uid;

            _context.dapan_Dethi_Khoahocs.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        // PUT api/dapan_dethikhoahoc/{id}?cauhoi=5
        [HttpPut]
        [Route("suadapandethi")] // Quan trọng: route rỗng để nhận theo query
        public async Task<IHttpActionResult> Update(
      [FromUri(Name = "id_dapan")] int id_dapan,
      [FromBody] Dapan_dethi_khoahoc model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var exist = await _context.dapan_Dethi_Khoahocs.FindAsync(id_dapan);
            if (exist == null) return NotFound();

            var ci = (ClaimsIdentity)User.Identity;
            var uid = Guid.Parse(ci.FindFirst("userId")?.Value ?? Guid.Empty.ToString());

            exist.Thu_tu_dap_an = model.Thu_tu_dap_an;
            exist.Noi_dung = model.Noi_dung;
            exist.La_dap_an = model.La_dap_an;
            exist.Updateby = uid;
            exist.Modifyby = uid;
            exist.Modify_Date = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(new
            {
                CauHoi = new
                {
                    exist.Cauhoi_Dethi_Khoahoc.Id_cauhoi,
                    exist.Cauhoi_Dethi_Khoahoc.Noi_dung
                },
                DapAn = new
                {
                    exist.Id,
                    exist.Thu_tu_dap_an,
                    exist.Noi_dung,
                    exist.La_dap_an
                }
            });

        }


        // DELETE api/dapan_dethikhoahoc/{id}  (soft-delete)
        [Authorize(Roles = "admin, giáo viên")]
        [HttpDelete, Route("xoadapandethi")]
        public async Task<IHttpActionResult> SoftDelete([FromUri(Name = "id_dapan")] int id)
        {
            var exist = await _context.dapan_Dethi_Khoahocs.FindAsync(id);
            if (exist == null)
                return NotFound();

            if (exist.IsDelete)
                return BadRequest("Đáp án này đã bị xóa trước đó.");

            var ci = (ClaimsIdentity)User.Identity;
            var uidClaim = ci.FindFirst("userId")?.Value;

            if (!Guid.TryParse(uidClaim, out Guid uid))
                return Unauthorized();

            exist.IsDelete = true;
            exist.Updateby = uid;
            exist.Modifyby = uid;
            exist.Modify_Date = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Đáp án trong đề thi đã được xóa thành công." });
        }


        // DELETE api/dapan_dethikhoahoc/hard/{id}  (hard-delete)
        [HttpDelete, Route("xoadapandethi/hard")]
        public async Task<IHttpActionResult> HardDelete([FromUri(Name = "id_dapan")] int id)
        {
            var exist = await _context.dapan_Dethi_Khoahocs.FindAsync(id);
            if (exist == null) return NotFound();

            _context.dapan_Dethi_Khoahocs.Remove(exist);
            await _context.SaveChangesAsync();
            return StatusCode(HttpStatusCode.NoContent);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _context.Dispose();
            base.Dispose(disposing);
        }
    }
}
