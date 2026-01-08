using System;
using System.Data.Entity;       
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;          
using Elearning.Models;         

namespace Elearning.Controllers
{
    [RoutePrefix("api/dethi_khoahoc")]
    public class DethikhoahocController : ApiController
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        [Authorize(Roles = "admin")]
        // GET api/dethi_khoahoc
        [HttpGet, Route("danhsachdethi")]
        public async Task<IHttpActionResult> GetAll()
        {
            var list = await _context.dethi_Khoahocs
                .Where(d => !d.IsDelete)
                .Select(d => new
                {
                    d.Id_dethi,
                    d.Ten_de_thi,
                    d.Mo_ta,
                    d.Thoi_gian_de_thi,
                    d.Id_khoahoc,
                    d.Dieu_kien_thi,
                    d.So_lan_thi,
                    d.Active
                   
                })
                .ToListAsync();

            return Ok(list);
        }

        // danh sách đề thi của khóa học
        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpGet]
        [Route("danhsachdethi_khoahoc")]
        public async Task<IHttpActionResult> GetByKhoaHoc([FromUri(Name = "id_khoahoc")] int id_khoahoc)
        {
            var ci = (ClaimsIdentity)User.Identity;
            var roles = ci.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();

            var query = _context.dethi_Khoahocs
                .Where(d => !d.IsDelete && d.Id_khoahoc == id_khoahoc);

       
            if (roles.Contains("học viên"))
            {
                query = query.Where(d => d.Active);
            }

            var list = await query
                .Select(d => new
                {
                    d.Id_dethi,
                    d.Ten_de_thi,
                    d.Mo_ta,
                    d.Thoi_gian_de_thi,
                    d.Id_khoahoc,
                    d.Dieu_kien_thi,
                    d.So_lan_thi,
                    d.Active
                })
                .ToListAsync();

            return Ok(list);
        }


        // chi tiết đề thi
        [HttpGet]
        [Route("chitietdethi")]
        public async Task<IHttpActionResult> GetByIdDethi([FromUri(Name = "id_dethi")] int id_dethi)
        {
            // 1. Lấy thông tin user
            var ci = (ClaimsIdentity)User.Identity;
            var userIdClaim = ci.FindFirst("userId")?.Value;
            if (userIdClaim == null)
                return Unauthorized();
            var userGuid = Guid.Parse(userIdClaim);
            bool isStudent = User.IsInRole("học viên");

            // 2. Lấy chi tiết đề thi
            var dethi = await _context.dethi_Khoahocs
                .Where(d => !d.IsDelete && d.Id_dethi == id_dethi)
                .Select(d => new
                {
                    d.Id_dethi,
                    d.Ten_de_thi,
                    d.Mo_ta,
                    d.Thoi_gian_de_thi,
                    d.Id_khoahoc,
                    d.Dieu_kien_thi,
                    d.So_lan_thi,
                    d.Ket_qua_dat
                })
                .FirstOrDefaultAsync();

            if (dethi == null)
                return NotFound();

            bool? isPass = null;

            if (isStudent)
            {
       
                var totalLessons = await _context.bai_Hocs
                    .CountAsync(b => !b.IsDelete && b.Id_khoahoc == dethi.Id_khoahoc);

 
                var completedLessons = await _context.bai_Hoc_File_Progresses
                    .Where(p => p.UserId == userGuid && p.IsPassed)
                    .Join(_context.bai_Hocs,
                          prog => prog.Bai_hoc_file.Bai_hoc.Id_baihoc,
                          lesson => lesson.Id_baihoc,
                          (prog, lesson) => lesson)
                    .CountAsync(lesson => !lesson.IsDelete && lesson.Id_khoahoc == dethi.Id_khoahoc);

                double percentPassed = totalLessons > 0
                                        ? (double)completedLessons / totalLessons * 100
                                        : 0;

                isPass = percentPassed >= dethi.Dieu_kien_thi;

            }
            // 4. Trả về kết quả kèm IsPass
            return Ok(new
            {
                dethi.Id_dethi,
                dethi.Ten_de_thi,
                dethi.Mo_ta,
                dethi.Thoi_gian_de_thi,
                dethi.Id_khoahoc,
                dethi.Dieu_kien_thi, 
                dethi.So_lan_thi,
                dethi.Ket_qua_dat, 
                IsPass = isPass
            });
        }






        [Authorize(Roles = "admin, giáo viên")]
        [HttpPost, Route("taodethi")]
        public async Task<IHttpActionResult> Create([FromBody] Dethi_Khoahoc model, [FromUri(Name = "id_khoahoc")] int id_khoahoc)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Lấy userId (GUID) từ claim
            var ci = (ClaimsIdentity)User.Identity;
            var userId = ci.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var userGuid = Guid.Parse(userId);

            // Gán các trường
            model.Createby = userGuid;
            model.Updateby = userGuid;
            model.Modifyby = userGuid;
            model.IsDelete = false;
            model.Id_khoahoc = id_khoahoc;
        
            _context.dethi_Khoahocs.Add(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }
        [HttpPut, Route("suadethi")]
        public async Task<IHttpActionResult> Update(
            [FromUri(Name = "id_dethi")] int id_dethi,
            /*[FromBody] */Dethi_Khoahoc model)
            //[FromUri(Name = "id_khoahoc")] int id_khoahoc)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            //if (id_dethi != model.Id_dethi)
            //    return BadRequest("ID đề thi không khớp.");

            var exist = await _context.dethi_Khoahocs.FindAsync(id_dethi);
            if (exist == null) return NotFound();

            var ci = (ClaimsIdentity)User.Identity;
            var userGuid = Guid.Parse(ci.FindFirst("userId").Value);

            // Gán lại các trường cần cập nhật
            exist.Ten_de_thi = model.Ten_de_thi;
            exist.Mo_ta = model.Mo_ta;
            exist.Thoi_gian_de_thi = model.Thoi_gian_de_thi;
            exist.Dieu_kien_thi = model.Dieu_kien_thi;
            exist.So_lan_thi = model.So_lan_thi;
            exist.Ket_qua_dat = model.Ket_qua_dat;
            exist.Active = model.Active;
            //exist.Id_khoahoc = id_khoahoc;
            exist.Updateby = userGuid;
            exist.Modifyby = userGuid;

            await _context.SaveChangesAsync();
            return Ok(new
            {
                exist.Id_dethi,
                exist.Ten_de_thi,
                exist.Mo_ta,
                exist.Thoi_gian_de_thi,
                exist.Id_khoahoc,
                exist.Dieu_kien_thi,
                exist.So_lan_thi,
                exist.Ket_qua_dat
            });
        }

        // DELETE api/dethi_khoahoc/{id_dethi}   (soft delete)
        [HttpDelete, Route("xoadethi")]
        public async Task<IHttpActionResult> SoftDelete([FromUri(Name = "id_dethi")] int id_dethi)
        {
            var exist = await _context.dethi_Khoahocs.FindAsync(id_dethi);
            if (exist == null)
                return NotFound();

            if (exist.IsDelete)
                return BadRequest("Đề thi này đã bị xóa trước đó.");

            var ci = (ClaimsIdentity)User.Identity;
            var userId = ci.FindFirst("userId")?.Value;
            if (!Guid.TryParse(userId, out var userGuid))
                return Unauthorized();

            // Đánh dấu xóa mềm
            exist.IsDelete = true;
            exist.Updateby = userGuid;
            exist.Modifyby = userGuid;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã xóa đề thi thành công." });
        }


        // DELETE api/dethi_khoahoc/hard/{id_dethi}  (hard delete)
        [HttpDelete, Route("xoadethi/hard")]
        public async Task<IHttpActionResult> HardDelete([FromUri(Name = "id_dethi")] int id_dethi)
        {
            var exist = await _context.dethi_Khoahocs.FindAsync(id_dethi);
            if (exist == null) return NotFound();

            _context.dethi_Khoahocs.Remove(exist);
            await _context.SaveChangesAsync();
            return StatusCode(System.Net.HttpStatusCode.NoContent);
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing) _context.Dispose();
            base.Dispose(disposing);
        }
    }
}
