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
using System.Data.Entity;
using System.Configuration;
using System.IO;
using Newtonsoft.Json;
using System.Web;
using System.Data.Entity.SqlServer;

namespace Elearning.Controllers
{
    [RoutePrefix("api/cauhoidethi_khoahoc")]
    public class CauhoidethikhoahocController : ApiController
    {
        private readonly ApplicationDbContext _context;

        public CauhoidethikhoahocController()
        {
            _context = new ApplicationDbContext();
        }

        // GET api/cauhoidethikhoahoc/{id}
        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpGet, Route("danhsachcauhoi_dethi")]
        public async Task<IHttpActionResult> GetById([FromUri(Name = "id_dethi")] int id)
        {

            var baseUrl = ConfigurationManager.AppSettings["BaseUrl"];
            if (string.IsNullOrEmpty(baseUrl))
                return InternalServerError(new Exception("Thiếu cấu hình 'BaseUrl' trong AppSettings"));
            var listCauHoi = await _context.cauhoi_Dethi_Khoahocs
                .Where(c => !c.IsDelete && c.Id_dethi == id)
                .Include(c => c.Dapan_Dethi_Khoahocs)
                .Select(c => new
                {
                    c.Id_cauhoi,
                    c.Noi_dung,
                    c.Doi_tuong,
                    c.Ghi_chu,
                    c.Diem,
                    c.Loai_tra_loi,
                    DoKho = c.Do_kho_cau_hoi,
                    File_dinh_kem = c.File_dinh_kem == null
                                    || SqlFunctions.PatIndex("%[^ ]%", c.File_dinh_kem) == 0
                                        ? null
                                        : baseUrl + c.File_dinh_kem,
                                        DapAns = c.Dapan_Dethi_Khoahocs.Select(d => new
                    {
                        d.Id,       
                        d.Noi_dung,              
                    })
                    .ToList()
                })
                .ToListAsync();

            return Ok(listCauHoi);
        }
        // chi tiết câu hỏi
        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpGet, Route("chitietcauhoi_khoahoc")]
        public async Task<IHttpActionResult> GetQuestionDetail([FromUri(Name = "id_cauhoi")] int id_cauhoi)
        {
            // 1. Lấy BaseUrl để xây URL
            var baseUrl = ConfigurationManager.AppSettings["BaseUrl"];
            if (string.IsNullOrEmpty(baseUrl))
                return InternalServerError(new Exception("Thiếu cấu hình 'BaseUrl' trong AppSettings"));

            // 2. Truy vấn câu hỏi và đáp án
            var data = await _context.cauhoi_Dethi_Khoahocs
                .Where(c => !c.IsDelete && c.Id_cauhoi == id_cauhoi)
                .Include(c => c.Dapan_Dethi_Khoahocs)
                .Select(c => new
                {
                    c.Id_cauhoi,
                    c.Noi_dung,
                    c.Doi_tuong,
                    c.Ghi_chu,
                    c.Diem,
                    c.Loai_tra_loi,
                    DoKho = c.Do_kho_cau_hoi,
                    File_dinh_kem = (c.File_dinh_kem == null || c.File_dinh_kem == "")
                        ? null
                        : baseUrl + c.File_dinh_kem,
                    DapAns = c.Dapan_Dethi_Khoahocs
                        .OrderBy(d => d.Thu_tu_dap_an)
                        .Select(d => new
                        {
                            d.Id,
                            d.Noi_dung,
                            d.La_dap_an
                        })
                })
                .FirstOrDefaultAsync();

            if (data == null)
                return NotFound();

            // 3. Chuyển DapAns thành list trong memory để trả
            var result = new
            {
                data.Id_cauhoi,
                data.Noi_dung,
                data.Doi_tuong,
                data.Ghi_chu,
                data.Diem,
                data.Loai_tra_loi,
                data.DoKho,
                data.File_dinh_kem,
                DapAns = data.DapAns.ToList()
            };

            return Ok(result);
        }



        public class Laycauhoi_dapan
        {
            public int Id_dethi { get; set; }
            public int Count { get; set; }
        }

       
        public class AutoTestDto
        {
            public int SlDe { get; set; }
            public int SlBinhThuong { get; set; }
            public int SlKho { get; set; }
            public double KetQuaDat { get; set; }
        }

        [Authorize(Roles = "admin, giáo viên")]
        [HttpPost, Route("laytudong")]
        public async Task<IHttpActionResult> LayDeThiTuDong(
            [FromUri(Name = "id_dethi")] int id_dethi,
            [FromBody] AutoTestDto dto)
        {
            // 1. Validate
            if (dto.SlDe < 0 || dto.SlBinhThuong < 0 || dto.SlKho < 0)
                return BadRequest("Số lượng câu hỏi phải là số không âm.");
            if (dto.SlDe + dto.SlBinhThuong + dto.SlKho == 0)
                return BadRequest("Phải lấy ít nhất 1 câu hỏi.");

            // 2. User & timestamp
            var now = DateTime.UtcNow;
            var identity = User.Identity as ClaimsIdentity;
            if (!Guid.TryParse(identity?.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            // 3. Upsert luật đề thi
            var rule = await _context.luat_De_This
                .FirstOrDefaultAsync(l => l.Id_dethi == id_dethi);
            if (rule == null)
            {
                rule = new Luat_de_thi
                {
                    Id_dethi = id_dethi,
                    SlDe = dto.SlDe,
                    SlBinhThuong = dto.SlBinhThuong,
                    SlKho = dto.SlKho,
                    KetQuaDat = dto.KetQuaDat,
                    Createby = userGuid,
                    Updateby = userGuid,
                    Modifyby = userGuid,
          
                    Modify_Date = now
                };
                _context.luat_De_This.Add(rule);
            }
            else
            {
                rule.SlDe = dto.SlDe;
                rule.SlBinhThuong = dto.SlBinhThuong;
                rule.SlKho = dto.SlKho;
                rule.KetQuaDat = dto.KetQuaDat;
                rule.Updateby = userGuid;
                rule.Modifyby = userGuid;
                rule.Modify_Date = now;
            }
            await _context.SaveChangesAsync();

            // 4. Đếm ngân hàng
            var bankStats = await _context.ngan_Hang_Cau_Hois
                .Where(q => !q.IsDelete)
                .GroupBy(q => q.Do_kho_cau_hoi)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToListAsync();
            int countDe = bankStats.FirstOrDefault(x => x.Key == Do_kho_cau_hoi.De)?.Count ?? 0;
            int countBT = bankStats.FirstOrDefault(x => x.Key == Do_kho_cau_hoi.Binhthuong)?.Count ?? 0;
            int countKho = bankStats.FirstOrDefault(x => x.Key == Do_kho_cau_hoi.Kho)?.Count ?? 0;
            if (dto.SlDe > countDe || dto.SlBinhThuong > countBT || dto.SlKho > countKho)
            {
                return Ok(new
                {
                    success = false,
                    message = $"Ngân hàng hiện tại: Dễ={countDe}, Bình thường={countBT}, Khó={countKho}."
                });
            }


            // 5. Chọn random câu hỏi
            var qsDe = _context.ngan_Hang_Cau_Hois
                .Where(q => !q.IsDelete && q.Do_kho_cau_hoi == Do_kho_cau_hoi.De)
                .OrderBy(_ => Guid.NewGuid()).Take(dto.SlDe);
            var qsBT = _context.ngan_Hang_Cau_Hois
                .Where(q => !q.IsDelete && q.Do_kho_cau_hoi == Do_kho_cau_hoi.Binhthuong)
                .OrderBy(_ => Guid.NewGuid()).Take(dto.SlBinhThuong);
            var qsKho = _context.ngan_Hang_Cau_Hois
                .Where(q => !q.IsDelete && q.Do_kho_cau_hoi == Do_kho_cau_hoi.Kho)
                .OrderBy(_ => Guid.NewGuid()).Take(dto.SlKho);

            var selected = await qsDe
                .Union(qsBT)
                .Union(qsKho)
                .Include(q => q.Dap_An_Ngan_Hang_Cau_Hois)
                .Include(q => q.Mien_Kien_thuc_Cau_Hois.Select(m => m.MienKienThuc))
                .ToListAsync();

            // 6. Xây dựng câu hỏi mới
            var newQuestions = new List<Cauhoi_dethi_khoahoc>();
            foreach (var bq in selected)
            {
                var q = new Cauhoi_dethi_khoahoc
                {
                    Noi_dung = bq.Noi_dung,
                    Doi_tuong = bq.Doi_tuong,
                    Ghi_chu = bq.Ghi_chu,
                    Diem = bq.Diem,
                    Loai_tra_loi = bq.Loai_tra_loi,
                    Do_kho_cau_hoi = bq.Do_kho_cau_hoi,
                    Id_dethi = id_dethi,
                    Createby = userGuid,
                    Updateby = userGuid,
                    Modifyby = userGuid,
                    Modify_Date = now,
                    IsDelete = false,
                    Dapan_Dethi_Khoahocs = new List<Dapan_dethi_khoahoc>(),
                    Mien_Kien_Thuc_Cauhoi_Dethi_Khoahocs = new List<Mien_kien_thuc_cauhoi_dethi_khoahoc>()
                };

                // Gán đáp án
                foreach (var a in bq.Dap_An_Ngan_Hang_Cau_Hois
                    .Where(a => !a.IsDelete)
                    .OrderBy(a => a.Thu_tu_dap_an))
                {
                    q.Dapan_Dethi_Khoahocs.Add(new Dapan_dethi_khoahoc
                    {
                        Thu_tu_dap_an = a.Thu_tu_dap_an,
                        Noi_dung = a.Noi_dung,
                        La_dap_an = a.La_dap_an,
                        UserID = userGuid,
                        Createby = userGuid,
                        Updateby = userGuid,
                        Modifyby = userGuid,
                        Modify_Date = now,
                        IsDelete = false
                    });
                }

                // Gán mapping miền kiến thức
                foreach (var m in bq.Mien_Kien_thuc_Cau_Hois.Where(m => !m.IsDelete))
                {
                    q.Mien_Kien_Thuc_Cauhoi_Dethi_Khoahocs.Add(new Mien_kien_thuc_cauhoi_dethi_khoahoc
                    {
                        Id_mien_kien_thuc = m.Id_mien_kien_thuc,
                        Createby = userGuid,
                        Updateby = userGuid,
                        Modifyby = userGuid,
                        CreateDate = now,
                        IsDelete = false
                    });
                }

                newQuestions.Add(q);
            }

            // 7. Lưu transaction
            using (var tx = _context.Database.BeginTransaction())
            {
                try
                {
                    _context.cauhoi_Dethi_Khoahocs.AddRange(newQuestions);
                    await _context.SaveChangesAsync();
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }

            // 8. Trả về kết quả kèm KetQuaDat
            var result = newQuestions.Select(q => new
            {
                q.Id_cauhoi,
                q.Noi_dung,
                q.Doi_tuong,
                q.Ghi_chu,
                q.Diem,
                q.Loai_tra_loi,
                q.Do_kho_cau_hoi,
                DapAn = q.Dapan_Dethi_Khoahocs.Select(a => new
                {
                    a.Id,
                    a.Thu_tu_dap_an,
                    a.Noi_dung,
                    a.La_dap_an
                }),
                MienKienThuc = q.Mien_Kien_Thuc_Cauhoi_Dethi_Khoahocs
                    .Select(m => m.Id_mien_kien_thuc),
                KetQuaDat = rule.KetQuaDat
            });

            return Ok(result);
        }

        // thêm câu hỏi tay
        [Authorize(Roles = "admin, giáo viên")]
        [HttpPost, Route("them_cauhoi_tay")]
        public async Task<IHttpActionResult> ThemCauHoiTay(
                        [FromUri(Name = "id_dethi")] int id_dethi,
                        [FromBody] List<int> idCauHoiList)
        {
            if (idCauHoiList == null || !idCauHoiList.Any())
                return BadRequest("Cần truyền ít nhất 1 ID câu hỏi.");

            var now = DateTime.UtcNow;
            var identity = User.Identity as ClaimsIdentity;
            if (!Guid.TryParse(identity?.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            // Lấy danh sách câu hỏi từ ngân hàng
            var selected = await _context.ngan_Hang_Cau_Hois
                .Where(q => idCauHoiList.Contains(q.Id_cauhoi) && !q.IsDelete)
                .Include(q => q.Dap_An_Ngan_Hang_Cau_Hois)
                .Include(q => q.Mien_Kien_thuc_Cau_Hois.Select(m => m.MienKienThuc))
                .ToListAsync();

            if (!selected.Any())
                return NotFound();

            var newQuestions = new List<Cauhoi_dethi_khoahoc>();
            foreach (var bq in selected)
            {
                var q = new Cauhoi_dethi_khoahoc
                {
                    Noi_dung = bq.Noi_dung,
                    Doi_tuong = bq.Doi_tuong,
                    Ghi_chu = bq.Ghi_chu,
                    Diem = bq.Diem,
                    Loai_tra_loi = bq.Loai_tra_loi,
                    Do_kho_cau_hoi = bq.Do_kho_cau_hoi,
                    Id_dethi = id_dethi,
                    Createby = userGuid,
                    Updateby = userGuid,
                    Modifyby = userGuid,
                    Modify_Date = now,
                    IsDelete = false,
                    Dapan_Dethi_Khoahocs = new List<Dapan_dethi_khoahoc>(),
                    Mien_Kien_Thuc_Cauhoi_Dethi_Khoahocs = new List<Mien_kien_thuc_cauhoi_dethi_khoahoc>()
                };

                foreach (var a in bq.Dap_An_Ngan_Hang_Cau_Hois.Where(a => !a.IsDelete).OrderBy(a => a.Thu_tu_dap_an))
                {
                    q.Dapan_Dethi_Khoahocs.Add(new Dapan_dethi_khoahoc
                    {
                        Thu_tu_dap_an = a.Thu_tu_dap_an,
                        Noi_dung = a.Noi_dung,
                        La_dap_an = a.La_dap_an,
                        UserID = userGuid,
                        Createby = userGuid,
                        Updateby = userGuid,
                        Modifyby = userGuid,
                        Modify_Date = now,
                        IsDelete = false
                    });
                }

                foreach (var m in bq.Mien_Kien_thuc_Cau_Hois.Where(m => !m.IsDelete))
                {
                    q.Mien_Kien_Thuc_Cauhoi_Dethi_Khoahocs.Add(new Mien_kien_thuc_cauhoi_dethi_khoahoc
                    {
                        Id_mien_kien_thuc = m.Id_mien_kien_thuc,
                        Createby = userGuid,
                        Updateby = userGuid,
                        Modifyby = userGuid,
                        CreateDate = now,
                        IsDelete = false
                    });
                }

                newQuestions.Add(q);
            }

            using (var tx = _context.Database.BeginTransaction())
            {
                try
                {
                    _context.cauhoi_Dethi_Khoahocs.AddRange(newQuestions);
                    await _context.SaveChangesAsync();
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }

            return Ok(newQuestions.Select(q => new
            {
                q.Id_cauhoi,
                q.Noi_dung,
                q.Doi_tuong,
                q.Ghi_chu,
                q.Diem,
                q.Loai_tra_loi,
                q.Do_kho_cau_hoi,
                DapAn = q.Dapan_Dethi_Khoahocs.Select(a => new
                {
                    a.Id,
                    a.Thu_tu_dap_an,
                    a.Noi_dung,
                    a.La_dap_an
                }),
                MienKienThuc = q.Mien_Kien_Thuc_Cauhoi_Dethi_Khoahocs
                    .Select(m => m.Id_mien_kien_thuc)
            }));
        }



        [Authorize(Roles = "admin, giáo viên")]
        [HttpPost, Route("taocauhoitay")]
        public async Task<IHttpActionResult> CreateManualCauHoiDethi(
      [FromUri(Name = "id_dethi")] int id_dethi)
        {
            // 0. Kiểm tra multipart
            if (!Request.Content.IsMimeMultipartContent())
                return BadRequest("Yêu cầu phải có enctype='multipart/form-data'");

            var identity = User.Identity as ClaimsIdentity;
            if (!Guid.TryParse(identity?.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            var now = DateTime.UtcNow.AddHours(7);

            // 1. Đọc cấu hình
            var config = ConfigurationManager.AppSettings["Cauhoifile"];
            if (string.IsNullOrWhiteSpace(config))
                return InternalServerError(new Exception("Thiếu cấu hình 'Cauhoifile'"));
            var allowedExts = config
                .Split(',').Select(e => {
                    var ext = e.Trim().ToLowerInvariant();
                    return ext.StartsWith(".") ? ext : "." + ext;
                })
                .ToHashSet();

            var baseUrl = ConfigurationManager.AppSettings["BaseUrl"];
            if (string.IsNullOrEmpty(baseUrl))
                return InternalServerError(new Exception("Thiếu cấu hình 'BaseUrl'"));

            // 2. Khởi tạo provider để đọc form-data
            var root = HttpContext.Current.Server.MapPath("~/Uploads/CauHoiFile");
            // Tạo thư mục gốc nếu chưa tồn tại
            if (!Directory.Exists(root))
                Directory.CreateDirectory(root);

            var provider = new MultipartFormDataStreamProvider(root);
            await Request.Content.ReadAsMultipartAsync(provider);

            // 3. Lấy DTO từ form-data (field "dto")
            var dtoJson = provider.FormData["dto"];
            if (string.IsNullOrWhiteSpace(dtoJson))
                return BadRequest("Không tìm thấy dữ liệu câu hỏi (field 'dto')");
            var dto = JsonConvert.DeserializeObject<CreateCauHoiWithAnswersDto>(dtoJson);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 4. Xử lý file (nếu có)
            string relativeFilePath = null;
            if (provider.FileData.Any())
            {
                var fileData = provider.FileData.First();
                var origName = fileData.Headers.ContentDisposition.FileName.Trim('"');
                var ext = Path.GetExtension(origName).ToLowerInvariant();
                if (!allowedExts.Contains(ext))
                    return BadRequest($"Định dạng file không hợp lệ. Cho phép: {string.Join(", ", allowedExts)}");

                // Tạo thư mục con yyyy/MM/dd
                var sub = $"{now:yyyy}/{now:MM}/{now:dd}";
                var targetFolder = Path.Combine(root, sub);
                Directory.CreateDirectory(targetFolder);

                // Di chuyển file từ temp đến folder đích
                var destFileName = Guid.NewGuid() + ext;
                var destPath = Path.Combine(targetFolder, destFileName);
                File.Move(fileData.LocalFileName, destPath);

                // Sinh đường dẫn tương đối
                relativeFilePath = $"/Uploads/CauHoiFile/{sub}/{destFileName}";
            }

            // 5. Tạo entity và gán dữ liệu
            var cauHoi = new Cauhoi_dethi_khoahoc
            {
                Noi_dung = dto.NoiDung,
                Doi_tuong = dto.DoiTuong,
                Ghi_chu = dto.GhiChu,
                Diem = dto.Diem,
                Loai_tra_loi = dto.LoaiTraLoi,
                Do_kho_cau_hoi = dto.DoKho,
                File_dinh_kem = relativeFilePath,
                Id_dethi = id_dethi,
                Createby = userGuid,
                Updateby = userGuid,
                Modifyby = userGuid,
                Modify_Date = now,
                IsDelete = false,
                Dapan_Dethi_Khoahocs = new List<Dapan_dethi_khoahoc>(),
                Mien_Kien_Thuc_Cauhoi_Dethi_Khoahocs = new List<Mien_kien_thuc_cauhoi_dethi_khoahoc>()
            };

            // 6. Gán đáp án
            if (dto.DapAn != null)
            {
                for (int i = 0; i < dto.DapAn.Count; i++)
                {
                    var a = dto.DapAn[i];
                    cauHoi.Dapan_Dethi_Khoahocs.Add(new Dapan_dethi_khoahoc
                    {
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
                }
            }

            // 7. Gán mapping miền kiến thức
            if (dto.IdMienKienThuc != null)
            {
                foreach (var idMien in dto.IdMienKienThuc.Distinct())
                {
                    cauHoi.Mien_Kien_Thuc_Cauhoi_Dethi_Khoahocs.Add(new Mien_kien_thuc_cauhoi_dethi_khoahoc
                    {
                        Id_mien_kien_thuc = idMien,
                        Createby = userGuid,
                        Updateby = userGuid,
                        Modifyby = userGuid,
                        CreateDate = now,
                        IsDelete = false
                    });
                }
            }

            // 8. Lưu vào DB
            _context.cauhoi_Dethi_Khoahocs.Add(cauHoi);
            await _context.SaveChangesAsync();

            // 9. Trả về kết quả
            var result = new
            {
                cauHoi.Id_cauhoi,
                cauHoi.Noi_dung,
                cauHoi.Doi_tuong,
                cauHoi.Ghi_chu,
                cauHoi.Diem,
                cauHoi.Loai_tra_loi,
                cauHoi.Do_kho_cau_hoi,
                File_dinh_kem = relativeFilePath == null
                    ? null
                    : $"{baseUrl}{relativeFilePath}",
                Answers = cauHoi.Dapan_Dethi_Khoahocs
                    .OrderBy(a => a.Thu_tu_dap_an)
                    .Select(a => new {
                        a.Id,
                        a.Thu_tu_dap_an,
                        a.Noi_dung,
                        a.La_dap_an
                    }),
                MienKienThuc = cauHoi.Mien_Kien_Thuc_Cauhoi_Dethi_Khoahocs
                    .Select(m => m.Id_mien_kien_thuc)
            };

            return Ok(result);
        }


        [Authorize(Roles = "admin, giáo viên")]
        [HttpPut, Route("suacauhoi_khoahoc")]
        public async Task<IHttpActionResult> UpdateCauHoiDethi(
                    [FromUri(Name = "id_cauhoi")] int id_cauhoi)
        {
            // 0. Kiểm tra multipart
            if (!Request.Content.IsMimeMultipartContent())
                return BadRequest("Yêu cầu phải có enctype='multipart/form-data' để cập nhật");

            var identity = User.Identity as ClaimsIdentity;
            if (!Guid.TryParse(identity?.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            var now = DateTime.UtcNow.AddHours(7);

            // 1. Đọc cấu hình file
            var config = ConfigurationManager.AppSettings["Cauhoifile"];
            if (string.IsNullOrWhiteSpace(config))
                return InternalServerError(new Exception("Thiếu cấu hình 'Cauhoifile'"));
            var allowedExts = new HashSet<string>(
                config.Split(',').Select(e => {
                    var ext = e.Trim().ToLowerInvariant();
                    return ext.StartsWith(".") ? ext : "." + ext;
                })
            );

            var baseUrl = ConfigurationManager.AppSettings["BaseUrl"];
            if (string.IsNullOrEmpty(baseUrl))
                return InternalServerError(new Exception("Thiếu cấu hình 'BaseUrl'"));

            // 2. Xử lý form-data
            var root = HttpContext.Current.Server.MapPath("~/Uploads/CauHoiFile");
            if (!Directory.Exists(root))
                Directory.CreateDirectory(root);

            var provider = new MultipartFormDataStreamProvider(root);
            await Request.Content.ReadAsMultipartAsync(provider);

            // 3. Lấy DTO
            var dtoJson = provider.FormData["dto"];
            if (string.IsNullOrWhiteSpace(dtoJson))
                return BadRequest("Không tìm thấy dữ liệu câu hỏi (field 'dto')");
            var dto = JsonConvert.DeserializeObject<CreateCauHoiWithAnswersDto>(dtoJson);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 4. Tìm câu hỏi hiện tại
            var cauHoi = await _context.cauhoi_Dethi_Khoahocs
                .Include(c => c.Dapan_Dethi_Khoahocs)
                .Include(c => c.Mien_Kien_Thuc_Cauhoi_Dethi_Khoahocs)
                .FirstOrDefaultAsync(c => c.Id_cauhoi == id_cauhoi && !c.IsDelete);
            if (cauHoi == null)
                return NotFound();

            // 5. Xử lý file mới (nếu có)
            if (provider.FileData.Any())
            {
                // Xóa file cũ nếu cần (trong try-catch để đảm bảo không gây lỗi)
                if (!string.IsNullOrEmpty(cauHoi.File_dinh_kem))
                {
                    try
                    {
                        var oldPath = HttpContext.Current.Server.MapPath("~" + cauHoi.File_dinh_kem);
                        if (File.Exists(oldPath))
                            File.Delete(oldPath);
                    }
                    catch (Exception ex)
                    {
                        // Log lỗi xóa file cũ nhưng không dừng flow
                        // Ví dụ: logger.Warn("Không xóa được file cũ: " + ex.Message);
                    }
                }

                var fileData = provider.FileData.First();
                var origName = fileData.Headers.ContentDisposition.FileName.Trim('"');
                var ext = Path.GetExtension(origName).ToLowerInvariant();
                if (!allowedExts.Contains(ext))
                    return BadRequest($"Định dạng file không hợp lệ. Cho phép: {string.Join(", ", allowedExts)}");

                var sub = $"{now:yyyy}/{now:MM}/{now:dd}";
                var targetFolder = Path.Combine(root, sub);
                Directory.CreateDirectory(targetFolder);

                var destFileName = Guid.NewGuid() + ext;
                var destPath = Path.Combine(targetFolder, destFileName);
                File.Move(fileData.LocalFileName, destPath);

                cauHoi.File_dinh_kem = $"/Uploads/CauHoiFile/{sub}/{destFileName}";
            }

            // 6. Cập nhật các trường cơ bản
            cauHoi.Noi_dung = dto.NoiDung;
            cauHoi.Doi_tuong = dto.DoiTuong;
            cauHoi.Ghi_chu = dto.GhiChu;
            cauHoi.Diem = dto.Diem;
            cauHoi.Loai_tra_loi = dto.LoaiTraLoi;
            cauHoi.Do_kho_cau_hoi = dto.DoKho;
            cauHoi.Updateby = userGuid;
            cauHoi.Modifyby = userGuid;
            cauHoi.Modify_Date = now;

            // 7. Cập nhật đáp án: xoá cũ, thêm mới
            _context.dapan_Dethi_Khoahocs.RemoveRange(cauHoi.Dapan_Dethi_Khoahocs);
            cauHoi.Dapan_Dethi_Khoahocs.Clear();
            if (dto.DapAn != null)
            {
                for (int i = 0; i < dto.DapAn.Count; i++)
                {
                    var a = dto.DapAn[i];
                    cauHoi.Dapan_Dethi_Khoahocs.Add(new Dapan_dethi_khoahoc
                    {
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
                }
            }

            // 8. Cập nhật mapping miền kiến thức
            _context.mien_Kien_Thuc_Cauhoi_Dethi_Khoahocs.RemoveRange(cauHoi.Mien_Kien_Thuc_Cauhoi_Dethi_Khoahocs);
            cauHoi.Mien_Kien_Thuc_Cauhoi_Dethi_Khoahocs.Clear();
            if (dto.IdMienKienThuc != null && dto.IdMienKienThuc.Any())
            {
                var validIds = await _context.mien_Kien_Thucs
                    .Where(m => dto.IdMienKienThuc.Contains(m.Id_mien_kien_thuc))
                    .Select(m => m.Id_mien_kien_thuc)
                    .ToListAsync();
                var invalidIds = dto.IdMienKienThuc.Except(validIds).ToList();
                if (invalidIds.Any())
                    return BadRequest($"Không tìm thấy Miền kiến thức với Id: {string.Join(", ", invalidIds)}");

                foreach (var idMien in validIds.Distinct())
                {
                    cauHoi.Mien_Kien_Thuc_Cauhoi_Dethi_Khoahocs.Add(new Mien_kien_thuc_cauhoi_dethi_khoahoc
                    {
                        Id_mien_kien_thuc = idMien,
                        Createby = userGuid,
                        Updateby = userGuid,
                        Modifyby = userGuid,
                        CreateDate = now,
                        IsDelete = false
                    });
                }
            }

            // 9. Lưu thay đổi
            await _context.SaveChangesAsync();

            // 10. Trả về chi tiết sau cập nhật
            return await GetQuestionDetail(id_cauhoi);
        }











        // PUT api/cauhoidethikhoahoc/{id}?dethi=3
        //[Authorize(Roles = "admin, giáo viên")]
        //[HttpPut, Route("")]
        //public async Task<IHttpActionResult> Update(
        //  [FromUri(Name = "id_cauhoi")] int id_cauhoi,
        //  [FromBody] Cauhoi_dethi_khoahoc model)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    var exist = await _context.cauhoi_Dethi_Khoahocs.FindAsync(id_cauhoi);
        //    if (exist == null) return NotFound();

        //    var ci = (ClaimsIdentity)User.Identity;
        //    var uid = Guid.Parse(ci.FindFirst("userId")?.Value ?? Guid.Empty.ToString());

        //    exist.Noi_dung = model.Noi_dung;
        //    exist.Doi_tuong = model.Doi_tuong;
        //    exist.Ghi_chu = model.Ghi_chu;
        //    exist.Diem = model.Diem;
        //    exist.Loai_tra_loi = model.Loai_tra_loi;
        //    exist.Updateby = uid;
        //    exist.Modifyby = uid;
        //    exist.Modify_Date = DateTime.UtcNow;

        //    await _context.SaveChangesAsync();

        //    return Ok(new
        //    {
        //        CauHoi = new
        //        {
        //            exist.Id_cauhoi,
        //            exist.Noi_dung,
        //            exist.Ghi_chu,
        //            exist.Diem,
        //            exist.Loai_tra_loi
        //        },
        //        Dethi = new
        //        {
        //            exist.Dethi_Khoahoc.Id_dethi,
        //            exist.Dethi_Khoahoc.Ten_de_thi,
        //            exist.Dethi_Khoahoc.Mo_ta,
        //            exist.Dethi_Khoahoc.Thoi_gian_de_thi
        //        }
        //    });

        //}

        [Authorize(Roles = "admin, giáo viên")]
        // DELETE api/cauhoidethikhoahoc/{id}  (soft-delete)
        [Authorize(Roles = "admin, giáo viên")]
        [HttpDelete, Route("xoacauhoi_dethi")]
        public async Task<IHttpActionResult> SoftDelete([FromUri(Name = "id_cauhoi")] int id)
        {
            var exist = await _context.cauhoi_Dethi_Khoahocs.FindAsync(id);
            if (exist == null)
                return NotFound();

            if (exist.IsDelete)
                return BadRequest("Câu hỏi này đã bị xóa trước đó.");

            var ci = (ClaimsIdentity)User.Identity;
            var uidClaim = ci.FindFirst("userId")?.Value;

            if (!Guid.TryParse(uidClaim, out Guid uid))
                return Unauthorized();

            // Soft delete
            exist.IsDelete = true;
            exist.Updateby = uid;
            exist.Modifyby = uid;
            exist.Modify_Date = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Câu hỏi trong đề thi đã được xóa thành công." });
        }


        [Authorize(Roles = "admin, giáo viên")]
        // DELETE api/cauhoidethikhoahoc/hard/{id}  (hard-delete)
        [HttpDelete, Route("xoacauhoi_dethi/hard")]
        public async Task<IHttpActionResult> HardDelete([FromUri(Name = "id_cauhoi")] int id)
        {
            var exist = await _context.cauhoi_Dethi_Khoahocs.FindAsync(id);
            if (exist == null) return NotFound();

            _context.cauhoi_Dethi_Khoahocs.Remove(exist);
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
