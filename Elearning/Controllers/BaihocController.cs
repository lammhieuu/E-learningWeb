using Elearning.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;

namespace Elearning.Controllers
{
    [RoutePrefix("api/baihoc")]
    public class BaihocController : ApiController
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

       
        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpGet, Route("danhsachbaihoc")]
        public async Task<IHttpActionResult> GetAll(int? khoahocId = null)
        {
            var q = _context.bai_Hocs
                            .Where(b => !b.IsDelete);

            if (khoahocId.HasValue)
                q = q.Where(b => b.Id_khoahoc == khoahocId.Value);

            var list = await q
                .OrderBy(b => b.Stt)
                .ToListAsync();

            return Ok(list);
        }

        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpGet, Route("danhsachbaihoc_khoahoc")]
        public async Task<IHttpActionResult> GetFlattenedByKhoaHoc([FromUri(Name = "id_khoahoc")] int id_khoahoc)
        {
            var ci = (ClaimsIdentity)User.Identity;
            if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            var extsConfig = ConfigurationManager.AppSettings["Danhsachbaihoc_khoahoc"];
            if (string.IsNullOrWhiteSpace(extsConfig))
                return InternalServerError(new Exception("Thiếu cấu hình 'Danhsachbaihoc_khoahoc' trong AppSettings"));

            var allowedExts = extsConfig
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(e => e.Trim().ToLower())
                .ToList();

            bool isHocVien = User.IsInRole("học viên");

            if (isHocVien)
            {
                var list = await (
                    from b in _context.bai_Hocs
                    where b.Id_khoahoc == id_khoahoc && !b.IsDelete

                    // Chọn đúng 1 file ưu tiên: có thời gian > 0, nếu không có thì lấy file thời gian = 0
                    join f0 in _context.bai_Hoc_Files
                                 .Where(f => !f.IsDelete && allowedExts.Any(ext => f.File_path.ToLower().EndsWith(ext)))
                        on b.Id_baihoc equals f0.Id_baihoc into files
                    from f in files
                        .OrderByDescending(x => x.Thoi_gian_bai_giang > TimeSpan.Zero) 
                        .ThenBy(x => x.Id)                                            
                        .Take(1)                                                     
                        .DefaultIfEmpty()

                    // Progress theo file đã chọn
                    join p0 in _context.bai_Hoc_File_Progresses.Where(p => p.UserId == userGuid)
                        on (f != null ? f.Id : 0) equals p0.Bai_hoc_fileId into progs
                    from p in progs.DefaultIfEmpty()

                    select new
                    {
                        b.Id_baihoc,
                        b.Stt,
                        b.Ten_bai_hoc,
                        b.Mo_ta,
                        Thoi_gian_bai_giang = f != null ? f.Thoi_gian_bai_giang : TimeSpan.Zero,
                        Duration_Watched = p != null ? p.DurationWatched : TimeSpan.Zero,
                        IsPassed = p != null && p.IsPassed
                    })
                .ToListAsync();

                return Ok(list);
            }
            else
            {
                var list = await (
                    from b in _context.bai_Hocs
                    where b.Id_khoahoc == id_khoahoc && !b.IsDelete

                    join f0 in _context.bai_Hoc_Files
                                 .Where(f => !f.IsDelete && allowedExts.Any(ext => f.File_path.ToLower().EndsWith(ext)))
                        on b.Id_baihoc equals f0.Id_baihoc into files
                    from f in files
                        .OrderByDescending(x => x.Thoi_gian_bai_giang > TimeSpan.Zero)
                        .ThenBy(x => x.Id)
                        .Take(1)
                        .DefaultIfEmpty()

                    select new
                    {
                        b.Id_baihoc,
                        b.Stt,
                        b.Ten_bai_hoc,
                        b.Mo_ta,
                        Thoi_gian_bai_giang = f != null ? f.Thoi_gian_bai_giang : TimeSpan.Zero
                    })
                .ToListAsync();

                return Ok(list);
            }
        }







        // chi tiết bài học kèm file bài học
        public class BaiHocFileDto
        {
            public int Id { get; set; }       // nếu cần
            public string Ten_file { get; set; }
            public string Loai_file { get; set; }
            public string File_path { get; set; }
            public long File_size { get; set; }

            public TimeSpan Thoi_gian_bai_giang { get; set; }
        }

        // DTO cho chi tiết bài học
        public class BaiHocDetailDto
        {
            public int Id_baihoc { get; set; }
            public int Stt { get; set; }
            public string Ten_bai_hoc { get; set; }
            public string Mo_ta { get; set; }
            //public TimeSpan Thoi_gian_baihọc { get; set; }
            public Guid Createby { get; set; }
            public Guid Updateby { get; set; }
            public Guid Modifyby { get; set; }
            public DateTime Modify_Date { get; set; }
            public bool IsDelete { get; set; }
            public Guid UserID { get; set; }
            public int Id_khoahoc { get; set; }

       
            public IEnumerable<BaiHocFileDto> BaiHocFiles { get; set; }
        }

        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpGet, Route("chitietbaihoc_filebaihoc")]
        public async Task<IHttpActionResult> GetChiTietBaiHoc([FromUri(Name = "id_baihoc")] int id_baihoc)
        {
            // 1. Kiểm tra tồn tại & chưa xóa
            var exists = await _context.bai_Hocs
                .AnyAsync(b => b.Id_baihoc == id_baihoc && !b.IsDelete);
            if (!exists)
                return NotFound();

            // 2. Projection sang DTO kèm danh sách file
            var dto = await _context.bai_Hocs
                .Where(b => b.Id_baihoc == id_baihoc && !b.IsDelete)
                .Select(b => new BaiHocDetailDto
                {
                    Id_baihoc = b.Id_baihoc,
                    Stt = b.Stt,
                    Ten_bai_hoc = b.Ten_bai_hoc,
                    Mo_ta = b.Mo_ta,
                    //Thoi_gian_bai_Hoc = b.Thoi_gian_bai_Hoc,
                    Createby = b.Createby,
                    Updateby = b.Updateby,
                    Modifyby = b.Modifyby,
                    Modify_Date = b.Modify_Date,
                    IsDelete = b.IsDelete,
                    UserID = b.UserID,
                    Id_khoahoc = b.Id_khoahoc,

                    BaiHocFiles = b.Bai_Hoc_Files
                              .Where(f => !f.IsDelete && f.Thoi_gian_bai_giang > TimeSpan.Zero)
                                .Select(f => new BaiHocFileDto
                                {
                                    Id = f.Id,
                                    Ten_file = f.Ten_file,
                                    Loai_file = f.Loai_file,
                                    File_path = f.File_path,
                                    File_size = f.File_size,
                                    Thoi_gian_bai_giang = f.Thoi_gian_bai_giang
                                })
                })
                .FirstOrDefaultAsync();

            return Ok(dto);
        }



        [Authorize(Roles = "admin, giáo viên")]
        [HttpPost, Route("taobaihoc")]
        public async Task<IHttpActionResult> Create([FromBody] Bai_hoc model, [FromUri(Name = "id_khoahoc")] int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // kiểm tra Khóa học tham chiếu
            var khoahoc = await _context.khoa_Hocs
                                        .Where(k => k.Id_khoahoc == id && !k.IsDelete)
                                        .FirstOrDefaultAsync();
            if (khoahoc == null)
                return BadRequest("Khóa học tham chiếu không tồn tại.");

            // lấy userId từ claim
            var ci = (ClaimsIdentity)User.Identity;
            var userIdStr = ci.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userIdStr))
                return Unauthorized();
            var userGuid = Guid.Parse(userIdStr);

            // gán audit và Id_khoahoc
            model.Id_khoahoc = id;
            model.Createby = userGuid;
            model.Updateby = userGuid;
            model.Modifyby = userGuid;
            model.Modify_Date = DateTime.UtcNow;
            model.IsDelete = false;

            _context.bai_Hocs.Add(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }



        [Authorize(Roles = "admin, giáo viên")]
        [HttpPut, Route("suabaihoc")]
        public async Task<IHttpActionResult> Update( [FromUri(Name = "id_baihoc")] int id, [FromBody] Bai_hoc model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            //if (id != model.Id_baihoc)
            //    return BadRequest("ID không khớp.");

            var exist = await _context.bai_Hocs.FindAsync(id);
            if (exist == null || exist.IsDelete)
                return NotFound();

            // lấy userId từ claim
            var ci = (ClaimsIdentity)User.Identity;
            var userIdStr = ci.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userIdStr))
                return Unauthorized();
            var userGuid = Guid.Parse(userIdStr);

            // cập nhật các trường cho phép
            exist.Stt = model.Stt;
            exist.Ten_bai_hoc = model.Ten_bai_hoc;
            exist.Mo_ta = model.Mo_ta;
            exist.Thoi_gian_bai_Hoc = model.Thoi_gian_bai_Hoc;
            exist.Updateby = userGuid;
            exist.Modifyby = userGuid;
            exist.Modify_Date = DateTime.UtcNow;

            _context.Entry(exist).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(exist);
        }


        [Authorize(Roles = "admin, giáo viên")]
        [HttpDelete, Route("xoabaihoc")]
        public async Task<IHttpActionResult> Delete([FromUri(Name = "id_baihoc")] int id)
        {
            var exist = await _context.bai_Hocs.FindAsync(id);
            if (exist == null)
                return NotFound();

            if (exist.IsDelete)
                return Content(HttpStatusCode.Conflict, "Bài học đã được xóa trước đó.");

            // lấy userId từ claim
            var ci = (ClaimsIdentity)User.Identity;
            var userIdStr = ci.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userIdStr))
                return Unauthorized();

            var userGuid = Guid.Parse(userIdStr);

            // đánh dấu xóa mềm
            exist.IsDelete = true;
            exist.Updateby = userGuid;
            exist.Modifyby = userGuid;
            exist.Modify_Date = DateTime.UtcNow;

            _context.Entry(exist).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Content(HttpStatusCode.NoContent, "Bài học đã được xóa thành công.");
        }


        [Authorize(Roles = "admin, giáo viên")]
        [HttpDelete, Route("xoabaihoc/hard")]
        public async Task<IHttpActionResult> HardDelete([FromUri(Name = "id_baihoc")] int id)
        {
          
            var exist = await _context.bai_Hocs.FindAsync(id);
            if (exist == null)
                return NotFound();

            _context.bai_Hocs.Remove(exist);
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
