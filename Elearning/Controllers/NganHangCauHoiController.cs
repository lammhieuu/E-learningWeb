using Elearning.Models;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;
using System.Drawing;
using System.IO;
using System.Net.Http.Headers;
using OfficeOpenXml.Style;

namespace Elearning.Controllers
{
    [RoutePrefix("api/nganhangcauhoi")]
    public class NganHangCauHoiController : ApiController
    {
        private readonly ApplicationDbContext _context;

        public NganHangCauHoiController()
        {
            _context = new ApplicationDbContext();
        }

        // GET api/lophoc/xemdanhsach ngân hàng câu hỏi của khóa học
        [Authorize(Roles = "admin, giáo viên")]
        [HttpGet, Route("danhsachcauhoi")]
        public async Task<IHttpActionResult> GetAll([FromUri(Name = "id_khoahoc")] int id_khoahoc)
        {
            var list = await _context.ngan_Hang_Cau_Hois
                 .Where(q => !q.IsDelete
                    && q.Id_khoahoc == id_khoahoc)
                .Include(q => q.Mien_Kien_thuc_Cau_Hois.Select(m => m.MienKienThuc))
                .Select(q => new
                {
                    q.Id_cauhoi,
                    q.Noi_dung,
                    q.Doi_tuong,
                    DoKho = q.Do_kho_cau_hoi,
                    GhiChu = q.Ghi_chu,
                    q.Diem,
                    LoaiTraLoi = q.Loai_tra_loi,

                    // Mảng miền kiến thức của câu hỏi
                    MienKienThuc = q.Mien_Kien_thuc_Cau_Hois
                        .Where(m => !m.IsDelete)
                        .Select(m => new
                        {
                            m.Id_mien_kien_thuc,
                            TenMienKienThuc = m.MienKienThuc.Ten_mien_kien_thuc
                        })
                        .ToList()
                })
                .ToListAsync();

            return Ok(list);
        }

        // trả về câu hỏi và dáp ná
        [Authorize(Roles = "admin, giáo viên")]
        [HttpGet, Route("laycauhoivadapandung")]
        public async Task<IHttpActionResult> GetCauHoiWithAnswers([FromUri(Name = "id_cauhoi")] int id)
        {
            // 1) Truy vấn câu hỏi, eager-load đáp án và miền kiến thức
            var cauHoi = await _context.ngan_Hang_Cau_Hois
                .Include(q => q.Dap_An_Ngan_Hang_Cau_Hois)
                .Include(q => q.Mien_Kien_thuc_Cau_Hois.Select(m => m.MienKienThuc))
                .FirstOrDefaultAsync(q => q.Id_cauhoi == id && !q.IsDelete);

            if (cauHoi == null)
                return NotFound();

            // 2) Dựng object trả về (DTO)
            var result = new
            {
                cauHoi.Id_cauhoi,
                cauHoi.Noi_dung,
                cauHoi.Doi_tuong,
                DoKho = cauHoi.Do_kho_cau_hoi,
                GhiChu = cauHoi.Ghi_chu,
                cauHoi.Diem,
                LoaiTraLoi = cauHoi.Loai_tra_loi,
                DapAn = cauHoi.Dap_An_Ngan_Hang_Cau_Hois
                    .Where(a => !a.IsDelete)
                    .OrderBy(a => a.Thu_tu_dap_an)
                    .Select(a => new
                    {
                        a.Id,
                        a.Thu_tu_dap_an,
                        a.Noi_dung,
                        a.La_dap_an
                    })
                    .ToList(),
                    MienKienThuc = cauHoi.Mien_Kien_thuc_Cau_Hois
                    .Where(m => !m.IsDelete)
                    .Select(m => new
                    {
                        m.Id_mien_kien_thuc,
                        TenMienKienThuc = m.MienKienThuc.Ten_mien_kien_thuc

                    })
                    .ToList()
            };

            return Ok(result);
        }



        // GET api/lophoc/xemdanhsachxoamem
        //[Authorize(Roles = "admin")]
        //[HttpGet, Route("danhsachcauhoi/daxoa")]
        //public async Task<IHttpActionResult> GetAllDelete()
        //{
        //    var list = await _context.lop_Hocs
        //                             .Where(l => l.IsDelete == true)
        //                             .ToListAsync();
        //    return Ok(list);
        //}

        [Authorize(Roles = "admin, giáo viên")]
        [HttpGet, Route("layloaitraloi")]
        public IHttpActionResult GetLoaiTraLoi()
        {
            var list = Enum.GetValues(typeof(LoaiTraLoi))
                .Cast<LoaiTraLoi>()
                .Select(e => new {
                    Id = (int)e,
                    Name = e.GetType()
                             .GetMember(e.ToString())
                             .First()
                             .GetCustomAttribute<DisplayAttribute>()?
                             .Name ?? e.ToString()
                });
            return Ok(list);
        }

        [Authorize(Roles = "admin, giáo viên")]
        [HttpGet, Route("laydokhocauhoi")]
        public IHttpActionResult GetDokhoCauHoi()
        {
            var list = Enum.GetValues(typeof(Do_kho_cau_hoi))
                .Cast<Do_kho_cau_hoi>()
                .Select(e => new {
                    Id = (int)e,
                    Name = e.GetType()
                             .GetMember(e.ToString())
                             .First()
                             .GetCustomAttribute<DisplayAttribute>()?
                             .Name ?? e.ToString()
                });
            return Ok(list);
        }


        //[Authorize(Roles = "admin, giáo viên" )]
        //[HttpPost, Route("taocauhoi")]
        //public async Task<IHttpActionResult> Create([FromBody] Ngan_hang_cau_hoi model)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    // Lấy userId từ claim đính kèm
        //    var ci = (ClaimsIdentity)User.Identity;
        //    var userId = ci.FindFirst("userId")?.Value;
        //    if (string.IsNullOrEmpty(userId))
        //        return Unauthorized();

        //    //model.UserID = Guid.Parse(userId);
        //    model.Updateby = Guid.Parse(userId);
        //    model.Createby = Guid.Parse(userId);
        //    model.Modifyby = Guid.Parse(userId);


        //    model.Modify_Date = DateTime.UtcNow;
        //    model.IsDelete = false;

        //    _context.ngan_Hang_Cau_Hois.Add(model);
        //    await _context.SaveChangesAsync();

        //    return Ok(model);
        //}
        [Authorize(Roles = "admin, giáo viên")]
        [HttpPost]
        [Route("taocauhoivadapan")]
        public async Task<IHttpActionResult> CreateCauHoiWithAnswers([FromUri] int id_khoahoc, [FromBody] CreateCauHoiWithAnswersDto dto)
        {
            // 0. Validate & lấy userGuid
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!TryGetUserGuid(out var userGuid))
                return Unauthorized();

            var now = DateTime.UtcNow;

            // 1. Thêm câu hỏi trước, EF sẽ sinh Id_cauhoi
            var cauHoi = new Ngan_hang_cau_hoi
            {
                Noi_dung = dto.NoiDung,
                Doi_tuong = dto.DoiTuong,
                Do_kho_cau_hoi = dto.DoKho,
                Ghi_chu = dto.GhiChu,
                Diem = dto.Diem,
                Loai_tra_loi = dto.LoaiTraLoi,
                Id_khoahoc = id_khoahoc,
                UserID = userGuid,
                Createby = userGuid,
                Updateby = userGuid,
                Modifyby = userGuid,
                Modify_Date = now,
                IsDelete = false
            };
            _context.ngan_Hang_Cau_Hois.Add(cauHoi);

            await _context.SaveChangesAsync();
            

            await _context.SaveChangesAsync();


            // 2. Thêm đáp án (nếu có)
            if (dto.DapAn != null && dto.DapAn.Any())
            {
                var answers = dto.DapAn.Select((a, i) => new Dap_an_ngan_hang_cau_hoi
                {
                    Id_cauhoi = cauHoi.Id_cauhoi,
                    Thu_tu_dap_an = i + 1,
                    Noi_dung = a.NoiDung,
                    La_dap_an = a.LaDapAn,
                    UserID = userGuid,
                    Createby = userGuid,
                    Updateby = userGuid,
                    Modifyby = userGuid,
                    Modify_Date = now,
                    IsDelete = false
                });
                _context.dap_An_Ngan_Hang_Cau_Hois.AddRange(answers);
            }

            // 3. Thêm mapping miền kiến thức (nếu có)
            if (dto.IdMienKienThuc != null && dto.IdMienKienThuc.Any())
            {
                var mappings = dto.IdMienKienThuc.Select(id => new Mien_kien_thuc_cau_hoi
                {
                    Id_cauhoi = cauHoi.Id_cauhoi,
                    Id_mien_kien_thuc = id,
                    Createby = userGuid,
                    Updateby = userGuid,
                    Modifyby = userGuid,
                    CreateDate = now,
                    IsDelete = false
                });
                _context.mien_Kien_Thuc_Cau_Hois.AddRange(mappings);
            }


            // 4. Lưu tất cả bản ghi con
            await _context.SaveChangesAsync();



            // 5. Trả về kết quả
            var result = await _context.ngan_Hang_Cau_Hois
                .Where(q => q.Id_cauhoi == cauHoi.Id_cauhoi)
                .Select(q => new {
                    q.Id_cauhoi,
                    q.Noi_dung,
                    q.Doi_tuong,
                    q.Do_kho_cau_hoi,
                    q.Ghi_chu,
                    q.Diem,
                    q.Loai_tra_loi,
                    Answers = q.Dap_An_Ngan_Hang_Cau_Hois
                        .Where(a => !a.IsDelete)
                        .OrderBy(a => a.Thu_tu_dap_an)
                        .Select(a => new { a.Id, a.Thu_tu_dap_an, a.Noi_dung, a.La_dap_an })
                        .ToList(),
                    MienKienThuc = q.Mien_Kien_thuc_Cau_Hois
                        .Where(m => !m.IsDelete)
                        .Select(m => m.Id_mien_kien_thuc)
                        .ToList()
                })
                .FirstOrDefaultAsync();

            return Ok(result);
        }

        public class UpdateCauHoiWithAnswersDto_nhch
        {
            //[Required]
            //public int IdCauHoi { get; set; }
            [Required] public string NoiDung { get; set; }
            public string DoiTuong { get; set; }
            [Required] public Do_kho_cau_hoi DoKho { get; set; }
            public string GhiChu { get; set; }
            [Required] public int Diem { get; set; }
            [Required] public LoaiTraLoi LoaiTraLoi { get; set; }

            public List<AnswerDto_nhch> DapAn { get; set; }
            public List<MappingDto_nhch> Mappings { get; set; }

            public class AnswerDto_nhch
            {
                [Required] public int Id { get; set; }          
                [Required] public string NoiDung { get; set; }
                public bool LaDapAn { get; set; }
            }

            public class MappingDto_nhch
            {
                [Required] public int Id { get; set; }          
                [Required] public int IdMienKienThuc { get; set; }
            }
        }
        [Authorize(Roles = "admin, giáo viên")]
        [HttpPut, Route("capnhatcauhoivd")]
        public async Task<IHttpActionResult> UpdateCauHoiWithAnswers([FromUri] int idCauHoi, [FromBody] UpdateCauHoiWithAnswersDto_nhch dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!TryGetUserGuid(out var userGuid))
                return Unauthorized();
            var now = DateTime.UtcNow;

            // Load question kèm Answers & Mappings
            var cauHoi = await _context.ngan_Hang_Cau_Hois
                               .Include(q => q.Dap_An_Ngan_Hang_Cau_Hois)
                               .Include(q => q.Mien_Kien_thuc_Cau_Hois)
                               .FirstOrDefaultAsync(q => q.Id_cauhoi == idCauHoi && !q.IsDelete);
            if (cauHoi == null)
                return NotFound();

            // Cập nhật trường của câu hỏi
            cauHoi.Noi_dung = dto.NoiDung;
            cauHoi.Doi_tuong = dto.DoiTuong;
            cauHoi.Do_kho_cau_hoi = dto.DoKho;
            cauHoi.Ghi_chu = dto.GhiChu;
            cauHoi.Diem = dto.Diem;
            cauHoi.Loai_tra_loi = dto.LoaiTraLoi;
            cauHoi.Updateby = userGuid;
            cauHoi.Modify_Date = now;

            // Cập nhật từng đáp án
            for (int i = 0; i < dto.DapAn.Count; i++)
            {
                var aDto = dto.DapAn[i];
                var ans = cauHoi.Dap_An_Ngan_Hang_Cau_Hois
                    .FirstOrDefault(a => a.Id == aDto.Id);
                if (ans == null)
                    return BadRequest($"Answer Id={aDto.Id} không tồn tại.");

                ans.Noi_dung = aDto.NoiDung;
                ans.La_dap_an = aDto.LaDapAn;
                ans.Thu_tu_dap_an = i + 1;      
                ans.Updateby = userGuid;
                ans.Modify_Date = now;
            }

            // Cập nhật từng mapping miền kiến thức
            foreach (var mDto in dto.Mappings)
            {
                var map = cauHoi.Mien_Kien_thuc_Cau_Hois
                    .FirstOrDefault(m => m.Id == mDto.Id);
                if (map == null)
                    return BadRequest($"Mapping Id={mDto.Id} không tồn tại.");
                map.Id_mien_kien_thuc = mDto.IdMienKienThuc;
                map.Updateby = userGuid;
                map.Modifyby = userGuid;
                map.CreateDate = now;
            }

            await _context.SaveChangesAsync();

            // Trả về lại đối tượng đã update
            return Ok(new
            {
                cauHoi.Id_cauhoi,
                cauHoi.Noi_dung,
                Answers = cauHoi.Dap_An_Ngan_Hang_Cau_Hois
                        .OrderBy(a => a.Thu_tu_dap_an)
                        .Select(a => new { a.Id, a.Noi_dung, a.La_dap_an }),
                            Mappings = cauHoi.Mien_Kien_thuc_Cau_Hois
                        .Select(m => new { m.Id, m.Id_mien_kien_thuc })
            });
        }



        // Hàm helper lấy GUID user
        private bool TryGetUserGuid(out Guid userGuid)
        {
            userGuid = Guid.Empty;
            var ci = (ClaimsIdentity)User.Identity;
            var raw = ci.FindFirst("userId")?.Value;
            return Guid.TryParse(raw, out userGuid);
        }

       





        [Authorize(Roles = "admin, giáo viên")]
        [HttpPut, Route("suacauhoi")]
        public async Task<IHttpActionResult> Update([FromUri(Name = "id_cauhoi")] int id, [FromBody] Ngan_hang_cau_hoi model)

        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Lấy userId từ claim
            var ci = (ClaimsIdentity)User.Identity;
            var userIdValue = ci.FindFirst("userId")?.Value;
            if (!Guid.TryParse(userIdValue, out var userGuid))
                return Unauthorized();

            // Tìm bản ghi
            var exist = await _context.ngan_Hang_Cau_Hois.FindAsync(id);
            if (exist == null || exist.IsDelete)
                return NotFound();

            // Cập nhật các trường cho phép
            exist.Noi_dung = model.Noi_dung;
            exist.Doi_tuong = model.Doi_tuong;
            exist.Ghi_chu = model.Ghi_chu;
            exist.Diem = model.Diem;
            exist.Loai_tra_loi = model.Loai_tra_loi;
            exist.Do_kho_cau_hoi = model.Do_kho_cau_hoi;
                                                    
            // Audit
            exist.Updateby = userGuid;
            exist.Modifyby = userGuid;
            exist.Modify_Date = DateTime.UtcNow;

            _context.Entry(exist).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(exist);
        }

        [Authorize(Roles = "admin, giáo viên")]
        [HttpDelete, Route("xoacauhoi")]
        public async Task<IHttpActionResult> Delete([FromUri(Name = "id_cauhoi")] int id)
        {
            // Lấy userId từ claim
            var ci = (ClaimsIdentity)User.Identity;
            var userIdValue = ci.FindFirst("userId")?.Value;
            if (!Guid.TryParse(userIdValue, out var userGuid))
                return Unauthorized();

            var exist = await _context.ngan_Hang_Cau_Hois.FindAsync(id);

            if (exist == null)
                return NotFound();

            if (exist.IsDelete)
                return BadRequest("Câu hỏi này đã bị xóa trước đó.");

            // Soft-delete
            exist.IsDelete = true;
            exist.Updateby = userGuid;
            exist.Modifyby = userGuid;
            exist.Modify_Date = DateTime.UtcNow;

            _context.Entry(exist).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã xóa câu hỏi thành công." });
        }

        [Authorize(Roles = "admin, giáo viên")]
        [HttpDelete, Route("xoacauhoi/hard")]
        public async Task<IHttpActionResult> HardDelete([FromUri(Name = "id_cauhoi")] int id)
        {
            // Lấy userId từ claim
            var ci = (ClaimsIdentity)User.Identity;
            var userIdValue = ci.FindFirst("userId")?.Value;
            if (!Guid.TryParse(userIdValue, out var userGuid))
                return Unauthorized();

            var exist = await _context.ngan_Hang_Cau_Hois.FindAsync(id);
            if (exist == null)
                return NotFound();

            _context.ngan_Hang_Cau_Hois.Remove(exist);
            await _context.SaveChangesAsync();

            return StatusCode(HttpStatusCode.NoContent);
        }

        //[Authorize(Roles = "admin, giáo viên")]
        //[HttpPost]
        //[Route("import_nganhangcauhoi")]
        //public async Task<IHttpActionResult> ImportExcel()
        //{
        //    ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

        //    // 1. Kiểm tra xem có file multipart
        //    if (!Request.Content.IsMimeMultipartContent())
        //        return BadRequest("Unsupported media type");

        //    // 2. Đọc file từ multipart vào bộ đệm
        //    var provider = new MultipartMemoryStreamProvider();
        //    await Request.Content.ReadAsMultipartAsync(provider);
        //    var fileContent = provider.Contents
        //        .FirstOrDefault(c => c.Headers.ContentDisposition != null &&
        //                             !string.IsNullOrEmpty(c.Headers.ContentDisposition.FileName));
        //    if (fileContent == null)
        //        return BadRequest("Chưa upload file");

        //    // 2a. Kiểm tra định dạng file (chỉ hỗ trợ .xls, .xlsx)
        //    var fileName = fileContent.Headers.ContentDisposition.FileName.Trim('"');
        //    var ext = Path.GetExtension(fileName).ToLowerInvariant();
        //    if (ext != ".xlsx" && ext != ".xls")
        //        return BadRequest("Chỉ hỗ trợ định dạng .xls và .xlsx");

        //    // 3. Lấy userGuid từ Claim
        //    var ci = (ClaimsIdentity)User.Identity;
        //    var userIdValue = ci.FindFirst("userId")?.Value;
        //    if (!Guid.TryParse(userIdValue, out var userGuid))
        //        return Unauthorized();

        //    // 4. Mở file Excel bằng EPPlus
        //    using (var stream = await fileContent.ReadAsStreamAsync())
        //    using (var package = new ExcelPackage(stream))
        //    {
        //        var ws = package.Workbook.Worksheets["ImportQ&A"];
        //        if (ws == null)
        //            return BadRequest("Không tìm thấy sheet 'ImportQ&A'.");

        //        int row = 2;
        //        while (row <= ws.Dimension.End.Row)
        //        {
        //            // 1) Nếu cột 1 trống, bỏ qua
        //            var qText = ws.Cells[row, 1].Text?.Trim();
        //            if (string.IsNullOrEmpty(qText))
        //            {
        //                row++;
        //                continue;
        //            }

        //            // 2) Tạo câu hỏi mới
        //            var question = new Ngan_hang_cau_hoi
        //            {
        //                Noi_dung = qText,
        //                Doi_tuong = ws.Cells[row, 2].Text,
        //                Ghi_chu = ws.Cells[row, 3].Text,
        //                Diem = int.Parse(ws.Cells[row, 4].Text),
        //                Loai_tra_loi = typeof(LoaiTraLoi).GetFields(BindingFlags.Public | BindingFlags.Static)
        //                    .Select(f => new { Field = f, Attr = f.GetCustomAttribute<DisplayAttribute>() })
        //                    .FirstOrDefault(x => x.Attr != null && x.Attr.Name == ws.Cells[row, 5].Text.Trim())
        //                    ?.Field.GetValue(null) is LoaiTraLoi lt ? lt : LoaiTraLoi.MotDapAn,

        //                Do_kho_cau_hoi = typeof(Do_kho_cau_hoi)
        //                                .GetFields(BindingFlags.Public | BindingFlags.Static)
        //                                .Select(f => new
        //                                {
        //                                    Value = (Do_kho_cau_hoi)f.GetValue(null),
        //                                    Attr = f.GetCustomAttribute<DisplayAttribute>()
        //                                })
        //                                .FirstOrDefault(x => x.Attr?.Name == ws.Cells[row, 6].Text.Trim())
        //                                ?.Value
        //                                ?? Do_kho_cau_hoi.De,

        //                Createby = userGuid,
        //                Modify_Date = DateTime.UtcNow,
        //                UserID = userGuid,
        //                IsDelete = false
        //            };
        //            _context.ngan_Hang_Cau_Hois.Add(question);
        //            await _context.SaveChangesAsync(); // để có Id_cauhoi

        //            // 3) Đọc các dòng đáp án: tiếp tục miễn cột 1 RỖNG
        //            int r = row + 1;
        //            while (r <= ws.Dimension.End.Row
        //                   && string.IsNullOrEmpty(ws.Cells[r, 1].Text))
        //            {
        //                var answer = new Dap_an_ngan_hang_cau_hoi
        //                {
        //                    Id_cauhoi = question.Id_cauhoi,
        //                    Thu_tu_dap_an = int.Parse(ws.Cells[r, 6].Text),
        //                    Noi_dung = ws.Cells[r, 7].Text,
        //                    La_dap_an = bool.Parse(ws.Cells[r, 8].Text),
        //                    Createby = userGuid,
        //                    Modify_Date = DateTime.UtcNow,
        //                    UserID = userGuid,
        //                    IsDelete = false
        //                };
        //                _context.dap_An_Ngan_Hang_Cau_Hois.Add(answer);
        //                r++;
        //            }

        //            // 4) Nhảy tới hàng r (có thể là câu hỏi mới hoặc hết file)
        //            row = r;
        //        }

        //        await _context.SaveChangesAsync();
        //    }

        //    return Ok("Import thành công!");
        //}

        [Authorize(Roles = "admin, giáo viên")]
        [HttpPost]
        [Route("import_nganhangcauhoi")]
        public async Task<IHttpActionResult> ImportExcel()
        {
            //ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            if (!Request.Content.IsMimeMultipartContent())
                return Content(HttpStatusCode.UnsupportedMediaType, "Unsupported media type");

            var provider = new MultipartMemoryStreamProvider();
            await Request.Content.ReadAsMultipartAsync(provider);
            var fileContent = provider.Contents
                .FirstOrDefault(c => c.Headers.ContentDisposition?.FileName != null);
            if (fileContent == null)
                return BadRequest("Chưa upload file");

            var fileName = fileContent.Headers.ContentDisposition.FileName.Trim('"');
            var ext = Path.GetExtension(fileName).ToLowerInvariant();
            if (ext != ".xlsx" && ext != ".xls")
                return BadRequest("Chỉ hỗ trợ định dạng .xls và .xlsx");

            var ci = (ClaimsIdentity)User.Identity;
            var userId = ci.FindFirst("userId")?.Value;
            if (!Guid.TryParse(userId, out var userGuid))
                return Unauthorized();

            using (var stream = await fileContent.ReadAsStreamAsync())
            using (var package = new ExcelPackage(stream))
            {
                var ws = package.Workbook.Worksheets["ImportQ&A"];
                if (ws == null)
                    return BadRequest("Không tìm thấy sheet 'ImportQ&A'.");

                bool hasError = false;
                var errorCells = new List<ExcelRangeBase>();
                var questions = new List<Ngan_hang_cau_hoi>();
                var answers = new List<Dap_an_ngan_hang_cau_hoi>();
                var answerCounts = new List<int>();        // <-- danh sách lưu số đáp án mỗi dòng

                // 1. Đọc và validate
                for (int row = 2; row <= ws.Dimension.End.Row; row++)
                {
                    var qText = ws.Cells[row, 2].Text.Trim();
                    if (string.IsNullOrEmpty(qText))
                        continue;

                    bool rowHasError = false;
                    // map enum
                    bool okLoai = TryMapEnumByDisplay<LoaiTraLoi>(ws.Cells[row, 6].Text.Trim(), out var loaiVal);
                    bool okDoKho = TryMapEnumByDisplay<Do_kho_cau_hoi>(ws.Cells[row, 7].Text.Trim(), out var doKhoVal);
                    if (!okLoai) { rowHasError = true; errorCells.Add(ws.Cells[row, 6]); }
                    if (!okDoKho) { rowHasError = true; errorCells.Add(ws.Cells[row, 7]); }

                    // validate đúng/sai
                    var correctIdx = ws.Cells[row, 12].Text
                        .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => int.TryParse(s.Trim(), out var x) && x >= 1 && x <= 4 ? x : 0)
                        .Where(x => x > 0)
                        .ToList();
                    if (!correctIdx.Any())
                    {
                        rowHasError = true;
                        errorCells.Add(ws.Cells[row, 12]);
                    }

                    if (rowHasError)
                    {
                        hasError = true;
                        continue;
                    }

                    // tạo question
                    var question = new Ngan_hang_cau_hoi
                    {
                        Noi_dung = qText,
                        Doi_tuong = ws.Cells[row, 3].Text.Trim(),
                        Ghi_chu = ws.Cells[row, 4].Text.Trim(),
                        Diem = int.Parse(ws.Cells[row, 5].Text.Trim()),
                        Loai_tra_loi = loaiVal,
                        Do_kho_cau_hoi = doKhoVal,
                        Createby = userGuid,
                        Modify_Date = DateTime.UtcNow,
                        UserID = userGuid,
                        IsDelete = false
                    };
                    questions.Add(question);

                    // tạo answers, đếm số câu trả lời thực tế
                    int localCount = 0;
                    for (int col = 8; col <= 11; col++)
                    {
                        var ansText = ws.Cells[row, col].Text.Trim();
                        if (string.IsNullOrEmpty(ansText))
                            continue;
                        localCount++;

                        int order = col - 7;
                        answers.Add(new Dap_an_ngan_hang_cau_hoi
                        {
                            Thu_tu_dap_an = order,
                            Noi_dung = ansText,
                            La_dap_an = correctIdx.Contains(order),
                            Createby = userGuid,
                            Modify_Date = DateTime.UtcNow,
                            UserID = userGuid,
                            IsDelete = false
                        });
                    }
                    answerCounts.Add(localCount);
                }

                // Nếu có lỗi thì trả file highlight
                if (hasError)
                {
                    foreach (var cell in errorCells)
                    {
                        cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightPink);
                    }
                    var bytes = package.GetAsByteArray();
                    var result = new HttpResponseMessage(HttpStatusCode.BadRequest)
                    {
                        Content = new ByteArrayContent(bytes)
                    };
                    result.Content.Headers.ContentDisposition =
                        new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                        { FileName = "Import_Errors.xlsx" };
                    result.Content.Headers.ContentType =
                        new System.Net.Http.Headers.MediaTypeHeaderValue(
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    return ResponseMessage(result);
                }

                // 2. Lưu questions
                _context.ngan_Hang_Cau_Hois.AddRange(questions);
                await _context.SaveChangesAsync();

                // 3. Gán Id_cauhoi cho các answers theo đúng answerCounts
                int idx = 0;
                for (int i = 0; i < questions.Count; i++)
                {
                    int cnt = answerCounts[i];
                    for (int j = 0; j < cnt; j++)
                    {
                        answers[idx + j].Id_cauhoi = questions[i].Id_cauhoi;
                    }
                    idx += cnt;
                }

                // 4. Lưu answers
                _context.dap_An_Ngan_Hang_Cau_Hois.AddRange(answers);
                await _context.SaveChangesAsync();
            }

            return Ok("Import thành công!");
        }


        //[Authorize(Roles = "admin, giáo viên")]
        //[HttpPost]
        //[Route("import_nganhangcauhoi")]
        //public async Task<IHttpActionResult> ImportExcel()
        //{
        //    // 1. Thiết lập license và tắt RecyclableMemory
        //    ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
        //    ExcelPackage.MemorySettings.UseRecyclableMemory = false;

        //    if (!Request.Content.IsMimeMultipartContent())
        //        return Content(HttpStatusCode.UnsupportedMediaType, "Unsupported media type");

        //    var provider = new MultipartMemoryStreamProvider();
        //    await Request.Content.ReadAsMultipartAsync(provider);
        //    var fileContent = provider.Contents
        //        .FirstOrDefault(c => c.Headers.ContentDisposition?.FileName != null);
        //    if (fileContent == null)
        //        return BadRequest("Chưa upload file");

        //    var fileName = fileContent.Headers.ContentDisposition.FileName.Trim('"');
        //    var ext = Path.GetExtension(fileName).ToLowerInvariant();
        //    if (ext != ".xlsx" && ext != ".xls")
        //        return BadRequest("Chỉ hỗ trợ định dạng .xls và .xlsx");

        //    var ci = (ClaimsIdentity)User.Identity;
        //    if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
        //        return Unauthorized();

        //    // 2. Đọc stream và Load vào package
        //    using (var stream = await fileContent.ReadAsStreamAsync())
        //    using (var package = new ExcelPackage())
        //    {
        //        await package.LoadAsync(stream);  // <-- Load từ stream, không gọi constructor có stream

        //        var ws = package.Workbook.Worksheets["ImportQ&A"];
        //        if (ws == null)
        //            return BadRequest("Không tìm thấy sheet 'ImportQ&A'.");

        //        bool hasError = false;
        //        var errorCells = new List<ExcelRangeBase>();
        //        var questions = new List<Ngan_hang_cau_hoi>();
        //        var answers = new List<Dap_an_ngan_hang_cau_hoi>();

        //        for (int row = 2; row <= ws.Dimension.End.Row; row++)
        //        {
        //            var qText = ws.Cells[row, 2].Text.Trim();
        //            if (string.IsNullOrEmpty(qText))
        //                continue;

        //            bool rowHasError = false;

        //            // Validate enum
        //            string dispLoai = ws.Cells[row, 6].Text.Trim();
        //            string dispDoKho = ws.Cells[row, 7].Text.Trim();
        //            if (!TryMapEnumByDisplay<LoaiTraLoi>(dispLoai, out var loaiVal))
        //            {
        //                rowHasError = true;
        //                errorCells.Add(ws.Cells[row, 6]);
        //            }
        //            if (!TryMapEnumByDisplay<Do_kho_cau_hoi>(dispDoKho, out var doKhoVal))
        //            {
        //                rowHasError = true;
        //                errorCells.Add(ws.Cells[row, 7]);
        //            }

        //            // Validate cột correctRaw
        //            var correctRaw = ws.Cells[row, 12].Text.Trim();
        //            var correctIdx = correctRaw
        //                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
        //                .Select(s => int.TryParse(s.Trim(), out var x) && x >= 1 && x <= 4 ? x : 0)
        //                .Where(x => x > 0)
        //                .ToList();
        //            if (correctIdx.Count == 0)
        //            {
        //                rowHasError = true;
        //                errorCells.Add(ws.Cells[row, 12]);
        //            }

        //            if (rowHasError)
        //            {
        //                hasError = true;
        //                continue;
        //            }

        //            // Tạo question
        //            questions.Add(new Ngan_hang_cau_hoi
        //            {
        //                Noi_dung = qText,
        //                Doi_tuong = ws.Cells[row, 3].Text.Trim(),
        //                Ghi_chu = ws.Cells[row, 4].Text.Trim(),
        //                Diem = int.Parse(ws.Cells[row, 5].Text.Trim()),
        //                Loai_tra_loi = loaiVal,
        //                Do_kho_cau_hoi = doKhoVal,
        //                Createby = userGuid,
        //                Modify_Date = DateTime.UtcNow,
        //                UserID = userGuid,
        //                IsDelete = false
        //            });

        //            // Tạo answers
        //            for (int col = 8; col <= 11; col++)
        //            {
        //                var ansText = ws.Cells[row, col].Text.Trim();
        //                if (string.IsNullOrEmpty(ansText))
        //                    continue;

        //                int order = col - 7;
        //                answers.Add(new Dap_an_ngan_hang_cau_hoi
        //                {
        //                    Thu_tu_dap_an = order,
        //                    Noi_dung = ansText,
        //                    La_dap_an = correctIdx.Contains(order),
        //                    Createby = userGuid,
        //                    Modify_Date = DateTime.UtcNow,
        //                    UserID = userGuid,
        //                    IsDelete = false
        //                });
        //            }
        //        }

        //        if (hasError)
        //        {
        //            // Highlight lỗi và trả file
        //            foreach (var cell in errorCells)
        //            {
        //                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
        //                cell.Style.Fill.BackgroundColor.SetColor(Color.LightPink);
        //            }

        //            var bytes = package.GetAsByteArray();
        //            var result = new HttpResponseMessage(HttpStatusCode.BadRequest)
        //            {
        //                Content = new ByteArrayContent(bytes)
        //            };
        //            result.Content.Headers.ContentDisposition =
        //                new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
        //                { FileName = "Import_Errors.xlsx" };
        //            result.Content.Headers.ContentType =
        //                new System.Net.Http.Headers.MediaTypeHeaderValue(
        //                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        //            return ResponseMessage(result);
        //        }

        //        // Lưu vào DB
        //        _context.ngan_Hang_Cau_Hois.AddRange(questions);
        //        await _context.SaveChangesAsync();

        //        // Gán Id_cauhoi cho answers
        //        int qi = 0;
        //        foreach (var q in questions)
        //        {
        //            var cnt = answers.Skip(qi).TakeWhile(a => a.Id_cauhoi == 0).Count();
        //            for (int j = 0; j < cnt; j++)
        //                answers[qi + j].Id_cauhoi = q.Id_cauhoi;
        //            qi += cnt;
        //        }

        //        _context.dap_An_Ngan_Hang_Cau_Hois.AddRange(answers);
        //        await _context.SaveChangesAsync();
        //    }

        //    return Ok("Import thành công!");
        //}



        private TEnum MapEnumByDisplay<TEnum>(string displayName, TEnum defaultValue)
            where TEnum : struct
        {
            var type = typeof(TEnum);
            foreach (var f in type.GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                var disp = f.GetCustomAttribute<DisplayAttribute>()?.Name;
                if (disp == displayName)
                    return (TEnum)f.GetValue(null);
            }
            return defaultValue;
        }
        private bool TryMapEnumByDisplay<TEnum>(string displayName, out TEnum value)
            where TEnum : struct
        {
            var type = typeof(TEnum);
            foreach (var f in type.GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                var disp = f.GetCustomAttribute<DisplayAttribute>()?.Name;
                if (disp == displayName)
                {
                    value = (TEnum)f.GetValue(null);
                    return true;
                }
            }
            value = default;
            return false;
        }







        [Authorize(Roles = "admin, giáo viên")]
        [HttpGet]
        [Route("download-template")]
        public HttpResponseMessage DownloadTemplate()
        {
            var templatePath = System.Web.Hosting.HostingEnvironment.MapPath("~/Templates/Q&A_Import_Template.xlsx");
            if (!File.Exists(templatePath))
                return Request.CreateResponse(HttpStatusCode.NotFound);

            var bytes = File.ReadAllBytes(templatePath);
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent(bytes)
            };
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = "import_nganhangcauhoi.xlsx"
            };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return response;
        }








        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _context.Dispose();
            base.Dispose(disposing);
        }
    }
}
