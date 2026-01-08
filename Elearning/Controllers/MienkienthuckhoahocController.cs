using Elearning.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;

namespace Elearning.Controllers
{
    [RoutePrefix("api/mienkienthuckhoahoc")]
    public class MienKienThucKhoaHocController : ApiController
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();
        public MienKienThucKhoaHocController()
        {
            _context = new ApplicationDbContext();
        }

        [Authorize(Roles = "admin, giáo viên")]
        [HttpPost, Route("ganmienkienthucvaokhoahoc")]
        public async Task<IHttpActionResult> AssignMienKienThucs(
        [FromUri(Name = "id_khoahoc")] int id_khoahoc,
        [FromBody] List<int> mienIds)
        {
            if (mienIds == null)
                mienIds = new List<int>();  

            // 1. Kiểm tra Khóa học tồn tại và chưa xóa
            var khoa = await _context.khoa_Hocs
                                     .FirstOrDefaultAsync(k => k.Id_khoahoc == id_khoahoc && !k.IsDelete);
            if (khoa == null) return NotFound();

            // 2. Lấy userId
            var ci = (ClaimsIdentity)User.Identity;
            var userGuid = Guid.Parse(ci.FindFirst("userId")?.Value ?? throw new UnauthorizedAccessException());

            // 3. Lọc các miền hợp lệ
            var validMienIds = await _context.mien_Kien_Thucs
                                             .Where(m => mienIds.Contains(m.Id_mien_kien_thuc) && !m.IsDelete)
                                             .Select(m => m.Id_mien_kien_thuc)
                                             .ToListAsync();

            // 4. Lấy các liên kết hiện có
            var existingLinks = await _context.mien_Kien_Thuc_Khoa_Hocs
                                              .Where(x => x.Id_khoahoc == id_khoahoc && !x.IsDelete)
                                              .ToListAsync();

         
            // 5. xáo liên kết khi bỏ tích
            var toRemove = existingLinks
                .Where(x => !validMienIds.Contains(x.Id_mien_kien_thuc))
                .ToList();
            if (toRemove.Any())
                _context.mien_Kien_Thuc_Khoa_Hocs.RemoveRange(toRemove);

            // 6. Xác định những miền cần thêm 
            var existingIds = existingLinks.Select(x => x.Id_mien_kien_thuc).ToList();
            var toAdd = validMienIds.Except(existingIds).ToList();

            // 7. Tạo các liên kết mới
            var now = DateTime.UtcNow;
            var newLinks = toAdd.Select(mId => new Mien_Kien_thuc_Khoa_hoc
            {
                Id_khoahoc = id_khoahoc,
                Id_mien_kien_thuc = mId,
                Createby = userGuid,
                Updateby = userGuid,
                Modifyby = userGuid,
                CreateDate = now,
                IsDelete = false
            }).ToList();

            // 8. Áp dụng thay đổi
            _context.mien_Kien_Thuc_Khoa_Hocs.AddRange(newLinks);
            await _context.SaveChangesAsync();

            var addedCount = newLinks.Count;
            var removedCount = toRemove.Count;

            if (addedCount > 0 && removedCount > 0)
            {
                return Ok(new
                {
                    Added = addedCount,
                    Removed = removedCount,
                    Message = $"Cập nhật: thêm {addedCount}, bỏ {removedCount} miền kiến thức."
                });
            }
            else if (addedCount > 0)
            {
                return Ok(new
                {
                    Added = addedCount,
                    Message = $"Đã thêm {addedCount} miền kiến thức."
                });
            }
            else if (removedCount > 0)
            {
                return Ok(new
                {
                    Removed = removedCount,
                    Message = $"Đã bỏ {removedCount} miền kiến thức."
                });
            }
            else
            {
                return Ok(new
                {
                    Message = "Không có thay đổi nào."
                });
            }
        }


        
        [HttpGet, Route("Danhsachmienkienthuccuakhoahoc")]
        public async Task<IHttpActionResult> Getmienkienthuc_khoahoc()
        {
            // Lấy về all miền và các khóa đã gán
            var data = await _context.mien_Kien_Thuc_Khoa_Hocs
                .Where(x => !x.IsDelete)
                .GroupBy(x => x.Id_mien_kien_thuc)
                .Select(g => new
                {
                    Id_mien_kien_thuc = g.Key,
                    CourseIds = g.Select(x => x.Id_khoahoc).Distinct().ToList()
                })
                .ToListAsync();

            return Ok(data);
        }






        protected override void Dispose(bool disposing)
        {
            if (disposing) _context.Dispose();
            base.Dispose(disposing);
        }
    }
}
