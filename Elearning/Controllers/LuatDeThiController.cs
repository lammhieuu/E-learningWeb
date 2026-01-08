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
    [RoutePrefix("api/luatdethi")]
    public class LuatDeThiController : ApiController
    {
        private readonly ApplicationDbContext _context;

        public LuatDeThiController()
        {
            _context = new ApplicationDbContext();
        }
        [HttpPost, Route("resetluat/{id_dethi}")]
        public async Task<IHttpActionResult> ResetLuat(int id_dethi)
        {
            // 1. Lấy luật
            var rule = await _context.luat_De_This
                .FirstOrDefaultAsync(l => l.Id_dethi == id_dethi);
            if (rule == null)
                return NotFound();

            // 2. Gán về null
            rule.SlDe = null;
            rule.SlBinhThuong = null;
            rule.SlKho = null;

            // 3. Cập nhật metadata
            var userGuid = Guid.Parse(((ClaimsIdentity)User.Identity)
                                       .FindFirst("userId")?.Value
                                       ?? Guid.Empty.ToString());
            rule.Updateby = userGuid;
            rule.Modifyby = userGuid;
            rule.Modify_Date = DateTime.UtcNow;

            // 4. Lưu vào DB
            await _context.SaveChangesAsync();
            return StatusCode(HttpStatusCode.NoContent);
        }
        [HttpPost, Route("them")]
        public async Task<IHttpActionResult> TaoLuatDeThi([FromBody] TaoLuatDto dto)
        {
            if (dto == null || dto.Id_dethi <= 0)
                return BadRequest("Dữ liệu không hợp lệ.");

            // Kiểm tra đã có luật chưa
            var existing = await _context.luat_De_This
                .FirstOrDefaultAsync(l => l.Id_dethi == dto.Id_dethi);
            if (existing != null)
                return BadRequest("Đề thi này đã được cấu hình luật.");

            // Lấy userId từ token
            var ci = (ClaimsIdentity)User.Identity;
            if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            // Tạo luật mới
            var rule = new Luat_de_thi
            {
                Id_dethi = dto.Id_dethi,
                SlDe = dto.SlDe,
                SlBinhThuong = dto.SlBinhThuong,
                SlKho = dto.SlKho,
                KetQuaDat = (double)dto.KetQuaDat,
                Createby = userGuid,
                Modifyby = userGuid,
                Modify_Date = DateTime.UtcNow
            };

            _context.luat_De_This.Add(rule);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Thêm luật đề thi thành công.",
                rule.Id_dethi,
                rule.SlDe,
                rule.SlBinhThuong,
                rule.SlKho,
                rule.KetQuaDat
            });
        }
        public class TaoLuatDto
        {
            public int Id_dethi { get; set; }
            public int? SlDe { get; set; }
            public int? SlBinhThuong { get; set; }
            public int? SlKho { get; set; }
            public decimal KetQuaDat { get; set; }
        }

    }

}
