using Elearning.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Data.Entity;
using System.Text;

namespace Elearning.Controllers
{
    [RoutePrefix("api/khoahocfile")]
    public class KhoaHocFileController : ApiController
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        // danh sách khóa học
        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpGet]
        [Route("list")]
        public async Task<IHttpActionResult> GetFiles([FromUri] int id_khoahoc)
        {
            if (id_khoahoc <= 0)
                return BadRequest("Thiếu id_khoahoc");

            var files = await _context.khoa_Hoc_Files
                .Where(f => f.Id_khoahoc == id_khoahoc && !f.IsDelete)
                .Select(f => new
                {
                    f.Id,
                    f.Ten_file,
                    f.Loai_file,
                    f.File_size,
                    f.File_path,
                    f.Modify_Date
                })
                .OrderByDescending(f => f.Modify_Date)
                .ToListAsync();

            return Ok(files);
        }


        [Authorize(Roles = "admin, giáo viên")]
        [HttpPost]
        [Route("upload")]
        public async Task<IHttpActionResult> Upload()
        {
            var httpRequest = HttpContext.Current.Request;

            if (!int.TryParse(httpRequest["id_khoahoc"], out int id_khoahoc))
                return BadRequest("Thiếu id_khoahoc");

            if (httpRequest.Files.Count == 0)
                return BadRequest("Chưa chọn file nào để upload");

            var ci = (ClaimsIdentity)User.Identity;
            var userId = ci.FindFirst("userId")?.Value;
            if (!Guid.TryParse(userId, out var userGuid))
                return Unauthorized();

            // Lấy danh sách loại file cho phép từ Web.config (đuôi file)
            string allowedExtConfig = ConfigurationManager.AppSettings["Khoahocfile"];
            var allowedExts = allowedExtConfig.Split(',')
                                              .Select(e => e.Trim().ToLower())
                                              .ToList();

            string folderPath = HttpContext.Current.Server.MapPath("~/Uploads/KhoaHocFiles/");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var results = new List<object>();

            foreach (string fileKey in httpRequest.Files)
            {
                var postedFile = httpRequest.Files[fileKey];
                if (postedFile == null || postedFile.ContentLength == 0) continue;

                string originalFileName = Path.GetFileName(postedFile.FileName);
                string fileExt = Path.GetExtension(originalFileName).ToLower();

                if (!allowedExts.Contains(fileExt))
                    return BadRequest($"Định dạng {fileExt} không được phép upload. Chỉ cho phép: {string.Join(", ", allowedExts)}");

       
                string mimeType = postedFile.ContentType;

              
                string newFileName = $"{Guid.NewGuid()}{fileExt}";
                string fullPath = Path.Combine(folderPath, newFileName);

                postedFile.SaveAs(fullPath);

                var entity = new Khoa_hoc_file
                {
                    Ten_file = originalFileName,            // tên gốc
                    Loai_file = mimeType,                   // MIME type (application/pdf, image/png, video/mp4,…)
                    File_path = $"/Uploads/KhoaHocFiles/{newFileName}",
                    File_size = postedFile.ContentLength,
                    Createby = userGuid,
                    Updateby = userGuid,
                    Modifyby = userGuid,
                    Modify_Date = DateTime.Now,
                    IsDelete = false,
                    UserID = userGuid,
                    Id_khoahoc = id_khoahoc
                };

                _context.khoa_Hoc_Files.Add(entity);
                await _context.SaveChangesAsync();

                results.Add(new
                {
                    entity.Id,
                    entity.Ten_file,
                    entity.Loai_file,   // giờ là MIME type
                    entity.File_size,
                    entity.File_path
                });
            }

            return Ok(new
            {
                message = "Upload thành công",
                files = results
            });
        }


        // down load file
        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpGet]
        [Route("download")]
        public IHttpActionResult Download([FromUri] int id_file)
        {
            if (id_file <= 0)
                return BadRequest("Thiếu id file");

            var file = _context.khoa_Hoc_Files
                .FirstOrDefault(f => f.Id == id_file && !f.IsDelete);

            if (file == null) return NotFound();

            string fullPath = HttpContext.Current.Server.MapPath(file.File_path);
            if (!System.IO.File.Exists(fullPath)) return NotFound();

            var response = new HttpResponseMessage(HttpStatusCode.OK);
            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            response.Content = new StreamContent(stream);

     
            string mimeType = !string.IsNullOrEmpty(file.Loai_file)
                ? file.Loai_file
                : MimeMapping.GetMimeMapping(file.Ten_file);
            response.Content.Headers.ContentType = new MediaTypeHeaderValue(mimeType);

 
            string originalFileName = Path.GetFileName(file.Ten_file);
            string safeFileName = RemoveDiacritics(Path.GetFileNameWithoutExtension(originalFileName))
                                    .Replace(" ", "_")   
                                    + Path.GetExtension(originalFileName);

           
            var cd = new ContentDispositionHeaderValue("attachment")
            {
                FileName = safeFileName
            };
            response.Content.Headers.ContentDisposition = cd;

            return ResponseMessage(response);
        }

        // đổi tên fiel k dấu
        private static string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            var normalized = text.Normalize(System.Text.NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in normalized)
            {
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) !=
                    System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            return sb.ToString().Normalize(System.Text.NormalizationForm.FormC);
        }






        [Authorize(Roles = "admin, giáo viên")]
        [HttpDelete]
        [Route("delete")]
        public async Task<IHttpActionResult> Delete([FromUri] int id_file)
        {
            if (id_file <= 0)
                return BadRequest("Thiếu id_file");

            var file = await _context.khoa_Hoc_Files.FindAsync(id_file);
            if (file == null) return NotFound();

            string fullPath = HttpContext.Current.Server.MapPath(file.File_path);

            // Xóa file vật lý
            if (File.Exists(fullPath))
            {
                try
                {
                    File.Delete(fullPath);
                }
                catch (Exception ex)
                {
                    return InternalServerError(new Exception($"Không thể xóa file vật lý: {ex.Message}"));
                }
            }

            
            _context.khoa_Hoc_Files.Remove(file);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Xóa file thành công" });
        }



    }
}
