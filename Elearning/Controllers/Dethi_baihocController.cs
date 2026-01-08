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
using System.ComponentModel.DataAnnotations;

namespace Elearning.Controllers
{
    [RoutePrefix("api/dethi_baihoc")] 
    public class Dethi_baihocController : ApiController
    {
        private readonly ApplicationDbContext _context;

        public Dethi_baihocController()
        {
            _context = new ApplicationDbContext();
        }
        // danh sách all
        [Authorize(Roles = "admin, giáo viên")]
        [HttpGet, Route("danhsachdethibaihoc")]
        public async Task<IHttpActionResult> GetAll()
        {
            var list = await _context.dethi_Baihocs
                .Where(x => !x.IsDelete)
                .Include(x => x.Bai_Hoc)
                .ToListAsync();
            return Ok(list);
        }
        [Authorize(Roles = "admin, giáo viên")]
        [HttpPost, Route("taotenbaithibaihoc")]
        public async Task<IHttpActionResult> Create([FromUri(Name = "id_baihoc")] int id_baihoc, [FromBody] Dethi_baihoc model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Lấy userId từ Claims
            var identity = User.Identity as ClaimsIdentity;
            if (!Guid.TryParse(identity?.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            // Gán khóa ngoại bài học từ URI
            model.Id_baihoc = id_baihoc;
            model.Createby = userGuid;
            model.Modify_Date = DateTime.UtcNow;
            model.IsDelete = false;

            _context.dethi_Baihocs.Add(model);
            await _context.SaveChangesAsync();

            // Trả về chính model vừa tạo
            return Ok(model);
        }
        [Authorize(Roles = "admin, giáo viên")]
        [HttpPut, Route("suabaithiquizz")]
        public async Task<IHttpActionResult> Update([FromUri(Name = "id_dethi")] int id_dethi,
                                                   [FromBody] Dethi_baihoc model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
           

            var existing = await _context.dethi_Baihocs.FindAsync(id_dethi);
            if (existing == null || existing.IsDelete)
                return NotFound();
            // Lấy userId từ Claims
            var identity = User.Identity as ClaimsIdentity;
            if (!Guid.TryParse(identity?.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            // Cập nhật các trường
            existing.Ten_de_thi = model.Ten_de_thi;
            existing.Mo_ta = model.Mo_ta;
            existing.Thoi_gian_de_thi = model.Thoi_gian_de_thi;
            existing.Dieu_kien_thi = model.Dieu_kien_thi;

            existing.Updateby = userGuid;
            existing.Modify_Date = DateTime.UtcNow;

            _context.Entry(existing).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(existing);
        }
        [Authorize(Roles = "admin, giáo viên")]
        [HttpDelete, Route("xoamem/{id_dethi:int}")]
        public async Task<IHttpActionResult> SoftDelete([FromUri(Name = "id_dethi")] int id_dethi)
        {
            var existing = await _context.dethi_Baihocs.FindAsync(id_dethi);
            if (existing == null)
                return NotFound();

            if (existing.IsDelete)
                return BadRequest("Đề thi này đã bị xóa trước đó.");

            // Lấy userId từ Claims
            var identity = User.Identity as ClaimsIdentity;
            if (!Guid.TryParse(identity?.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            existing.IsDelete = true;
            existing.Updateby = userGuid;
            existing.Modifyby = userGuid;
            existing.Modify_Date = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Xóa mềm đề thi thành công", id = id_dethi });
        }


        [Authorize(Roles = "admin")]
        [HttpDelete, Route("xoacung/{id_dethi:int}")]
        public async Task<IHttpActionResult> HardDelete([FromUri(Name = "id_dethi")] int id_dethi)
        {
            var existing = await _context.dethi_Baihocs.FindAsync(id_dethi);
            if (existing == null)
                return NotFound();

            _context.dethi_Baihocs.Remove(existing);
            await _context.SaveChangesAsync();

            return Ok();
        }


        public class TaoTuDongRequest
        {
            public int Id_dethi { get; set; }
            public int Soluong { get; set; }
            public List<int> MienIds { get; set; }
        }


        // lấy câu hỏi tự động
        [Authorize(Roles = "admin, giáo viên")]
        [HttpPost, Route("laytudong")]
        public async Task<IHttpActionResult> Tao_tu_dongcauhoi_dethi_baihoc(
    [FromUri(Name = "id_dethi")] int id_dethi,
    [FromUri(Name = "soluong")] int soluong,
    [FromUri(Name = "mienIds")] List<int> mienIds)
        {
            // Kiểm tra đề thi
            var deThi = await _context.dethi_Baihocs.FindAsync(id_dethi);
            if (deThi == null || deThi.IsDelete)
                return NotFound();

            // Lấy userId
            var userGuid = (User.Identity as ClaimsIdentity)?.FindFirst("userId")?.Value;
            if (!Guid.TryParse(userGuid, out var guid))
                return Unauthorized();

            // Lấy pool câu hỏi lọc theo miền (nếu có)
            var query = _context.ngan_Hang_Cau_Hois
                .Where(q => !q.IsDelete)
                .Include(q => q.Dap_An_Ngan_Hang_Cau_Hois)
                .Include(q => q.Mien_Kien_thuc_Cau_Hois);

            if (mienIds != null && mienIds.Any())
            {
                query = query.Where(q => q.Mien_Kien_thuc_Cau_Hois
                    .Any(mk => mienIds.Contains(mk.Id)));
            }

            // Lấy list và chọn ngẫu nhiên
            var bank = await query.ToListAsync();
            if (bank.Count < soluong)
                return BadRequest($"Chỉ có {bank.Count} câu hỏi phù hợp, không thể lấy {soluong}.");

            var rnd = new Random();
            var selected = bank.OrderBy(_ => rnd.Next()).Take(soluong).ToList();

            using (var tx = _context.Database.BeginTransaction())
            {
                try
                {
                    foreach (var q in selected)
                    {
                        // Tạo câu hỏi dethi cùng con (đáp án + miền)
                        var cd = new Cauhoi_dethi_baihoc
                        {
                            Noi_dung = q.Noi_dung,
                            Doi_tuong = q.Doi_tuong,
                            Do_kho_cau_hoi = q.Do_kho_cau_hoi,
                            Ghi_chu = q.Ghi_chu,
                            Diem = q.Diem,
                            Loai_tra_loi = q.Loai_tra_loi,
                            Id_dethi = id_dethi,
                            Createby = guid,
                            Modify_Date = DateTime.UtcNow,
                            IsDelete = false,
                            Dapan_Dethi_Baihocs = q.Dap_An_Ngan_Hang_Cau_Hois
                                .Where(a => !a.IsDelete)
                                .Select((ans, idx) => new Dapan_dethi_baihoc
                                {
                                    Thu_tu_dap_an = idx + 1,
                                    Noi_dung = ans.Noi_dung,
                                    La_dap_an = ans.La_dap_an,
                                    Createby = guid,
                                    Modify_Date = DateTime.UtcNow,
                                    IsDelete = false,
                                    UserID = guid
                                }).ToList(),
                            Mien_Kien_Thuc_Cauhoi_Dethi_Baihocs = q.Mien_Kien_thuc_Cau_Hois
                                .Select(mk => new Mien_kien_thuc_cauhoi_dethi_baihoc
                                {
                                    Id_mien_kien_thuc = mk.Id,
                                    Createby = guid,
                                    CreateDate = DateTime.UtcNow,
                                    IsDelete = false
                                }).ToList()
                        };

                        _context.cauhoi_Dethi_Baihocs.Add(cd);
                    }

                    // Lưu đồng loạt
                    await _context.SaveChangesAsync();
                    tx.Commit();

                    return Ok(new { Message = $"Đã thêm {selected.Count} câu hỏi tự động vào đề thi {id_dethi}" });
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }



        [Authorize(Roles = "admin, giáo viên")]
        [HttpPost, Route("Themtaycauhoi_dethi_baihoc")]
        public async Task<IHttpActionResult> Taotay_cauhoi_dethi_baihoc(
            [FromUri(Name = "id_dethi")] int id_dethi,
            [FromBody] List<int> questionIds)
        {
            // Kiểm tra đề thi
            var deThi = await _context.dethi_Baihocs.FindAsync(id_dethi);
            if (deThi == null || deThi.IsDelete) return NotFound();

            // Lấy userId
            var userGuid = (User.Identity as ClaimsIdentity)?.FindFirst("userId")?.Value;
            if (!Guid.TryParse(userGuid, out var guid)) return Unauthorized();

            // Lấy list câu hỏi từ ngân hàng, include đáp án và miền
            var bankQuestions = await _context.ngan_Hang_Cau_Hois
                .Where(q => questionIds.Contains(q.Id_cauhoi) && !q.IsDelete)
                .Include(q => q.Dap_An_Ngan_Hang_Cau_Hois)
                .Include(q => q.Mien_Kien_thuc_Cau_Hois)
                .ToListAsync();

            if (!bankQuestions.Any())
                return BadRequest("Không tìm thấy câu hỏi phù hợp.");

            int added = 0;
            using (var tx = _context.Database.BeginTransaction())
            {
                try
                {
                    foreach (var q in bankQuestions)
                    {
                        // Tạo câu hỏi dethi
                        var cd = new Cauhoi_dethi_baihoc
                        {
                            Noi_dung = q.Noi_dung,
                            Doi_tuong = q.Doi_tuong,
                            Do_kho_cau_hoi = q.Do_kho_cau_hoi,
                            Ghi_chu = q.Ghi_chu,
                            Diem = q.Diem,
                            Loai_tra_loi = q.Loai_tra_loi,
                            Id_dethi = id_dethi,
                            Createby = guid,
                            Modify_Date = DateTime.UtcNow,
                            IsDelete = false
                        };
                        _context.cauhoi_Dethi_Baihocs.Add(cd);
                        await _context.SaveChangesAsync();

                        // Tạo đáp án dethi
                        foreach (var ans in q.Dap_An_Ngan_Hang_Cau_Hois.Where(a => !a.IsDelete))
                        {
                            _context.dapan_Dethi_Baihocs.Add(new Dapan_dethi_baihoc
                            {
                                Thu_tu_dap_an = ans.Thu_tu_dap_an,
                                Noi_dung = ans.Noi_dung,
                                La_dap_an = ans.La_dap_an,
                                Id_cauhoi = cd.Id_cauhoi,
                                Createby = guid,
                                Modify_Date = DateTime.UtcNow,
                                IsDelete = false,
                                UserID = guid
                            });
                        }

                        // Tạo miền kiến thức dethi
                        foreach (var mk in q.Mien_Kien_thuc_Cau_Hois)
                        {
                            _context.mien_Kien_Thuc_Cauhoi_Dethi_Baihocs.Add(new Mien_kien_thuc_cauhoi_dethi_baihoc
                            {
                                Id_cauhoi = cd.Id_cauhoi,
                                Id_mien_kien_thuc = mk.Id,
                                Createby = guid,
                                CreateDate = DateTime.UtcNow,
                                IsDelete = false
                            });
                        }

                        await _context.SaveChangesAsync();
                        added++;
                    }
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }

            return Ok(new { Message = $"Đã thêm {added} câu hỏi vào đề thi {id_dethi}" });
        }
        // tạo câu hỏi bằng tay
        public class ManualCauHoiDto
        {
            [Required]
            public string NoiDung { get; set; }
            public string DoiTuong { get; set; }
            [Required]
            public Do_kho_cau_hoi DoKho { get; set; }
            public string GhiChu { get; set; }
            [Required]
            public int Diem { get; set; }
            [Required]
            public LoaiTraLoi LoaiTraLoi { get; set; }
            [Required]
            public List<AnswerDto_baithi> DapAn { get; set; }
            public List<int> MienIds { get; set; }
        }

        public class AnswerDto_baithi
        {
            [Required]
            public int ThuTu { get; set; }
            [Required]
            public string NoiDung { get; set; }
            public bool LaDapAn { get; set; }
        }
        public class DethiBaihocController : ApiController
        {
            private readonly ApplicationDbContext _context;
            public DethiBaihocController() => _context = new ApplicationDbContext();

            // POST: api/dethi_baihoc/taotay_taocauhoi_dethi?id_dethi={id}
            [Authorize(Roles = "admin, giáo viên")]
            [HttpPost, Route("taotay_taocauhoi_dethi")]
            public async Task<IHttpActionResult> CreateManualFull(
                [FromUri(Name = "id_dethi")] int id_dethi,
                [FromBody] ManualCauHoiDto dto)
            {
                var deThi = await _context.dethi_Baihocs.FindAsync(id_dethi);
                if (deThi == null || deThi.IsDelete)
                    return NotFound();

                var userGuid = (User.Identity as ClaimsIdentity)?.FindFirst("userId")?.Value;
                if (!Guid.TryParse(userGuid, out var guid))
                    return Unauthorized();

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                using (var tx = _context.Database.BeginTransaction())
                {
                    try
                    {
                        // Tạo câu hỏi dethi
                        var cd = new Cauhoi_dethi_baihoc
                        {
                            Noi_dung = dto.NoiDung,
                            Doi_tuong = dto.DoiTuong,
                            Do_kho_cau_hoi = dto.DoKho,
                            Ghi_chu = dto.GhiChu,
                            Diem = dto.Diem,
                            Loai_tra_loi = dto.LoaiTraLoi,
                            Id_dethi = id_dethi,
                            Createby = guid,
                            Modify_Date = DateTime.UtcNow,
                            IsDelete = false
                        };
                        _context.cauhoi_Dethi_Baihocs.Add(cd);
                        await _context.SaveChangesAsync();

                        // Tạo đáp án với thứ tự tự động từ 1
                        int order = 1;
                        foreach (var ans in dto.DapAn)
                        {
                            _context.dapan_Dethi_Baihocs.Add(new Dapan_dethi_baihoc
                            {
                                Thu_tu_dap_an = order++,
                                Noi_dung = ans.NoiDung,
                                La_dap_an = ans.LaDapAn,
                                Id_cauhoi = cd.Id_cauhoi,
                                Createby = guid,
                                Modify_Date = DateTime.UtcNow,
                                IsDelete = false,
                                UserID = guid
                            });
                        }

                        // Tạo miền kiến thức
                        if (dto.MienIds != null)
                        {
                            foreach (var mkId in dto.MienIds)
                            {
                                _context.mien_Kien_Thuc_Cauhoi_Dethi_Baihocs.Add(new Mien_kien_thuc_cauhoi_dethi_baihoc
                                {
                                    Id_cauhoi = cd.Id_cauhoi,
                                    Id_mien_kien_thuc = mkId,
                                    Createby = guid,
                                    CreateDate = DateTime.UtcNow,
                                    IsDelete = false
                                });
                            }
                        }

                        await _context.SaveChangesAsync();
                        tx.Commit();

                        return Ok(new { Message = $"Tạo thành công câu hỏi vào đề thi {id_dethi}", CauHoiId = cd.Id_cauhoi });
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _context.Dispose();
            base.Dispose(disposing);
        }
    }


    
}
