using Elearning.Models;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;


namespace Elearning.Controllers
{
    [Authorize]
    [RoutePrefix("api/khoahoc")]
    public class KhoaHocController : ApiController
    {
        private readonly ApplicationDbContext _context;

        public KhoaHocController()
        {
            _context = new ApplicationDbContext();
        }

        public class PagedResult<T>
        {
            public int Page { get; set; }
            public int PageSize { get; set; }
            public int TotalCount { get; set; }
            public IEnumerable<T> Items { get; set; }
        }

        // GET api/khoahoc
        [Authorize(Roles = "admin, giáo viên")]
        [HttpGet, Route("danhsachkhoahoc")]
        public async Task<IHttpActionResult> GetAll(
            [FromUri] int[] idMien = null,
            [FromUri] int page = 1,
            [FromUri] int pageSize = 10
        )
        {
            var ci = (ClaimsIdentity)User.Identity;
            var userId = ci.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var userGuid = Guid.Parse(userId);

            // 1. Base query
            IQueryable<Khoa_hoc> query = _context.khoa_Hocs
                .AsNoTracking()
                .Where(k => !k.IsDelete);

            if (User.IsInRole("giáo viên"))
                query = query.Where(k => k.UserID == userGuid);

            if (idMien != null && idMien.Length > 0)
                query = query.Where(k =>
                    k.Mien_Kien_Thuc_Khoa_Hocs
                     .Any(dm => idMien.Contains(dm.Id_mien_kien_thuc))
                );

            // 2. Count tổng số
            var totalCount = await query.CountAsync();

            // 3. Phân trang + select thêm URL ảnh
            var baseUrl = ConfigurationManager.AppSettings["BaseUrl"];
            var items = await query
                .OrderByDescending(k => k.Id_khoahoc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(k => new
                {
                    k.Id_khoahoc,
                    k.Ten_khoa_hoc,
                    k.Mo_ta,
                    k.Ngay_bat_dau,
                    k.Ngay_ket_thuc,
                    k.UserID,
                    k.Gia_tien,
                    k.Anh_bia,

                    Anh_bia_url = string.IsNullOrEmpty(k.Anh_bia)
                        ? null
                                : (baseUrl + k.Anh_bia),
                })
                .ToListAsync();

            // 4. Trả về
            var result = new PagedResult<object>
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Items = items
            };

            return Ok(result);
        }







        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpGet, Route("chitietkhoahoc")]
        public async Task<IHttpActionResult> GetByQueryParam([FromUri(Name = "id_khoahoc")] int id)
        {
            var ci = (ClaimsIdentity)User.Identity;
            if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();
            var baseUrl = ConfigurationManager.AppSettings["BaseUrl"];

            var item = await _context.khoa_Hocs
                .Where(k => !k.IsDelete && k.Id_khoahoc == id)
                .Select(k => new
                {
                    k.Id_khoahoc,
                    k.Ten_khoa_hoc,
                    k.Mo_ta,
                    k.Ngay_bat_dau,
                    k.Ngay_ket_thuc,
                    k.Anh_bia,
                    k.Gia_tien,

            
                    MienKienThuc = k.Mien_Kien_Thuc_Khoa_Hocs
                        .Select(m => new
                        {
                            m.Id_mien_kien_thuc,
                            m.MienKienThuc.Ten_mien_kien_thuc
                        }),

           
                    Files = _context.khoa_Hoc_Files
                        .Where(f => f.Id_khoahoc == k.Id_khoahoc)
                        .Select(f => new
                        {
                            f.Id,
                            f.Ten_file,
                            Loai_file = f.Loai_file,
                    

                          
                            File_Url = f.File_path.StartsWith("/Uploads")
                                ? baseUrl + f.File_path                
                                : baseUrl + "/Uploads/KhoaHocFiles/" + f.File_path 
                        }),
                    UserRating = _context.khoahoc_Ratings
                                .Where(r => r.Id_khoahoc == k.Id_khoahoc && r.UserId == userGuid.ToString())
                                .Select(r => (int?)r.Rating)   
                                .FirstOrDefault(),

                })
                .FirstOrDefaultAsync();

            if (item == null)
                return NotFound();

            return Ok(item);
        }





        // trả về khóa học và miền kiến thức
        public class MienDto_khoahoc
        {
            public int Id_mien_kien_thuc { get; set; }
            public string Ten_mien { get; set; }
        }

        public class KhoaHocDetailDto_khoahoc
        {
            public int Id_khoahoc { get; set; }
            public string Ten_khoa_hoc { get; set; }
            public string Mo_ta { get; set; }
            public Guid Createby { get; set; }
            public Guid Updateby { get; set; }
            public Guid Modifyby { get; set; }
            public DateTime Modify_Date { get; set; }
            public bool Status { get; set; }
            public bool IsDelete { get; set; }
            public DateTime Ngay_bat_dau { get; set; }
            public DateTime Ngay_ket_thuc { get; set; }
            public Guid UserID { get; set; }
            public decimal Gia_tien { get; set; }

            public string Anh_bia { get; set; }
            //public int Id_lophoc { get; set; }

            public double RatingTrungBinh { get; set; }

            public IEnumerable<MienDto_khoahoc> DanhSachMien { get; set; }
        }

        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpGet, Route("chitietkhoahocvamienkt")]
        public async Task<IHttpActionResult> GetChiTietKhoaHoc([FromUri(Name = "id_khoahoc")] int id_khoahoc)
        {
            // Kiểm tra tồn tại
            var exists = await _context.khoa_Hocs
                .AnyAsync(k => k.Id_khoahoc == id_khoahoc && !k.IsDelete);
            if (!exists)
                return NotFound();
            var baseUrl = ConfigurationManager.AppSettings["BaseUrl"];

            // Lấy chi tiết + id & tên miền
            var dto = await _context.khoa_Hocs
                .Where(k => k.Id_khoahoc == id_khoahoc && !k.IsDelete)
                .Select(k => new KhoaHocDetailDto_khoahoc
                {
                    Id_khoahoc = k.Id_khoahoc,
                    Ten_khoa_hoc = k.Ten_khoa_hoc,
                    Mo_ta = k.Mo_ta,
                    Createby = k.Createby,
                    Updateby = k.Updateby,
                    Modifyby = k.Modifyby,
                    Modify_Date = k.Modify_Date,
                    Status = k.Status,
                    IsDelete = k.IsDelete,
                    Ngay_bat_dau = k.Ngay_bat_dau,
                    Ngay_ket_thuc = k.Ngay_ket_thuc,
                    UserID = k.UserID,
                    Gia_tien = k.Gia_tien,

                    Anh_bia = string.IsNullOrEmpty(k.Anh_bia)
                            ? null
                                  : (baseUrl + k.Anh_bia),


                    DanhSachMien = k.Mien_Kien_Thuc_Khoa_Hocs
                        .Where(link => !link.IsDelete)
                        .Select(link => new MienDto_khoahoc
                        {
                            Id_mien_kien_thuc = link.Id_mien_kien_thuc,
                            Ten_mien = link.MienKienThuc.Ten_mien_kien_thuc
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            return Ok(dto);
        }

        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpGet]
        [Route("danhsachkhoahocfull")]
        public async Task<IHttpActionResult> GetDanhSachKhoaHoc()
        {
            // Lấy userId từ claim
            var ci = (ClaimsIdentity)User.Identity;
            if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            
            var now = DateTime.Now;
            var baseUrl = ConfigurationManager.AppSettings["BaseUrl"];
            var list = await _context.khoa_Hocs
                .AsNoTracking()
                .Where(k =>
                       !k.IsDelete
                    && k.Ngay_ket_thuc >= now 
                    && !_context.khoa_Hoc_Users.Any(j =>
                           !j.IsDeleted
                        && j.UserId == userGuid
                        && j.Id_khoahoc == k.Id_khoahoc))
                .Select(k => new KhoaHocDetailDto_khoahoc
                {
                    Id_khoahoc = k.Id_khoahoc,
                    Ten_khoa_hoc = k.Ten_khoa_hoc,
                    Mo_ta = k.Mo_ta,
                    Createby = k.Createby,
                    Updateby = k.Updateby,
                    Modifyby = k.Modifyby,
                    Modify_Date = k.Modify_Date,
                    Status = k.Status,
                    IsDelete = k.IsDelete,
                    Ngay_bat_dau = k.Ngay_bat_dau,
                    Ngay_ket_thuc = k.Ngay_ket_thuc,
                    UserID = k.UserID,
                    Gia_tien = k.Gia_tien,

                    Anh_bia = string.IsNullOrEmpty(k.Anh_bia)
                            ? null
                            : (baseUrl + k.Anh_bia),

                    RatingTrungBinh = Math.Round(
                                    (_context.khoahoc_Ratings
                                        .Where(r => r.Id_khoahoc == k.Id_khoahoc)
                                        .Select(r => (double?)r.Rating)
                                        .Average() ?? 0), 1),

                    DanhSachMien = k.Mien_Kien_Thuc_Khoa_Hocs
                        .Where(link => !link.IsDelete && !link.MienKienThuc.IsDelete)
                        .Select(link => new MienDto_khoahoc
                        {
                            Id_mien_kien_thuc = link.Id_mien_kien_thuc,
                            Ten_mien = link.MienKienThuc.Ten_mien_kien_thuc
                        })
                        .ToList()
                })
                .ToListAsync();

            return Ok(list);
        }

        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpGet]
        [Route("khoahoctoi")]
        public async Task<IHttpActionResult> GetKhoaHocCuaToi()
        {
            try
            {
                var ci = (ClaimsIdentity)User.Identity;
                var userId = ci.FindFirst("userId")?.Value;
                if (string.IsNullOrEmpty(userId)) return Unauthorized();
                var userGuid = Guid.Parse(userId);

                var now = DateTime.Now;
                var baseUrl = ConfigurationManager.AppSettings["BaseUrl"];

                // 1) Lấy danh sách KH của user (chỉ còn hạn)
                var courses = await (
                    from khu in _context.khoa_Hoc_Users.AsNoTracking()
                    join k in _context.khoa_Hocs.AsNoTracking()
                         on khu.Id_khoahoc equals k.Id_khoahoc
                    where khu.UserId == userGuid
                       && !khu.IsDeleted
                       && !k.IsDelete
                       && k.Ngay_ket_thuc >= now
                    select new
                    {
                        k.Id_khoahoc,
                        k.Ten_khoa_hoc,
                        k.Mo_ta,
                        k.Createby,
                        k.Updateby,
                        k.Modifyby,
                        k.Modify_Date,
                        k.Status,
                        k.IsDelete,
                        k.Ngay_bat_dau,
                        k.Ngay_ket_thuc,
                        k.UserID,
                        k.Gia_tien,
                        k.Anh_bia
                    })
                    .Distinct()
                    .ToListAsync();

                var courseIds = courses.Select(c => c.Id_khoahoc).ToList();
                if (courseIds.Count == 0)
                    return Ok(new List<KhoaHocDetailDto_khoahoc>());

                // 2) Load danh sách miền cho các KH trên (query riêng)
                var miens = await (
                    from link in _context.mien_Kien_Thuc_Khoa_Hocs.AsNoTracking()
                    where !link.IsDelete && courseIds.Contains(link.Id_khoahoc)
                    && !link.MienKienThuc.IsDelete
                    select new
                    {
                        link.Id_khoahoc,
                        link.Id_mien_kien_thuc,
                        Ten_mien = link.MienKienThuc.Ten_mien_kien_thuc
                    })
                    .ToListAsync();

                // 3) Ghép dữ liệu thành DTO
                var result = courses.Select(k => new KhoaHocDetailDto_khoahoc
                {
                    Id_khoahoc = k.Id_khoahoc,
                    Ten_khoa_hoc = k.Ten_khoa_hoc,
                    Mo_ta = k.Mo_ta,
                    Createby = k.Createby,
                    Updateby = k.Updateby,
                    Modifyby = k.Modifyby,
                    Modify_Date = k.Modify_Date,
                    Status = k.Status,
                    IsDelete = k.IsDelete,
                    Ngay_bat_dau = k.Ngay_bat_dau,
                    Ngay_ket_thuc = k.Ngay_ket_thuc,
                    UserID = k.UserID,

                    Gia_tien = k.Gia_tien,

                    Anh_bia = string.IsNullOrEmpty(k.Anh_bia)
                        ? null
                           : (baseUrl + k.Anh_bia),

                    RatingTrungBinh = Math.Round(
                                    (_context.khoahoc_Ratings
                                        .Where(r => r.Id_khoahoc == k.Id_khoahoc)
                                        .Select(r => (double?)r.Rating)
                                        .Average() ?? 0), 1),

                    DanhSachMien = miens
                        .Where(m => m.Id_khoahoc == k.Id_khoahoc)
                        .Select(m => new MienDto_khoahoc
                        {
                            Id_mien_kien_thuc = m.Id_mien_kien_thuc,
                            Ten_mien = m.Ten_mien
                        })
                        .ToList()
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                // Tạm trả lỗi chi tiết để bắt nhanh nguyên nhân khi dev
                return InternalServerError(ex);
            }
        }




        // tạo lớp và thêm miền
        public class CreateKhoaHocWithMienDto
        {
            public Khoa_hoc Course { get; set; }
            public List<int> MienIds { get; set; }
        }
        [Authorize(Roles = "admin, giáo viên")]
        [HttpPost, Route("taokhoahocfull")]
        public async Task<IHttpActionResult> CreateWithMien(
            [FromBody] CreateKhoaHocWithMienDto dto)
        {
            if (dto == null || dto.Course == null)
                return BadRequest("Dữ liệu không hợp lệ.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Lấy userId (GUID) từ claim
            var ci = (ClaimsIdentity)User.Identity;
            var userId = ci.FindFirst("userId")?.Value;
            if (!Guid.TryParse(userId, out var userGuid))
                return Unauthorized();

            // 1. Tạo khóa học
            var model = dto.Course;
            model.UserID = userGuid;
            model.Createby = userGuid;
            model.Updateby = userGuid;
            model.Modifyby = userGuid;
            model.Modify_Date = DateTime.Now;
            model.IsDelete = false;
            model.Status = false;

            _context.khoa_Hocs.Add(model);
            await _context.SaveChangesAsync();   

            var newCourseId = model.Id_khoahoc;

            // 2. Gán miền kiến thức nếu có
            var mienIds = dto.MienIds ?? new List<int>();
            // Lọc những miền tồn tại và chưa xóa
            var validMienIds = await _context.mien_Kien_Thucs
                .Where(m => mienIds.Contains(m.Id_mien_kien_thuc) && !m.IsDelete)
                .Select(m => m.Id_mien_kien_thuc)
                .ToListAsync();

            var now = DateTime.UtcNow;
            var newLinks = validMienIds.Select(mId => new Mien_Kien_thuc_Khoa_hoc
            {
                Id_khoahoc = newCourseId,
                Id_mien_kien_thuc = mId,
                Createby = userGuid,
                Updateby = userGuid,
                Modifyby = userGuid,
                CreateDate = now,
                IsDelete = false
            }).ToList();

            if (newLinks.Any())
            {
                _context.mien_Kien_Thuc_Khoa_Hocs.AddRange(newLinks);
                await _context.SaveChangesAsync();
            }
            
            var assignedMienIds = newLinks.Select(x => x.Id_mien_kien_thuc).ToList();
            return Ok(new
            {
                Course = model,
                MienIds = assignedMienIds
            });
        }
        //upload ảnh bìa vẫn cảu phần thêm
        [Authorize(Roles = "admin, giáo viên")]
        [HttpPost]
        [Route("upload-anhbia")]
        public async Task<IHttpActionResult> UploadAnhBia()
        {
            try
            {
                var httpRequest = HttpContext.Current.Request;

                if (httpRequest.Files.Count == 0)
                    return BadRequest("Không có file nào được tải lên.");

                var file = httpRequest.Files[0];
                if (file == null || file.ContentLength == 0)
                    return BadRequest("File không hợp lệ.");

          
                var allowedExtensions = ConfigurationManager.AppSettings["Anhbia"]
                    .Split(',')
                    .Select(x => x.Trim().ToLower())
                    .ToArray();

         
                var ext = Path.GetExtension(file.FileName)?.ToLower();
                if (string.IsNullOrEmpty(ext) || !allowedExtensions.Contains(ext))
                    return BadRequest("File không hợp lệ. Chỉ được phép upload: " + string.Join(", ", allowedExtensions));

                
                var uploadDir = HttpContext.Current.Server.MapPath("~/Uploads/AnhBia/");
                if (!Directory.Exists(uploadDir))
                    Directory.CreateDirectory(uploadDir);

         
                var fileName = Guid.NewGuid() + ext;
                var filePath = Path.Combine(uploadDir, fileName);

              
                file.SaveAs(filePath);

  
                var fileUrl = $"/Uploads/AnhBia/{fileName}";

                return Ok(new
                {
                    Message = "Upload ảnh bìa thành công",
                    AnhBia = fileUrl
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }







        //[Authorize(Roles = "admin, giáo viên")]
        //[HttpPut, Route("capnhatkhoahocfull")]
        //public async Task<IHttpActionResult> UpdateWithmien(
        //            [FromUri(Name = "id_khoahoc")] int id_khoahoc,
        //            [FromBody] CreateKhoaHocWithMienDto dto)
        //{
        //    if (dto == null || dto.Course == null)
        //        return BadRequest("Dữ liệu không hợp lệ.");

        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    var ci = (ClaimsIdentity)User.Identity;
        //    var userId = ci.FindFirst("userId")?.Value;
        //    if (!Guid.TryParse(userId, out var userGuid))
        //        return Unauthorized();

        //    var existing = await _context.khoa_Hocs.FindAsync(id_khoahoc);
        //    if (existing == null || existing.IsDelete)
        //        return NotFound();

        //    //Cập nhật thông tin khóa học (chỉ cập nhật các trường cho phép sửa)
        //    existing.Ten_khoa_hoc = dto.Course.Ten_khoa_hoc;
        //    existing.Mo_ta = dto.Course.Mo_ta;
        //    existing.Ngay_bat_dau = dto.Course.Ngay_bat_dau;
        //    existing.Ngay_ket_thuc = dto.Course.Ngay_ket_thuc;
        //    existing.Gia_tien = dto.Course.Gia_tien;

        //    //existing.Dieu_kien_thi = dto.Course.Dieu_kien_thi;
        //    existing.Modify_Date = DateTime.UtcNow;
        //    existing.Modifyby = userGuid;
        //    existing.Updateby = userGuid;

        //    // Xử lý danh sách miền kiến thức
        //    var newMienIds = dto.MienIds?.Distinct().ToList() ?? new List<int>();

        //    // Toàn bộ liên kết cũ
        //    var allLinks = await _context.mien_Kien_Thuc_Khoa_Hocs
        //        .Where(m => m.Id_khoahoc == id_khoahoc)
        //        .ToListAsync();

        //    var oldMienIds = allLinks.Where(m => !m.IsDelete).Select(m => m.Id_mien_kien_thuc).ToList();

        //    var idsCanXoa = oldMienIds.Except(newMienIds).ToList();
        //    var idsCanThem = newMienIds.Except(oldMienIds).ToList();

        //    var now = DateTime.UtcNow.AddHours(7);

        //    // Xóa mềm những cái không còn
        //    foreach (var item in allLinks.Where(m => idsCanXoa.Contains(m.Id_mien_kien_thuc) && !m.IsDelete))
        //    {
        //        item.IsDelete = true;
        //        item.Modifyby = userGuid;

        //    }

        //    // Phục hồi lại những cái đã từng bị xóa mềm
        //    foreach (var item in allLinks.Where(m => idsCanThem.Contains(m.Id_mien_kien_thuc) && m.IsDelete))
        //    {
        //        item.IsDelete = false;
        //        item.Modifyby = userGuid;

        //        idsCanThem.Remove(item.Id_mien_kien_thuc);
        //    }

        //    // Thêm mới các liên kết hoàn toàn mới
        //    var validNewIds = await _context.mien_Kien_Thucs
        //        .Where(m => idsCanThem.Contains(m.Id_mien_kien_thuc) && !m.IsDelete)
        //        .Select(m => m.Id_mien_kien_thuc)
        //        .ToListAsync();

        //    var newLinks = validNewIds.Select(mId => new Mien_Kien_thuc_Khoa_hoc
        //    {
        //        Id_khoahoc = id_khoahoc,
        //        Id_mien_kien_thuc = mId,
        //        Createby = userGuid,
        //        Updateby = userGuid,
        //        Modifyby = userGuid,
        //        CreateDate = now,
        //        IsDelete = false
        //    }).ToList();

        //    _context.mien_Kien_Thuc_Khoa_Hocs.AddRange(newLinks);
        //    await _context.SaveChangesAsync();

        //    // Lấy danh sách hiện tại đã gán (sau cập nhật)
        //    var assignedMienIds = await _context.mien_Kien_Thuc_Khoa_Hocs
        //        .Where(m => m.Id_khoahoc == id_khoahoc && !m.IsDelete)
        //        .Select(m => m.Id_mien_kien_thuc)
        //        .ToListAsync();

        //    return Ok(new
        //    {
        //        Course = existing,
        //        MienIds = assignedMienIds
        //    });
        //}


        //[Authorize(Roles = "admin, giáo viên")]
        //[HttpPut, Route("capnhatkhoahocfull")]
        //public async Task<IHttpActionResult> UpdateWithMien()
        //{
        //    var httpRequest = HttpContext.Current.Request;

        //    if (!int.TryParse(httpRequest["id_khoahoc"], out int id_khoahoc))
        //        return BadRequest("Thiếu id_khoahoc");

        //    var ci = (ClaimsIdentity)User.Identity;
        //    var userId = ci.FindFirst("userId")?.Value;
        //    if (!Guid.TryParse(userId, out var userGuid))
        //        return Unauthorized();

        //    var existing = await _context.khoa_Hocs.FindAsync(id_khoahoc);
        //    if (existing == null || existing.IsDelete)
        //        return NotFound();


        //    existing.Ten_khoa_hoc = httpRequest["Ten_khoa_hoc"];
        //    existing.Mo_ta = httpRequest["Mo_ta"];

        //    if (DateTime.TryParse(httpRequest["Ngay_bat_dau"], out var ngayBD))
        //        existing.Ngay_bat_dau = ngayBD;

        //    if (DateTime.TryParse(httpRequest["Ngay_ket_thuc"], out var ngayKT))
        //        existing.Ngay_ket_thuc = ngayKT;


        //    string hocPhiOption = httpRequest["HocPhiOption"];
        //    if (hocPhiOption == "free")
        //    {
        //        existing.Gia_tien = 0;
        //    }
        //    else if (hocPhiOption == "paid")
        //    {
        //        if (decimal.TryParse(httpRequest["Gia_tien"], out var giaTien))
        //        {
        //            if (giaTien < 0)
        //                return BadRequest("Giá tiền không hợp lệ.");

        //            existing.Gia_tien = giaTien;
        //        }
        //        else
        //        {
        //            return BadRequest("Thiếu hoặc sai định dạng giá tiền.");
        //        }
        //    }


        //    bool xoaAnhBia = !string.IsNullOrEmpty(httpRequest["XoaAnhBia"]) &&
        //                     httpRequest["XoaAnhBia"].ToLower() == "true";

        //    if (xoaAnhBia && !string.IsNullOrEmpty(existing.Anh_bia))
        //    {
        //        var filePath = HttpContext.Current.Server.MapPath("~" + existing.Anh_bia);
        //        if (File.Exists(filePath))
        //        {
        //            File.Delete(filePath);
        //        }
        //        existing.Anh_bia = null;
        //    }

        //    if (httpRequest.Files.Count > 0)
        //    {
        //        var file = httpRequest.Files[0];
        //        if (file != null && file.ContentLength > 0)
        //        {
        //            string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
        //            string savePath = HttpContext.Current.Server.MapPath("~/Uploads/AnhBia/" + fileName);
        //            file.SaveAs(savePath);

        //            existing.Anh_bia = "/Uploads/AnhBia/" + fileName;
        //        }
        //    }


        //    var mienIdsRaw = httpRequest["MienIds"];
        //    var newMienIds = !string.IsNullOrEmpty(mienIdsRaw)
        //        ? mienIdsRaw.Split(',').Select(int.Parse).Distinct().ToList()
        //        : new List<int>();

        //    var allLinks = await _context.mien_Kien_Thuc_Khoa_Hocs
        //        .Where(m => m.Id_khoahoc == id_khoahoc)
        //        .ToListAsync();

        //    var oldMienIds = allLinks
        //        .Where(m => !m.IsDelete)
        //        .Select(m => m.Id_mien_kien_thuc)
        //        .ToList();

        //    var idsCanXoa = oldMienIds.Except(newMienIds).ToList();
        //    var idsCanThem = newMienIds.Except(oldMienIds).ToList();
        //    var now = DateTime.Now;

        //    // Xóa mềm
        //    foreach (var item in allLinks.Where(m => idsCanXoa.Contains(m.Id_mien_kien_thuc) && !m.IsDelete))
        //    {
        //        item.IsDelete = true;
        //        item.Modifyby = userGuid;
        //    }

        //    // Phục hồi
        //    foreach (var item in allLinks.Where(m => idsCanThem.Contains(m.Id_mien_kien_thuc) && m.IsDelete))
        //    {
        //        item.IsDelete = false;
        //        item.Modifyby = userGuid;
        //        idsCanThem.Remove(item.Id_mien_kien_thuc);
        //    }

        //    // Thêm mới
        //    var validNewIds = await _context.mien_Kien_Thucs
        //        .Where(m => idsCanThem.Contains(m.Id_mien_kien_thuc) && !m.IsDelete)
        //        .Select(m => m.Id_mien_kien_thuc)
        //        .ToListAsync();

        //    var newLinks = validNewIds.Select(mId => new Mien_Kien_thuc_Khoa_hoc
        //    {
        //        Id_khoahoc = id_khoahoc,
        //        Id_mien_kien_thuc = mId,
        //        Createby = userGuid,
        //        Updateby = userGuid,
        //        Modifyby = userGuid,
        //        CreateDate = now,
        //        IsDelete = false
        //    }).ToList();

        //    _context.mien_Kien_Thuc_Khoa_Hocs.AddRange(newLinks);


        //    existing.Modify_Date = DateTime.Now;
        //    existing.Modifyby = userGuid;
        //    existing.Updateby = userGuid;

        //    await _context.SaveChangesAsync();

        //    var assignedMienIds = await _context.mien_Kien_Thuc_Khoa_Hocs
        //        .Where(m => m.Id_khoahoc == id_khoahoc && !m.IsDelete)
        //        .Select(m => m.Id_mien_kien_thuc)
        //        .ToListAsync();

        //    return Ok(new
        //    {
        //        Course = existing,
        //        MienIds = assignedMienIds
        //    });
        //}


        [Authorize(Roles = "admin, giáo viên")]
        [HttpPut, Route("capnhatkhoahocfull")]
        public async Task<IHttpActionResult> UpdateWithMien()
        {
            var request = HttpContext.Current.Request;
            var unvalidated = request.Unvalidated; 

            if (!int.TryParse(request["id_khoahoc"], out int id_khoahoc))
                return BadRequest("Thiếu id_khoahoc");

            var ci = (ClaimsIdentity)User.Identity;
            if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            var existing = await _context.khoa_Hocs.FindAsync(id_khoahoc);
            if (existing == null || existing.IsDelete)
                return NotFound();

            // --------- cập nhật các trường cơ bản ----------
            existing.Ten_khoa_hoc = request["Ten_khoa_hoc"];

            // HTML mô tả: đọc qua Unvalidated để không bị chặn
            var moTaHtml = unvalidated.Form["Mo_ta"] ?? unvalidated["Mo_ta"];
            existing.Mo_ta = moTaHtml ?? string.Empty;
            // (khuyến nghị) sanitize trước khi lưu/hiển thị, ví dụ với Ganss.XSS:
            // var sanitizer = new Ganss.XSS.HtmlSanitizer();
            // existing.Mo_ta = sanitizer.Sanitize(existing.Mo_ta);

            if (DateTime.TryParse(request["Ngay_bat_dau"], out var ngayBD))
                existing.Ngay_bat_dau = ngayBD;

            if (DateTime.TryParse(request["Ngay_ket_thuc"], out var ngayKT))
                existing.Ngay_ket_thuc = ngayKT;

            // --------- học phí ----------
            string hocPhiOption = request["HocPhiOption"];
            if (string.Equals(hocPhiOption, "free", StringComparison.OrdinalIgnoreCase))
            {
                existing.Gia_tien = 0;
            }
            else if (string.Equals(hocPhiOption, "paid", StringComparison.OrdinalIgnoreCase))
            {
                if (!decimal.TryParse(request["Gia_tien"], NumberStyles.Any, CultureInfo.InvariantCulture, out var giaTien))
                    return BadRequest("Thiếu hoặc sai định dạng giá tiền.");

                if (giaTien < 0) return BadRequest("Giá tiền không hợp lệ.");
                existing.Gia_tien = giaTien;
            }

            // --------- ảnh bìa ----------
            bool xoaAnhBia = bool.TryParse(request["XoaAnhBia"], out var xa) && xa;
            if (xoaAnhBia && !string.IsNullOrEmpty(existing.Anh_bia))
            {
                var rel = existing.Anh_bia.StartsWith("/") ? "~" + existing.Anh_bia : "~/" + existing.Anh_bia;
                var filePath = HttpContext.Current.Server.MapPath(rel);
                if (File.Exists(filePath)) File.Delete(filePath);
                existing.Anh_bia = null;
            }

            if (request.Files.Count > 0)
            {
                var file = request.Files[0];
                if (file != null && file.ContentLength > 0)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                    var folder = HttpContext.Current.Server.MapPath("~/Uploads/AnhBia");
                    Directory.CreateDirectory(folder);
                    var savePath = Path.Combine(folder, fileName);
                    file.SaveAs(savePath);
                    existing.Anh_bia = "/Uploads/AnhBia/" + fileName;
                }
            }

            // --------- miền kiến thức ----------
            var mienIdsRaw = unvalidated.Form["MienIds"] ?? request["MienIds"]; // đọc unvalidated cho chắc
            var newMienIds = !string.IsNullOrWhiteSpace(mienIdsRaw)
                ? mienIdsRaw.Split(',').Select(s => int.Parse(s.Trim())).Distinct().ToList()
                : new System.Collections.Generic.List<int>();

            var allLinks = await _context.mien_Kien_Thuc_Khoa_Hocs
                .Where(m => m.Id_khoahoc == id_khoahoc).ToListAsync();

            var oldMienIds = allLinks.Where(m => !m.IsDelete).Select(m => m.Id_mien_kien_thuc).ToList();
            var idsCanXoa = oldMienIds.Except(newMienIds).ToList();
            var idsCanThem = newMienIds.Except(oldMienIds).ToList();

            foreach (var link in allLinks.Where(m => idsCanXoa.Contains(m.Id_mien_kien_thuc) && !m.IsDelete))
            {
                link.IsDelete = true;
                link.Modifyby = userGuid;
            }

            // Phục hồi những link có sẵn nhưng bị soft-delete
            foreach (var link in allLinks.Where(m => idsCanThem.Contains(m.Id_mien_kien_thuc) && m.IsDelete).ToList())
            {
                link.IsDelete = false;
                link.Modifyby = userGuid;
                idsCanThem.Remove(link.Id_mien_kien_thuc);
            }

            // Thêm mới các miền còn thiếu
            var validNewIds = await _context.mien_Kien_Thucs
                .Where(m => idsCanThem.Contains(m.Id_mien_kien_thuc) && !m.IsDelete)
                .Select(m => m.Id_mien_kien_thuc)
                .ToListAsync();

            foreach (var mId in validNewIds)
            {
                _context.mien_Kien_Thuc_Khoa_Hocs.Add(new Mien_Kien_thuc_Khoa_hoc
                {
                    Id_khoahoc = id_khoahoc,
                    Id_mien_kien_thuc = mId,
                    Createby = userGuid,
                    Updateby = userGuid,
                    Modifyby = userGuid,
                    CreateDate = DateTime.Now,
                    IsDelete = false
                });
            }

            // --------- metadata ----------
            existing.Modify_Date = DateTime.Now;
            existing.Modifyby = userGuid;
            existing.Updateby = userGuid;

            await _context.SaveChangesAsync();

            var assignedMienIds = await _context.mien_Kien_Thuc_Khoa_Hocs
                .Where(m => m.Id_khoahoc == id_khoahoc && !m.IsDelete)
                .Select(m => m.Id_mien_kien_thuc)
                .ToListAsync();

            return Ok(new
            {
                Course = existing,
                MienIds = assignedMienIds
            });
        }








        [Authorize(Roles = "admin, giáo viên")]
        [HttpDelete, Route("xoakhoahoc")]
        public async Task<IHttpActionResult> Delete([FromUri(Name = "id_khoahoc")] int id)
        {
            var exist = await _context.khoa_Hocs.FindAsync(id);

            if (exist == null)
                return NotFound(); // Không tìm thấy khóa học

            if (exist.IsDelete)
                return Content(HttpStatusCode.Conflict, "Khóa học đã bị xóa trước đó.");

            // Lấy userId (GUID) từ claim
            var ci = (ClaimsIdentity)User.Identity;
            var userId = ci.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var userGuid = Guid.Parse(userId);
            if (!string.IsNullOrEmpty(exist.Anh_bia))
            {
                var filePath = HttpContext.Current.Server.MapPath("~" + exist.Anh_bia);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
                exist.Anh_bia = null; // clear cột ảnh bìa
            }
            // Đánh dấu xóa mềm
            exist.IsDelete = true;
            exist.Updateby = userGuid;
            exist.Modifyby = userGuid;
            exist.Modify_Date = DateTime.UtcNow;

            _context.Entry(exist).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Content(HttpStatusCode.NoContent, "Khóa học đã được xóa thành công.");
        }


        [Authorize(Roles = "admin")]
        [HttpDelete, Route("xoakhoahoc/hard")]
        public async Task<IHttpActionResult> DeleteHard([FromUri(Name = "id_khoahoc")] int id)
        {
            var exist = await _context.khoa_Hocs.FindAsync(id);
            if (exist == null)
                return NotFound();

            // Lấy userId (GUID) từ claim, nếu cần log
            var ci = (ClaimsIdentity)User.Identity;
            var userId = ci.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            if (!string.IsNullOrEmpty(exist.Anh_bia))
            {
                var filePath = HttpContext.Current.Server.MapPath("~" + exist.Anh_bia);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
                exist.Anh_bia = null; 
            }
            // Xóa thật bản ghi
            _context.khoa_Hocs.Remove(exist);
            await _context.SaveChangesAsync();

            return StatusCode(HttpStatusCode.NoContent);
        }


        //join khóa học miễn phí
        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpPost]
        [Route("joinkhoahoc")]
        public async Task<IHttpActionResult> JoinCourse([FromUri(Name = "id_khoahoc")] int id_khoahoc)
        {
            // Lấy user hiện tại
            var ci = (ClaimsIdentity)User.Identity;
            var userId = ci.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            var userGuid = Guid.Parse(userId);

            var now = DateTime.Now.AddHours(7);

            // 1) Check khóa học tồn tại + còn hạn (và tùy chọn: miễn phí)
            //var course = await _context.khoa_Hocs
            //    .FirstOrDefaultAsync(k => k.Id_khoahoc == id_khoahoc
            //                           && !k.IsDelete
            //                           && (k.Ngay_ket_thuc == null || k.Ngay_ket_thuc >= now)
            //                            && k.Gia_tien == 0); 

            var course = await _context.khoa_Hocs
                        .FirstOrDefaultAsync(k => k.Id_khoahoc == id_khoahoc
                                               && !k.IsDelete
                                               && (k.Ngay_ket_thuc == null || k.Ngay_ket_thuc >= now));




            if (course == null)
                return BadRequest("Khóa học không tồn tại, đã bị xóa hoặc đã hết hạn.");

            // 2) Đã tham gia chưa?
            var existed = await _context.khoa_Hoc_Users
                .FirstOrDefaultAsync(x => x.Id_khoahoc == id_khoahoc && x.UserId == userGuid);

            if (existed != null)
            {
                if (!existed.IsDeleted)
                    return BadRequest("Bạn đã tham gia khóa học này rồi.");

                // Khôi phục đăng ký nếu trước đây đã rời
                existed.IsDeleted = false;
                existed.JoinDate = now;
                await _context.SaveChangesAsync();
                return Ok(new { message = "Đã tham gia lại khóa học thành công." });
            }

            // 3) Tạo mới bản ghi tham gia
            var join = new Khoa_hoc_Users
            {
                Id_khoahoc = id_khoahoc,
                UserId = userGuid,
                JoinDate = now,
                IsDeleted = false
            };
            _context.khoa_Hoc_Users.Add(join);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã tham gia khóa học thành công." });
        }



        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _context.Dispose();
            base.Dispose(disposing);
        }
    }
}
