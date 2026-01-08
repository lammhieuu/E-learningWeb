using Elearning.Models;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;

namespace Elearning.Controllers
{
    [RoutePrefix("api/baocao")]
    public class BaocaoController : ApiController
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        [HttpGet]
        [Route("danhsachhocsinhtronglop")]
        [Authorize(Roles = "admin, giáo viên")]
        public async Task<IHttpActionResult> ExportDanhSachHocVienTrongKhoaHoc([FromUri(Name = "id_khoahoc")] int id_khoahoc)
        {
     
            var ci = (ClaimsIdentity)User.Identity;
            var userId = ci.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            var userGuid = Guid.Parse(userId);

            var course = await _context.khoa_Hocs
                .Where(k => k.Id_khoahoc == id_khoahoc && !k.IsDelete)
                .Select(k => new { k.Id_khoahoc, k.Ten_khoa_hoc, k.UserID })
                .FirstOrDefaultAsync();

            if (course == null)
                return BadRequest("Không tìm thấy khóa học.");

            if (User.IsInRole("giáo viên") && course.UserID != userGuid)
                return ResponseMessage(new HttpResponseMessage(HttpStatusCode.Forbidden)
                { ReasonPhrase = "Bạn không có quyền xuất danh sách của khóa học này." });

            var hocViens = await (from khu in _context.khoa_Hoc_Users
                                  join u in _context.Users on khu.UserId.ToString() equals u.Id
                                  where khu.Id_khoahoc == id_khoahoc && !khu.IsDeleted
                                  orderby u.DisplayName
                                  select new
                                  {
                                      u.DisplayName,
                                      u.Email
                                  }).ToListAsync();

            using (var package = new ExcelPackage())
            {
                var sheetName = $"Khoa_{course.Ten_khoa_hoc}".Replace('/', '-');
                var ws = package.Workbook.Worksheets.Add(sheetName);

                ws.Cells[1, 1].Value = $"Danh sách học viên - Khóa: {course.Ten_khoa_hoc}";
                ws.Cells[1, 1, 1, 3].Merge = true;
                ws.Cells[1, 1].Style.Font.Bold = true;

                ws.Cells[2, 1].Value = "STT";
                ws.Cells[2, 2].Value = "Họ và tên";
                ws.Cells[2, 3].Value = "Email";
                ws.Cells[2, 1, 2, 3].Style.Font.Bold = true;

                for (int i = 0; i < hocViens.Count; i++)
                {
                    ws.Cells[i + 3, 1].Value = i + 1;
                    ws.Cells[i + 3, 2].Value = hocViens[i].DisplayName;
                    ws.Cells[i + 3, 3].Value = hocViens[i].Email;
                }

                ws.Cells.AutoFitColumns();

                var bytes = package.GetAsByteArray();
                var result = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(bytes)
                };
                result.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                {
                    FileName = $"DS_HocVien_Khoa_{course.Ten_khoa_hoc}.xlsx"
                };
                result.Content.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

                return ResponseMessage(result);
            }
        }

        //báo cáo kết quả thi
        [Authorize(Roles = "admin, giáo viên")]
        [HttpGet]
        [Route("baocaoketquathi")]
        public async Task<IHttpActionResult> ExportKetQuaTheoDeThi([FromUri] int id_dethi)
        {
            // 1. Lấy tên đề thi
            var tenDeThi = await _context.dethi_Khoahocs
                .Where(x => x.Id_dethi == id_dethi && !x.IsDelete)
                .Select(x => x.Mo_ta)
                .FirstOrDefaultAsync();

            if (string.IsNullOrWhiteSpace(tenDeThi))
                return BadRequest("Không tìm thấy đề thi.");

            // 2. Lấy toàn bộ kết quả thi của đề
            var allResults = await (from kq in _context.baiThi_KetQua_KhoaHocs
                                    join u in _context.Users on kq.User_id.ToString() equals u.Id
                                    where kq.Id_dethi == id_dethi && !kq.IsDelete
                                    select new
                                    {
                                        u.UserName,
                                        u.Id,
                                        u.DisplayName,
                                        kq.Diem
                                    }).ToListAsync();

            // 3. Gom nhóm theo học sinh
            var thongKe = allResults
                        .GroupBy(x => new { x.Id, x.UserName, x.DisplayName }) 
                        .Select((g, index) => new
                        {
                            STT = index + 1,
                            TenHocSinh = g.Key.DisplayName, 
                            DiemCaoNhat = g.Max(x => x.Diem),
                            SoLanThiLai = Math.Max(0, g.Count() - 1)
                        }).ToList();


            // 4. Tạo Excel
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("KetQuaDeThi");

                // Dòng tiêu đề
                worksheet.Cells[1, 1].Value = $"Kết quả thi - Đề: {tenDeThi}";
                worksheet.Cells[1, 1, 1, 4].Merge = true;
                worksheet.Cells[1, 1].Style.Font.Bold = true;

                // Header
                worksheet.Cells[2, 1].Value = "STT";
                worksheet.Cells[2, 2].Value = "Họ và tên";
                worksheet.Cells[2, 3].Value = "Điểm cao nhất";
                worksheet.Cells[2, 4].Value = "Số lần thi lại";
                worksheet.Cells[2, 1, 2, 4].Style.Font.Bold = true;

                // Dữ liệu
                int row = 3;
                foreach (var item in thongKe)
                {
                    worksheet.Cells[row, 1].Value = item.STT;
                    worksheet.Cells[row, 2].Value = item.TenHocSinh;
                    worksheet.Cells[row, 3].Value = item.DiemCaoNhat;
                    worksheet.Cells[row, 4].Value = item.SoLanThiLai;
                    row++;
                }

                worksheet.Cells.AutoFitColumns();

                var stream = new MemoryStream(package.GetAsByteArray());

                
                var fileSafeTenDeThi = string.Concat(tenDeThi.Split(Path.GetInvalidFileNameChars()));

                var result = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(stream.ToArray())
                };
                result.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                {
                    FileName = $"KetQua_DeThi.xlsx"
                };
                result.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

                return ResponseMessage(result);
            }
        }


        [Authorize(Roles = "admin, giáo viên")]
        [HttpGet]
        [Route("thongke_excel")]
        public async Task<IHttpActionResult> ThongKeTienDo([FromUri] int id_khoahoc)
        {
            var khoaHoc = await _context.khoa_Hocs.FindAsync(id_khoahoc);
            if (khoaHoc == null || khoaHoc.IsDelete)
                return NotFound();

            // 1. Lấy danh sách học viên của khóa
            var hocVienIds = await _context.khoa_Hoc_Users
                .Where(x => x.Id_khoahoc == id_khoahoc && !x.IsDeleted)
                .Select(x => x.UserId.ToString())
                .ToListAsync();

            if (!hocVienIds.Any())
                return BadRequest("Khóa học chưa có học viên.");

            // 2. Lấy thông tin học viên
            var users = await _context.Users
                .Where(u => hocVienIds.Contains(u.Id))
                .Select(u => new { u.Id, u.DisplayName, u.Email })
                .ToListAsync();

            // 3. Lấy danh sách bài học
            var baiHocs = await _context.bai_Hocs
                .Where(b => b.Id_khoahoc == id_khoahoc && !b.IsDelete)
                .ToListAsync();

            if (!baiHocs.Any())
                return BadRequest("Khóa học chưa có bài học.");

            // 4. Lấy toàn bộ progress kèm thời lượng gốc của file
            var progressData = await _context.bai_Hoc_File_Progresses
                .Where(p => hocVienIds.Contains(p.UserId.ToString()))
                .Select(p => new
                {
                    p.UserId,
                    p.Bai_hoc_fileId,
                    p.IsPassed,
                    p.DurationWatched,
                    p.Thoi_gian_dung_video,
                    BaiHocId = p.Bai_hoc_file.Id_baihoc,
                    ThoiGianBaiGiang = p.Bai_hoc_file.Thoi_gian_bai_giang
                })
                .ToListAsync();

            using (var package = new OfficeOpenXml.ExcelPackage())
            {
                // Tạo sheet duy nhất
                var ws = package.Workbook.Worksheets.Add("ThongKe");
                int row = 1;

                foreach (var bh in baiHocs)
                {
                    // Ghi tiêu đề bài học
                    ws.Cells[row, 1].Value = $"Bài học: {bh.Ten_bai_hoc}";
                    ws.Cells[row, 1, row, 4].Merge = true;
                    ws.Cells[row, 1, row, 4].Style.Font.Bold = true;
                    ws.Cells[row, 1, row, 4].Style.Font.Size = 14;
                    ws.Cells[row, 1, row, 4].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
                    row++;

                    // Header
                    ws.Cells[row, 1].Value = "STT";
                    ws.Cells[row, 2].Value = "Tên học viên";
                    ws.Cells[row, 3].Value = "Email";
                    ws.Cells[row, 4].Value = "Tiến độ (%)";

                    using (var header = ws.Cells[row, 1, row, 4])
                    {
                        header.Style.Font.Bold = true;
                        header.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        header.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                        header.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        header.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        header.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        header.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        header.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        header.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    }

                    row++;
                    int stt = 1;

                    foreach (var hv in users)
                    {
                        var hvProgress = progressData
                            .Where(p => p.UserId.ToString() == hv.Id && p.BaiHocId == bh.Id_baihoc)
                            .ToList();

                        int percent = 0;
                        if (hvProgress.Any())
                        {
                            int tongFile = hvProgress.Count;
                            double tongPhanTram = 0;

                            foreach (var p in hvProgress)
                            {
                                if (p.ThoiGianBaiGiang.TotalSeconds <= 0)
                                    continue;

                                if (p.IsPassed)
                                {
                                    tongPhanTram += 100;
                                }
                                else
                                {
                                    double thoiGianDaXem = Math.Max(
                                        p.DurationWatched.TotalSeconds,
                                        p.Thoi_gian_dung_video.TotalSeconds
                                    );
                                    double tiLe = (thoiGianDaXem / p.ThoiGianBaiGiang.TotalSeconds) * 100;
                                    tongPhanTram += Math.Min(100, tiLe);
                                }
                            }

                            percent = tongFile > 0 ? (int)(tongPhanTram / tongFile) : 0;
                        }

                        ws.Cells[row, 1].Value = stt++;
                        ws.Cells[row, 2].Value = hv.DisplayName ?? "";
                        ws.Cells[row, 3].Value = hv.Email ?? "";
                        ws.Cells[row, 4].Value = percent;

                        ws.Cells[row, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                        using (var dataRow = ws.Cells[row, 1, row, 4])
                        {
                            dataRow.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            dataRow.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            dataRow.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            dataRow.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        }

                        row++;
                    }

                    // Dòng trống ngăn cách giữa các bài
                    row++;
                }

                ws.Cells.AutoFitColumns();

                var stream = new MemoryStream(package.GetAsByteArray());
                var result = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(stream.ToArray())
                };
                result.Content.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                result.Content.Headers.ContentDisposition =
                    new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                    {
                        FileName = $"ThongKeTienDo_{RemoveDiacritics(khoaHoc.Ten_khoa_hoc)}.xlsx"
                    };

                return ResponseMessage(result);
            }
        }

        public static string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            var normalized = text.Normalize(System.Text.NormalizationForm.FormD);
            var builder = new System.Text.StringBuilder();
            foreach (var c in normalized)
            {
                var unicodeCategory = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(c);
                }
            }
            return builder.ToString().Normalize(System.Text.NormalizationForm.FormC);
        }

        public static string MakeSafeFileName(string text)
        {
        
            var noDiacritics = RemoveDiacritics(text);


            foreach (var c in Path.GetInvalidFileNameChars())
            {
                noDiacritics = noDiacritics.Replace(c, '_');
            }

 
            noDiacritics = noDiacritics.Replace(" ", "_");

            return noDiacritics;
        }














    }
}
