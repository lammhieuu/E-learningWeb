using Elearning.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Configuration;
using System.Web.Http.Description;
using Newtonsoft.Json.Linq;
using HtmlAgilityPack;
using Google.Apis.Services;
using Google.Apis.YouTube.v3;
using Google.Apis.YouTube.v3.Data;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;
namespace Elearning.Controllers
{
    [RoutePrefix("api/baihocfile")]
    public class BaiHocFileController : ApiController
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();


        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpGet, Route("baihoc/{baihocId:int}")]
        public async Task<IHttpActionResult> GetByBaiHoc(int baihocId)
        {
            var list = await _context.bai_Hoc_Files
                .Where(f => f.Id_baihoc == baihocId && !f.IsDelete)
                .ToListAsync();
            return Ok(list);
        }

        // GET api/lophoc/xemdanhsachxoamem
        //[Authorize(Roles = "admin")]
        //[HttpGet, Route("danhsachlophoc/daxoa")]
        //public async Task<IHttpActionResult> GetAllDelete()
        //{
        //    var list = await _context.lop_Hocs
        //                             .Where(l => l.IsDelete == true)
        //                             .ToListAsync();
        //    return Ok(list);
        //}



        //import
        private string GetYouTubeVideoId(string url)
        {
            try
            {
                var uri = new Uri(url);
                var host = uri.Host.ToLower();

                if (host.Contains("youtu.be"))
                {
                    // https://youtu.be/DxTs3XFejiw
                    return uri.AbsolutePath.Trim('/');
                }
                else if (host.Contains("youtube.com"))
                {
                    // https://www.youtube.com/watch?v=DxTs3XFejiw
                    var query = HttpUtility.ParseQueryString(uri.Query);
                    return query["v"];
                }
            }
            catch
            {
                // ignore
            }
            return null;
        }
        // upload file
        //        [Authorize(Roles = "admin, giáo viên")]
        //        [HttpPost, Route("upload")]
        //        [ResponseType(typeof(IEnumerable<Bai_hoc_file>))]
        //        public async Task<IHttpActionResult> Upload([FromUri(Name = "id_baihoc")] int baihocId)
        //        {
        //            // 1. Kiểm tra bài học tồn tại
        //            var baihoc = await _context.bai_Hocs
        //                .FirstOrDefaultAsync(b => b.Id_baihoc == baihocId && !b.IsDelete);
        //            if (baihoc == null)
        //                return BadRequest("Bài học không tồn tại.");

        //            // 2. Chỉ nhận multipart/form-data
        //            if (!Request.Content.IsMimeMultipartContent())
        //                return BadRequest("Chỉ hỗ trợ upload multipart/form-data.");

        //            // 3. Lấy userId từ claim
        //            var ci = (ClaimsIdentity)User.Identity;
        //            if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
        //                return Unauthorized();

        //            // 4. Đọc cấu hình
        //            var appSettings = ConfigurationManager.AppSettings;
        //            var allowedExt = (appSettings["AllowedFileExtensions"] ?? "")
        //                                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
        //                                    .Select(x => x.Trim().ToLowerInvariant())
        //                                    .ToHashSet();
        //            var folderMappings = appSettings.AllKeys
        //                                    .Where(k => !k.Equals("AllowedFileExtensions", StringComparison.OrdinalIgnoreCase))
        //                                    .ToDictionary(
        //                                        k => k,
        //                                        k => (appSettings[k] ?? "")
        //                                             .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
        //                                             .Select(x => x.Trim().ToLowerInvariant())
        //                                             .ToArray()
        //                                    );

        //            // 5. Chuẩn bị thư mục gốc
        //            var root = HttpContext.Current.Server.MapPath("~/Uploads/BaiHocFiles");
        //            Directory.CreateDirectory(root);

        //            // 6. Đọc multipart
        //            var provider = new MultipartMemoryStreamProvider();
        //            await Request.Content.ReadAsMultipartAsync(provider);

        //            var now = DateTime.UtcNow;
        //            var created = new List<Bai_hoc_file>();
        //            TimeSpan? pendingDuration = null;
        //            foreach (var part in provider.Contents)
        //            {
        //                var disp = part.Headers.ContentDisposition;
        //                var field = disp.Name?.Trim('"').ToLower();

        //                if (field == "thoi_gian_bai_giang")
        //                {
        //                    var text = (await part.ReadAsStringAsync()).Trim();
        //                    if (TimeSpan.TryParse(text, out var ts))
        //                        pendingDuration = ts;
        //                    continue;
        //                }
        //                // A) Upload file thật
        //                if (!string.IsNullOrEmpty(disp.FileName))
        //                {
        //                    var origName = disp.FileName.Trim('"');
        //                    var ext = Path.GetExtension(origName).ToLowerInvariant();
        //                    if (!allowedExt.Contains(ext))
        //                        return BadRequest($"Không cho phép định dạng {ext}");

        //                    var group = folderMappings
        //                                     .FirstOrDefault(kvp => kvp.Value.Contains(ext))
        //                                     .Key ?? "Others";
        //                    var folder = Path.Combine(root, group);
        //                    Directory.CreateDirectory(folder);

        //                    var data = await part.ReadAsByteArrayAsync();
        //                    var serverName = $"{Guid.NewGuid()}{ext}";
        //                    File.WriteAllBytes(Path.Combine(folder, serverName), data);
        //                    var mime = part.Headers.ContentType?.MediaType ?? "application/octet-stream";
        //                    // chỉ nhận video nếu mime type bắt đầu bằng "video/"
        //                    if (mime.StartsWith("video/") || mime == "application/pdf")
        //                    {
        //                        var files = await _context.bai_Hoc_Files
        //                            .Where(f => f.Id_baihoc == baihocId && !f.IsDelete)
        //                            .ToListAsync();

        //                        bool isFileHasTime = pendingDuration != null && pendingDuration > TimeSpan.Zero;

        //                        if (isFileHasTime)
        //                        {
        //                            bool hasExistingValidFile = files.Any(f =>
        //                                (f.Loai_file.StartsWith("video/") || f.Loai_file == "application/pdf") &&
        //                                f.Thoi_gian_bai_giang != null &&
        //                                f.Thoi_gian_bai_giang > TimeSpan.Zero);

        //                            if (hasExistingValidFile)
        //                            {
        //                                return BadRequest("Chỉ được phép có 1 video hoặc 1 PDF có thời gian bài giảng > 0.");
        //                            }
        //                        }

        //                        // Nếu không có thời gian (null hoặc = 0), vẫn cho phép upload
        //                    }

        //                    // xử lí file




        //                    created.Add(new Bai_hoc_file
        //                    {
        //                        Ten_file = origName,
        //                        Loai_file = mime,
        //                        //Loai_file_goc = mime,
        //                        File_path = $"/Uploads/BaiHocFiles/{group}/{serverName}",
        //                        File_size = data.LongLength,

        //                        VideoDescription = null,
        //                        ThumbnailUrl = null,
        //                        SiteName = null,
        //                        Id_baihoc = baihocId,
        //                        Createby = userGuid,
        //                        Updateby = userGuid,
        //                        Modifyby = userGuid,
        //                        Modify_Date = now,
        //                        IsDelete = false,
        //                        UserID = userGuid,
        //                        Thoi_gian_bai_giang = pendingDuration ?? TimeSpan.Zero
        //                    });
        //                    pendingDuration = null;
        //                    continue;
        //                }




        //                //if (!string.IsNullOrEmpty(disp.FileName))
        //                //{
        //                //    var origName = disp.FileName.Trim('"');
        //                //    var ext = Path.GetExtension(origName).ToLowerInvariant();
        //                //    if (!allowedExt.Contains(ext))
        //                //        return BadRequest($"Không cho phép định dạng {ext}");

        //                //    var group = folderMappings
        //                //                     .FirstOrDefault(kvp => kvp.Value.Contains(ext))
        //                //                     .Key ?? "Others";
        //                //    var folder = Path.Combine(root, group);
        //                //    Directory.CreateDirectory(folder);

        //                //    var data = await part.ReadAsByteArrayAsync();

        //                //    // 🔹 File tạm gốc
        //                //    string tempFilePath = Path.Combine(folder, $"{Guid.NewGuid()}{ext}");
        //                //    File.WriteAllBytes(tempFilePath, data);

        //                //    // 🔹 File cuối cùng mặc định là file tạm
        //                //    string finalFilePath = tempFilePath;
        //                //    string finalFileName = Path.GetFileName(tempFilePath);

        //                //    var mime = part.Headers.ContentType?.MediaType ?? "application/octet-stream";

        //                //    // 🔹 Rule: chỉ 1 video/pdf có thời gian > 0
        //                //    if ((mime.StartsWith("video/") || mime == "application/pdf")
        //                //        && pendingDuration != null && pendingDuration > TimeSpan.Zero)
        //                //    {
        //                //        var files = await _context.bai_Hoc_Files
        //                //            .Where(f => f.Id_baihoc == baihocId && !f.IsDelete)
        //                //            .ToListAsync();

        //                //        bool hasExistingValidFile = files.Any(f =>
        //                //            (f.Loai_file.StartsWith("video/") || f.Loai_file == "application/pdf") &&
        //                //            f.Thoi_gian_bai_giang != null &&
        //                //            f.Thoi_gian_bai_giang > TimeSpan.Zero);

        //                //        if (hasExistingValidFile)
        //                //        {
        //                //            return BadRequest("Chỉ được phép có 1 video hoặc 1 PDF có thời gian bài giảng > 0.");
        //                //        }
        //                //    }

        //                //    // 🔹 Nếu là VIDEO → convert sang H.264
        //                //    if (mime.StartsWith("video/"))
        //                //    {
        //                //        try
        //                //        {
        //                //            finalFileName = $"{Guid.NewGuid()}.mp4";
        //                //            finalFilePath = Path.Combine(folder, finalFileName);

        //                //            var ffmpeg = new ProcessStartInfo
        //                //            {
        //                //                FileName = @"C:\Users\livem\Downloads\New folder\ffmpeg-7.1.1-full_build\bin\ffmpeg.exe",
        //                //                Arguments = $"-y -i \"{tempFilePath}\" -c:v libx264 -crf 23 -preset medium -c:a aac \"{finalFilePath}\"",
        //                //                RedirectStandardError = true,
        //                //                UseShellExecute = false,
        //                //                CreateNoWindow = true
        //                //            };

        //                //            string errors;
        //                //            using (var process = Process.Start(ffmpeg))
        //                //            {
        //                //                errors = process.StandardError.ReadToEnd();
        //                //                process.WaitForExit();

        //                //                if (process.ExitCode != 0)
        //                //                    return BadRequest("FFmpeg lỗi khi convert video: " + errors);
        //                //            }

        //                //            File.Delete(tempFilePath); 
        //                //            mime = "video/mp4";        
        //                //        }
        //                //        catch (Exception ex)
        //                //        {
        //                //            return BadRequest("Lỗi convert video sang H.264: " + ex.Message);
        //                //        }
        //                //    }
        //                //    // 🔹 Nếu PDF hoặc file khác → giữ nguyên (finalFilePath đã là file gốc)

        //                //    // 🔹 Thêm DB record
        //                //    created.Add(new Bai_hoc_file
        //                //    {
        //                //        Ten_file = origName,
        //                //        Loai_file = mime,
        //                //        File_path = $"/Uploads/BaiHocFiles/{group}/{finalFileName}",
        //                //        File_size = new FileInfo(finalFilePath).Length,
        //                //        VideoDescription = null,
        //                //        ThumbnailUrl = null,
        //                //        SiteName = null,
        //                //        Id_baihoc = baihocId,
        //                //        Createby = userGuid,
        //                //        Updateby = userGuid,
        //                //        Modifyby = userGuid,
        //                //        Modify_Date = now,
        //                //        IsDelete = false,
        //                //        UserID = userGuid,
        //                //        Thoi_gian_bai_giang = pendingDuration ?? TimeSpan.Zero
        //                //    });

        //                //    pendingDuration = null;
        //                //    continue;
        //                //}




        //                // B) Upload link-video hoặc link-document
        //                if (field != null && field.StartsWith("link-"))
        //                {
        //                    var linkType = field.Substring("link-".Length); // "video" hoặc "document"
        //                    var link = (await part.ReadAsStringAsync()).Trim();
        //                    if (!Uri.IsWellFormedUriString(link, UriKind.Absolute))
        //                        return BadRequest("Link không hợp lệ.");

        //                    // Xác định loại file lưu vào CSDL
        //                    string loaiFile, videoTitle, description = null, thumbnail = null;
        //                    var siteName = new Uri(link).Host;


        //                    if (linkType == "video")
        //                    {
        //                        loaiFile = link.ToLower().Contains("youtube") ? "youtube" : "video";
        //                        videoTitle = Path.GetFileName(new Uri(link).LocalPath) ?? link;

        //                        if (loaiFile == "youtube")
        //                        {
        //                            // Lấy videoId từ URL
        //                            string videoId = GetYouTubeVideoId(link);
        //                            if (!string.IsNullOrEmpty(videoId))
        //                            {
        //                                try
        //                                {
        //                                    // Khởi tạo YouTubeService với API key
        //                                    var youtubeService = new YouTubeService(new BaseClientService.Initializer
        //                                    {
        //                                        ApiKey = "AIzaSyAN3jt8rHNeLzbcoM4iUVmqvKYEBZrT53Q",  
        //                                        ApplicationName = "YourAppName"
        //                                    });

        //                                    // Tạo request lấy thông tin snippet
        //                                    var request = youtubeService.Videos.List("snippet");
        //                                    request.Id = videoId;

        //                                    // Gọi API
        //                                    var response = await request.ExecuteAsync();
        //                                    var item = response.Items.FirstOrDefault();
        //                                    if (item != null)
        //                                    {
        //                                        var snippet = item.Snippet;
        //                                        videoTitle = snippet.Title;

        //                                        thumbnail = snippet.Thumbnails.Medium.Url;

        //                                        description = snippet.Description;
        //                                    }
        //                                }
        //                                catch (Exception ex)
        //                                {
        //                                    // nếu lỗi, giữ nguyên videoTitle ban đầu hoặc log ex
        //                                }
        //                            }
        //                        }
        //                    }
        //                    else if (linkType == "document")
        //                    {
        //                        var lower = link.ToLower();
        //                        if (lower.Contains("presentation"))
        //                            loaiFile = "Presentations";
        //                        else if (lower.Contains("spreadsheets"))
        //                            loaiFile = "Excel";
        //                        else if (lower.Contains("document"))
        //                            loaiFile = "Words";
        //                        else
        //                            loaiFile = "document";
        //                        try
        //                        {
        //                            using (var http = new HttpClient())
        //                            {
        //                                var html = await http.GetStringAsync(link);
        //                                var doc = new HtmlDocument();
        //                                doc.LoadHtml(html);

        //                                // Helper để lấy content của meta[property="og:..."]
        //                                string Og(string prop) =>
        //                                    doc.DocumentNode
        //                                       .SelectSingleNode($"//meta[@property='og:{prop}']")
        //                                       ?.GetAttributeValue("content", null);

        //                                videoTitle = Og("title") ?? Og("og:title") ?? siteName;
        //                                description = Og("description") ?? Og("og:description") ?? null;
        //                                thumbnail = Og("image") ?? Og("og:image") ?? null;
        //                                siteName = Og("site_name") ?? siteName;
        //                            }
        //                        }
        //                        catch
        //                        {
        //                            // fallback nếu lỗi
        //                            videoTitle = Path.GetFileName(new Uri(link).LocalPath) ?? link;
        //                        }
        //                        //videoTitle = Path.GetFileName(new Uri(link).LocalPath) ?? link;
        //                    }
        //                    else
        //                    {
        //                        return BadRequest("Chỉ chấp nhận link-video hoặc link-document.");
        //                    }

        //                    created.Add(new Bai_hoc_file
        //                    {
        //                        Ten_file = videoTitle,
        //                        Loai_file = loaiFile,
        //                        File_path = link,
        //                        File_size = 0,

        //                        VideoDescription = description,
        //                        ThumbnailUrl = thumbnail,
        //                        SiteName = siteName,
        //                        Id_baihoc = baihocId,
        //                        Createby = userGuid,
        //                        Updateby = userGuid,
        //                        Modifyby = userGuid,
        //                        Modify_Date = now,
        //                        IsDelete = false,
        //                        UserID = userGuid,
        //                        Thoi_gian_bai_giang = pendingDuration ?? TimeSpan.Zero
        //,
        //                    });
        //                    pendingDuration = null;
        //                }
        //            }

        //            // 7. Lưu database
        //            _context.bai_Hoc_Files.AddRange(created);
        //            await _context.SaveChangesAsync();

        //            // 8. Trả về metadata
        //            var result = created.Select(f => new
        //            {
        //                f.Id,
        //                f.Ten_file,
        //                f.Loai_file,
        //                //f.Loai_file_goc,
        //                Url = f.File_path,
        //                f.File_size,
        //                f.VideoDescription,
        //                f.ThumbnailUrl,
        //                f.SiteName,
        //                f.Thoi_gian_bai_giang,
        //                f.Id_baihoc
        //            });

        //            return Ok(result);
        //        }




        // upload test
        [Authorize(Roles = "admin, giáo viên")]
        [HttpPost, Route("upload")]
        [ResponseType(typeof(IEnumerable<object>))]
        public async Task<IHttpActionResult> Upload([FromUri(Name = "id_baihoc")] int baihocId)
        {

            var baihoc = await _context.bai_Hocs
                .FirstOrDefaultAsync(b => b.Id_baihoc == baihocId && !b.IsDelete);
            if (baihoc == null)
                return BadRequest("Bài học không tồn tại.");

            if (!Request.Content.IsMimeMultipartContent())
                return BadRequest("Chỉ hỗ trợ upload multipart/form-data.");

            var ci = (ClaimsIdentity)User.Identity;
            if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            var appSettings = ConfigurationManager.AppSettings;

            var allowedExt = (appSettings["AllowedFileExtensions"] ?? "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim().ToLowerInvariant())
                .ToHashSet();

            var folderMappings = appSettings.AllKeys
                .Where(k => !k.Equals("AllowedFileExtensions", StringComparison.OrdinalIgnoreCase))
                .ToDictionary(
                    k => k,
                    k => (appSettings[k] ?? "")
                         .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                         .Select(x => x.Trim().ToLowerInvariant())
                         .ToArray()
                );

            var root = HttpContext.Current.Server.MapPath("~/Uploads/BaiHocFiles");
            Directory.CreateDirectory(root);

            var chunksBase = Path.Combine(root, ".chunks");
            Directory.CreateDirectory(chunksBase);
            CleanupOldChunks(chunksBase, TimeSpan.FromDays(2));

            var provider = new MultipartMemoryStreamProvider();
            await Request.Content.ReadAsMultipartAsync(provider);

            var now = DateTime.UtcNow;
            var created = new List<Bai_hoc_file>();
            TimeSpan? pendingDuration = null;

            foreach (var part in provider.Contents)
            {
                var disp = part.Headers.ContentDisposition;
                var field = disp.Name?.Trim('"').ToLower();

                if (field == "thoi_gian_bai_giang")
                {
                    var text = (await part.ReadAsStringAsync()).Trim();
                    if (TimeSpan.TryParse(text, out var ts))
                        pendingDuration = ts;
                    continue;
                }

                if (!string.IsNullOrEmpty(disp.FileName))
                {
                    var origName = disp.FileName.Trim('"');

                    var uploadId = GetHeader("X-Upload-Id");
                    var chunkIndexHeader = GetHeader("X-Chunk-Index");
                    var totalChunksHeader = GetHeader("X-Total-Chunks");
                    var clientFileName = GetHeader("X-File-Name") ?? origName;
                    var clientMime = GetHeader("X-Mime-Type") ?? (part.Headers.ContentType?.MediaType ?? "application/octet-stream");
                    var durationHeader = GetHeader("X-Lesson-Duration");

                    int chunkIndex = -1;
                    int totalChunks = -1;
                    bool hasChunkIndex = int.TryParse(chunkIndexHeader, out chunkIndex);
                    bool hasTotalChunks = int.TryParse(totalChunksHeader, out totalChunks);

                    bool isChunked = !string.IsNullOrWhiteSpace(uploadId)
                                     && hasChunkIndex
                                     && hasTotalChunks
                                     && totalChunks > 0;

                    var ext = Path.GetExtension(clientFileName).ToLowerInvariant();
                    if (!allowedExt.Contains(ext))
                        return BadRequest($"Không cho phép định dạng {ext}");

                    var group = folderMappings.FirstOrDefault(kvp => kvp.Value.Contains(ext)).Key ?? "Others";
                    var finalFolder = Path.Combine(root, group);
                    Directory.CreateDirectory(finalFolder);

                    if (isChunked)
                    {
                        // Lưu chunk
                        var chunksRoot = Path.Combine(chunksBase, uploadId);
                        Directory.CreateDirectory(chunksRoot);

                        var chunkPath = Path.Combine(chunksRoot, $"{chunkIndex}.part");
                        var cdata = await part.ReadAsByteArrayAsync();
                        File.WriteAllBytes(chunkPath, cdata);

                        if (chunkIndex < totalChunks - 1)
                        {
                            return Content(HttpStatusCode.Accepted, new
                            {
                                message = "Chunk received",
                                uploadId,
                                chunkIndex,
                                totalChunks
                            });
                        }

                        for (int i = 0; i < totalChunks; i++)
                        {
                            var expect = Path.Combine(chunksRoot, $"{i}.part");
                            if (!File.Exists(expect))
                                return BadRequest($"Thiếu chunk {i}/{totalChunks - 1} cho uploadId={uploadId}.");
                        }

                        // duration
                        TimeSpan? duration = pendingDuration;
                        if (!string.IsNullOrWhiteSpace(durationHeader) &&
                            TimeSpan.TryParse(durationHeader, out var tsHeader))
                        {
                            duration = tsHeader;
                        }

                        var mimeFinal = !string.IsNullOrWhiteSpace(clientMime)
                            ? clientMime
                            : MimeMapping.GetMimeMapping(clientFileName);

                        if (mimeFinal.StartsWith("video/") || mimeFinal == "application/pdf")
                        {
                            bool isFileHasTime = duration != null && duration > TimeSpan.Zero;

                            if (isFileHasTime)
                            {
                                var files = await _context.bai_Hoc_Files
                                    .Where(f => f.Id_baihoc == baihocId && !f.IsDelete)
                                    .ToListAsync();

                                bool hasExistingValidFile = files.Any(f =>
                                    (f.Loai_file.StartsWith("video/") || f.Loai_file == "application/pdf") &&
                                    f.Thoi_gian_bai_giang != null &&
                                    f.Thoi_gian_bai_giang > TimeSpan.Zero);

                                if (hasExistingValidFile)
                                    return BadRequest("Chỉ được phép có 1 video hoặc 1 PDF có thời gian bài giảng > 0.");
                            }
                        }

                        // Ghép file
                        var serverName = $"{Guid.NewGuid()}{ext}";
                        var finalPath = Path.Combine(finalFolder, serverName);
                        using (var outStream = File.Create(finalPath))
                        {
                            for (int i = 0; i < totalChunks; i++)
                            {
                                var partPath = Path.Combine(chunksRoot, $"{i}.part");
                                using (var inStream = File.OpenRead(partPath))
                                {
                                    await inStream.CopyToAsync(outStream);
                                }
                            }
                        }
                        long finalSize = new FileInfo(finalPath).Length;

                        // Dọn rác
                        try { Directory.Delete(chunksRoot, true); } catch { /* ignore */ }

                        // Ghi DB
                        created.Add(new Bai_hoc_file
                        {
                            Ten_file = clientFileName,
                            Loai_file = mimeFinal,
                            File_path = $"/Uploads/BaiHocFiles/{group}/{serverName}",
                            File_size = finalSize,

                            VideoDescription = null,
                            ThumbnailUrl = null,
                            SiteName = null,
                            Id_baihoc = baihocId,
                            Createby = userGuid,
                            Updateby = userGuid,
                            Modifyby = userGuid,
                            Modify_Date = DateTime.UtcNow,
                            IsDelete = false,
                            UserID = userGuid,
                            Thoi_gian_bai_giang = duration ?? TimeSpan.Zero
                        });

                        pendingDuration = null;
                        continue;
                    }
                    else
                    {
                        // Không chunked -> lưu thẳng
                        var data = await part.ReadAsByteArrayAsync();
                        var serverName = $"{Guid.NewGuid()}{ext}";
                        var path = Path.Combine(finalFolder, serverName);
                        File.WriteAllBytes(path, data);

                        var mime = clientMime;
                        if (string.IsNullOrWhiteSpace(mime))
                            mime = part.Headers.ContentType?.MediaType ?? "application/octet-stream";

                        if (mime.StartsWith("video/") || mime == "application/pdf")
                        {
                            var files = await _context.bai_Hoc_Files
                                .Where(f => f.Id_baihoc == baihocId && !f.IsDelete)
                                .ToListAsync();

                            bool isFileHasTime = pendingDuration != null && pendingDuration > TimeSpan.Zero;
                            if (isFileHasTime)
                            {
                                bool hasExistingValidFile = files.Any(f =>
                                    (f.Loai_file.StartsWith("video/") || f.Loai_file == "application/pdf") &&
                                    f.Thoi_gian_bai_giang != null &&
                                    f.Thoi_gian_bai_giang > TimeSpan.Zero);

                                if (hasExistingValidFile)
                                    return BadRequest("Chỉ được phép có 1 video hoặc 1 PDF có thời gian bài giảng > 0.");
                            }
                        }

                        created.Add(new Bai_hoc_file
                        {
                            Ten_file = clientFileName,
                            Loai_file = mime,
                            File_path = $"/Uploads/BaiHocFiles/{group}/{serverName}",
                            File_size = data.LongLength,

                            VideoDescription = null,
                            ThumbnailUrl = null,
                            SiteName = null,
                            Id_baihoc = baihocId,
                            Createby = userGuid,
                            Updateby = userGuid,
                            Modifyby = userGuid,
                            Modify_Date = DateTime.UtcNow,
                            IsDelete = false,
                            UserID = userGuid,
                            Thoi_gian_bai_giang = pendingDuration ?? TimeSpan.Zero
                        });

                        pendingDuration = null;
                        continue;
                    }
                }

                // B) LINK (field name: link-video / link-document)
                if (field != null && field.StartsWith("link-"))
                {
                    var linkType = field.Substring("link-".Length);
                    var link = (await part.ReadAsStringAsync()).Trim();
                    if (!Uri.IsWellFormedUriString(link, UriKind.Absolute))
                        return BadRequest("Link không hợp lệ.");

                    string loaiFile;
                    string videoTitle = null;
                    string description = null;
                    string thumbnail = null;
                    string siteName = new Uri(link).Host;

                    if (linkType == "video")
                    {
                        loaiFile = link.ToLower().Contains("youtube") ? "youtube" : "video";
                        videoTitle = Path.GetFileName(new Uri(link).LocalPath) ?? link;

                        if (loaiFile == "youtube")
                        {
                            string videoId = GetYouTubeVideoId(link);
                            if (!string.IsNullOrEmpty(videoId))
                            {
                                try
                                {
                                    var youtubeService = new YouTubeService(new BaseClientService.Initializer
                                    {
                                        ApiKey = "",
                                        ApplicationName = "YourAppName"
                                    });

                                    var request = youtubeService.Videos.List("snippet");
                                    request.Id = videoId;

                                    var response = await request.ExecuteAsync();
                                    var item = response.Items.FirstOrDefault();
                                    if (item != null)
                                    {
                                        var snippet = item.Snippet;
                                        videoTitle = snippet.Title;
                                        thumbnail = snippet.Thumbnails?.Medium?.Url;
                                        description = snippet.Description;
                                    }
                                }
                                catch
                                {
                                    // giữ nguyên fallback
                                }
                            }
                        }
                    }
                    else if (linkType == "document")
                    {
                        var lower = link.ToLower();
                        if (lower.Contains("presentation"))
                            loaiFile = "Presentations";
                        else if (lower.Contains("spreadsheets"))
                            loaiFile = "Excel";
                        else if (lower.Contains("document"))
                            loaiFile = "Words";
                        else
                            loaiFile = "document";

                        try
                        {
                            using (var http = new HttpClient())
                            {
                                var html = await http.GetStringAsync(link);
                                var doc = new HtmlDocument();
                                doc.LoadHtml(html);

                                string Og(string prop)
                                    => doc.DocumentNode
                                          .SelectSingleNode($"//meta[@property='og:{prop}']")
                                          ?.GetAttributeValue("content", null);

                                videoTitle = Og("title") ?? siteName;
                                description = Og("description");
                                thumbnail = Og("image");
                                siteName = Og("site_name") ?? siteName;
                            }
                        }
                        catch
                        {
                            videoTitle = Path.GetFileName(new Uri(link).LocalPath) ?? link;
                        }
                    }
                    else
                    {
                        return BadRequest("Chỉ chấp nhận link-video hoặc link-document.");
                    }

                    created.Add(new Bai_hoc_file
                    {
                        Ten_file = videoTitle,
                        Loai_file = loaiFile,
                        File_path = link,
                        File_size = 0,
                        VideoDescription = description,
                        ThumbnailUrl = thumbnail,
                        SiteName = siteName,
                        Id_baihoc = baihocId,
                        Createby = userGuid,
                        Updateby = userGuid,
                        Modifyby = userGuid,
                        Modify_Date = DateTime.UtcNow,
                        IsDelete = false,
                        UserID = userGuid,
                        Thoi_gian_bai_giang = pendingDuration ?? TimeSpan.Zero
                    });

                    pendingDuration = null;
                }
            }

            // 7) Lưu DB
            if (created.Any())
            {
                _context.bai_Hoc_Files.AddRange(created);
                await _context.SaveChangesAsync();
            }

            // 8) Trả metadata
            var result = created.Select(f => new
            {
                f.Id,
                f.Ten_file,
                f.Loai_file,
                Url = f.File_path,
                f.File_size,
                f.VideoDescription,
                f.ThumbnailUrl,
                f.SiteName,
                f.Thoi_gian_bai_giang,
                f.Id_baihoc
            });

            return Ok(result);
        }


        private string GetHeader(string name)
        {
            if (Request.Headers.Contains(name))
                return Request.Headers.GetValues(name).FirstOrDefault();
            return null;
        }

        private void CleanupOldChunks(string chunksRootBase, TimeSpan olderThan)
        {
            if (!Directory.Exists(chunksRootBase)) return;
            foreach (var dir in Directory.GetDirectories(chunksRootBase))
            {
                try
                {
                    var di = new DirectoryInfo(dir);
                    if (DateTime.UtcNow - di.LastWriteTimeUtc > olderThan)
                        di.Delete(true);
                }
                catch { }
            }
        }



        // sửa thời gian bài giảng
        // Model để nhận dữ liệu cập nhật
        public class UpdateDurationModel
        {
            public TimeSpan Thoi_gian_bai_giang { get; set; }
        }

        [Authorize(Roles = "admin, giáo viên")]
        [HttpPut, Route("suathoigianbaihoc/{id_file}")]
        public async Task<IHttpActionResult> Sua_thongtin_baigiang(
            [FromUri(Name = "id_file")] int id_file,
            [FromBody] UpdateDurationModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 1. Lấy file theo id
            var file = await _context.bai_Hoc_Files
                .FirstOrDefaultAsync(f => f.Id == id_file && !f.IsDelete);
            if (file == null)
                return NotFound();

            // 2. Lấy userId từ claim để ghi Updateby
            var ci = (ClaimsIdentity)User.Identity;
            if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            // 3. Cập nhật thời gian và thông tin audit
            file.Thoi_gian_bai_giang = model.Thoi_gian_bai_giang;
            file.Updateby = userGuid;
            file.Modifyby = userGuid;
            file.Modify_Date = DateTime.UtcNow.AddHours(7);

            // 4. Lưu vào database
            await _context.SaveChangesAsync();

            // 5. Trả về kết quả
            return Ok(new
            {
                success = true,
                message = "Cập nhật thời gian bài giảng thành công.",
                data = new
                {

                    file.Ten_file,
                    file.Thoi_gian_bai_giang
                }
            });
        }



        [Authorize(Roles = "admin, giáo viên")]
        [HttpDelete, Route("upload/{fileId:int}")]
        public async Task<IHttpActionResult> DeleteFileSoft([FromUri(Name = "id_file")] int fileId)
        {
            var file = await _context.bai_Hoc_Files
                .FirstOrDefaultAsync(f => f.Id == fileId && !f.IsDelete);
            if (file == null)
                return NotFound();

            try
            {
                var physicalPath = HttpContext.Current.Server.MapPath("~" + file.File_path);
                if (File.Exists(physicalPath))
                    File.Delete(physicalPath);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }

            file.IsDelete = true;
            _context.Entry(file).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Xóa mềm file thành công",
                fileId
            });
        }

        [Authorize(Roles = "admin")]
        [HttpDelete, Route("upload/hard/{fileId:int}")]
        public async Task<IHttpActionResult> UploadFileHard([FromUri(Name = "id_file")] int fileId)
        {
            var file = await _context.bai_Hoc_Files
                .FirstOrDefaultAsync(f => f.Id == fileId);
            if (file == null)
                return NotFound();

            try
            {
                var physicalPath = HttpContext.Current.Server.MapPath("~" + file.File_path);
                if (File.Exists(physicalPath))
                    File.Delete(physicalPath);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }

            // Hard delete
            _context.bai_Hoc_Files.Remove(file);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Xóa thật file thành công",
                fileId
            });
        }



        [AllowAnonymous]
        [HttpGet, Route("download")]
        public IHttpActionResult DownloadFile([FromUri(Name = "id_file")] int id, [FromUri] string token)
        {
            if (string.IsNullOrEmpty(token)) return Unauthorized();
            var ticket = Startup.OAuthOptions.AccessTokenFormat.Unprotect(token);
            if (ticket == null || !ticket.Identity.IsAuthenticated) return Unauthorized();

            var file = _context.bai_Hoc_Files.FirstOrDefault(f => f.Id == id && !f.IsDelete);
            if (file == null) return NotFound();

            var absolutePath = HttpContext.Current.Server.MapPath("~" + file.File_path);
            if (!System.IO.File.Exists(absolutePath)) return NotFound();

            var stream = new FileStream(absolutePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var fi = new FileInfo(absolutePath);

            string display = string.IsNullOrWhiteSpace(file.Ten_file)
                ? Path.GetFileName(absolutePath)
                : file.Ten_file.Trim();

            string realExt = Path.GetExtension(absolutePath);
            if (string.IsNullOrWhiteSpace(Path.GetExtension(display)) && !string.IsNullOrWhiteSpace(realExt))
                display += realExt;


            string asciiName = ToSafeAsciiFileName(display);

            var res = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(stream)
            };
            res.Content.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue(file.Loai_file ?? "application/octet-stream");
            res.Content.Headers.ContentLength = fi.Length;


            var cd = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
            {
                FileName = asciiName,
                FileNameStar = display
            };
            res.Content.Headers.ContentDisposition = cd;

            return ResponseMessage(res);
        }

        // hàm bỏ dấu
        private static string ToSafeAsciiFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "file";
            name = name.Replace('đ', 'd').Replace('Đ', 'D');

            string normalized = name.Normalize(System.Text.NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in normalized)
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) !=
                    System.Globalization.UnicodeCategory.NonSpacingMark) sb.Append(c);
            string noDia = sb.ToString().Normalize(System.Text.NormalizationForm.FormC);

            var invalid = Path.GetInvalidFileNameChars();
            var cleaned = new string(noDia.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray());
            return string.IsNullOrWhiteSpace(cleaned) ? "file" : cleaned;
        }






        [Authorize(Roles = "admin, giáo viên")]
        [HttpDelete, Route("Xoabaihoc")]
        public async Task<IHttpActionResult> Delete([FromUri(Name = "id_baihoc")] int id)
        {
            var file = await _context.bai_Hoc_Files.FindAsync(id);
            if (file == null || file.IsDelete)
                return NotFound();

            // soft delete
            file.IsDelete = true;
            file.Modifyby = Guid.Parse(((ClaimsIdentity)User.Identity).FindFirst("userId").Value);
            file.Modify_Date = DateTime.UtcNow;
            _context.Entry(file).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return StatusCode(HttpStatusCode.NoContent);
        }


        //xoa mem
        [Authorize(Roles = "admin, giáo viên")]
        [HttpDelete, Route("softdelete")]
        public async Task<IHttpActionResult> DeleteSingleFile([FromUri(Name = "id_file")] int fileId)
        {
            var file = await _context.bai_Hoc_Files
                .FirstOrDefaultAsync(f => f.Id == fileId && !f.IsDelete);
            if (file == null)
                return NotFound();

            try
            {
                // Xóa file vật lý nếu có
                var physicalPath = HttpContext.Current.Server.MapPath("~" + file.File_path);
                if (File.Exists(physicalPath))
                    File.Delete(physicalPath);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }

            file.IsDelete = true;
            file.Modifyby = Guid.Parse(((ClaimsIdentity)User.Identity).FindFirst("userId").Value);
            file.Modify_Date = DateTime.UtcNow;

            _context.Entry(file).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Đã xóa file thành công (mềm)",
                fileId
            });
        }

        //xoa cung
        [Authorize(Roles = "admin, giáo viên")]
        [HttpDelete, Route("harddelete")]
        public async Task<IHttpActionResult> DeleteFileHard([FromUri(Name = "id_file")] int fileId)
        {
            var file = await _context.bai_Hoc_Files.FirstOrDefaultAsync(f => f.Id == fileId);
            if (file == null)
                return NotFound();

            try
            {
                var physicalPath = HttpContext.Current.Server.MapPath("~" + file.File_path);
                if (File.Exists(physicalPath))
                    File.Delete(physicalPath);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
            _context.bai_Hoc_Files.Remove(file);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Xóa vĩnh viễn file thành công",
                fileId
            });
        }





        protected override void Dispose(bool disposing)
        {
            if (disposing) _context.Dispose();
            base.Dispose(disposing);
        }

        private string GetSubFolder(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) return "Others";

            var parts = filePath.Split('/');
            if (parts.Length >= 4)
                return parts[3]; // /Uploads/BaiHocFiles/<Folder>/filename.ext → lấy folder

            return "Others";
        }

        //[Authorize(Roles = "admin, giáo viên, học viên")]
        //[HttpGet, Route("videos")]
        //public async Task<IHttpActionResult> GetVideosByBaiHoc([FromUri(Name = "id_baihoc")] int baihocId)
        //{
        //    var allFiles = await _context.bai_Hoc_Files
        //        .Where(f => f.Id_baihoc == baihocId && !f.IsDelete)
        //        .ToListAsync();

        //    var ci = (ClaimsIdentity)User.Identity;
        //    if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
        //        return Unauthorized();

        //    var videoExtensions = new[] { ".mp4" };

        //    var videoFiles = new List<object>();

        //    foreach (var f in allFiles)
        //    {
        //        try
        //        {
        //            if (string.IsNullOrWhiteSpace(f.File_path))
        //                continue;

        //            var ext = Path.GetExtension(f.File_path).ToLower();
        //            if (!videoExtensions.Contains(ext))
        //                continue;

        //            var prog = await _context.bai_Hoc_File_Progresses
        //                        .FirstOrDefaultAsync(p =>
        //                            p.Bai_hoc_fileId == f.Id &&
        //                            p.UserId == userGuid);




        //            var baseUrl = ConfigurationManager.AppSettings["BaseUrl"];
        //            if (string.IsNullOrEmpty(baseUrl))
        //                return InternalServerError(new Exception("Missing BaseUrl config"));
        //            videoFiles.Add(new
        //            {
        //                f.Id,
        //                f.Ten_file,
        //                f.Loai_file,
        //                Url = $"{baseUrl}/Uploads/BaiHocFiles/{GetSubFolder(f.File_path)}/{Path.GetFileName(f.File_path)}",
        //                f.File_size,
        //                Thoi_gian_bai_giang = f?.Thoi_gian_bai_giang ?? TimeSpan.Zero,
        //                Thoi_gian_dung_video = prog?.Thoi_gian_dung_video ?? TimeSpan.Zero,
        //                Duration_Watched = prog?.DurationWatched ?? TimeSpan.Zero,
        //                IsPassed = prog?.IsPassed ?? false
        //            });
        //        }
        //        catch
        //        {
        //            // Bỏ qua file lỗi
        //        }
        //    }

        //    return Ok(videoFiles);
        //}




        // bài giảng
        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpGet, Route("videos")]
        public async Task<IHttpActionResult> GetVideosByBaiHoc([FromUri(Name = "id_baihoc")] int baihocId)
        {
            var allFiles = await _context.bai_Hoc_Files
                .Where(f => f.Id_baihoc == baihocId && !f.IsDelete)
                .ToListAsync();

            var ci = (ClaimsIdentity)User.Identity;
            if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            var baigiangConfig = ConfigurationManager.AppSettings["Baigiang"];
            if (string.IsNullOrWhiteSpace(baigiangConfig))
                return InternalServerError(new Exception("Thiếu cấu hình khóa 'Baigiang' trong AppSettings"));
            var videoExtensions = baigiangConfig
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(e =>
                {
                    var ext = e.Trim().ToLowerInvariant();
                    return ext.StartsWith(".") ? ext : "." + ext;
                })
                .ToHashSet();

            var baseUrl = ConfigurationManager.AppSettings["BaseUrl"];
            if (string.IsNullOrEmpty(baseUrl))
                return InternalServerError(new Exception("Thiếu cấu hình khóa 'BaseUrl' trong AppSettings"));

            var fileIds = allFiles.Select(f => f.Id).ToList();
            var progresses = await _context.bai_Hoc_File_Progresses
                .Where(p => fileIds.Contains(p.Bai_hoc_fileId) && p.UserId == userGuid)
                .ToListAsync();
            var progLookup = progresses.ToDictionary(p => p.Bai_hoc_fileId, p => p);

            var videoFiles = new List<object>();
            foreach (var f in allFiles)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(f.File_path))
                        continue;

                    var ext = Path.GetExtension(f.File_path).ToLowerInvariant();
                    if (!videoExtensions.Contains(ext))
                        continue;
                    if (f.Thoi_gian_bai_giang <= TimeSpan.Zero)
                        continue;
                    progLookup.TryGetValue(f.Id, out var prog);

                    videoFiles.Add(new
                    {
                        f.Id,
                        f.Ten_file,
                        f.Loai_file,
                        Url = $"{baseUrl}/Uploads/BaiHocFiles/{GetSubFolder(f.File_path)}/{Path.GetFileName(f.File_path)}",
                        UrlStream = $"{baseUrl}/api/video/stream?id_file={f.Id}",
                        f.File_size,
                        Thoi_gian_bai_giang = f.Thoi_gian_bai_giang,
                        Thoi_gian_dung_video = prog?.Thoi_gian_dung_video ?? TimeSpan.Zero,
                        Duration_Watched = prog?.DurationWatched ?? TimeSpan.Zero,
                        IsPassed = prog?.IsPassed ?? false
                    });
                }
                catch
                {
                    // Bỏ qua file lỗi
                }
            }

            return Ok(videoFiles);
        }

        //[Authorize(Roles = "admin, giáo viên, học viên")]
        //[HttpGet, Route("video/stream")]
        //public HttpResponseMessage StreamVideo([FromUri(Name = "id_file")] int id_file)
        //{
        //    var file = _context.bai_Hoc_Files.Find(id_file);
        //    if (file == null || string.IsNullOrWhiteSpace(file.File_path))
        //        return new HttpResponseMessage(HttpStatusCode.NotFound);

        //    // Đường dẫn vật lý
        //    var path = HttpContext.Current.Server.MapPath(
        //        $"~/Uploads/BaiHocFiles/{GetSubFolder(file.File_path)}/{Path.GetFileName(file.File_path)}"
        //    );

        //    if (!File.Exists(path))
        //        return new HttpResponseMessage(HttpStatusCode.NotFound);

        //    var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        //    var totalLength = stream.Length;

        //    var response = new HttpResponseMessage();
        //    response.Headers.AcceptRanges.Add("bytes");

        //    if (Request.Headers.Range != null)
        //    {
        //        try
        //        {
        //            var range = Request.Headers.Range.Ranges.First();
        //            var from = range.From ?? 0;
        //            var to = range.To ?? totalLength - 1;

        //            if (to >= totalLength) to = totalLength - 1;
        //            if (from >= totalLength)
        //            {
        //                response.StatusCode = HttpStatusCode.RequestedRangeNotSatisfiable;
        //                response.Content = new StreamContent(Stream.Null);
        //                response.Content.Headers.ContentRange = new ContentRangeHeaderValue(totalLength);
        //                return response;
        //            }

        //            var length = to - from + 1;
        //            stream.Seek(from, SeekOrigin.Begin);

        //            response.StatusCode = HttpStatusCode.PartialContent;
        //            response.Content = new StreamContent(stream);
        //            response.Content.Headers.ContentLength = length;
        //            response.Content.Headers.ContentRange = new ContentRangeHeaderValue(from, to, totalLength);
        //        }
        //        catch
        //        {
        //            stream.Dispose();
        //            return new HttpResponseMessage(HttpStatusCode.RequestedRangeNotSatisfiable);
        //        }
        //    }
        //    else
        //    {
        //        // Trả toàn bộ file
        //        response.StatusCode = HttpStatusCode.OK;
        //        response.Content = new StreamContent(stream);
        //        response.Content.Headers.ContentLength = totalLength;
        //    }

        //    // Set ContentType cho cả hai trường hợp
        //    response.Content.Headers.ContentType = new MediaTypeHeaderValue("video/mp4");

        //    return response;
        //}



        //[Authorize(Roles = "admin, giáo viên, học viên")]
        //[AcceptVerbs("GET", "HEAD")]
        //[Route("video/stream")]
        //public HttpResponseMessage StreamVideo([FromUri(Name = "id_file")] int id_file)
        //{
        //    var file = _context.bai_Hoc_Files.Find(id_file);
        //    if (file == null || string.IsNullOrWhiteSpace(file.File_path))
        //        return new HttpResponseMessage(HttpStatusCode.NotFound);

        //    var path = HttpContext.Current.Server.MapPath(
        //        $"~/Uploads/BaiHocFiles/{GetSubFolder(file.File_path)}/{Path.GetFileName(file.File_path)}"
        //    );
        //    if (!File.Exists(path))
        //        return new HttpResponseMessage(HttpStatusCode.NotFound);

        //    var fi = new FileInfo(path);
        //    var length = fi.Length;
        //    var lastWriteUtc = fi.LastWriteTimeUtc;
        //    var etag = new EntityTagHeaderValue($"\"{lastWriteUtc.Ticks}-{length}\"");
        //    var mime = MimeMapping.GetMimeMapping(path) ?? "application/octet-stream";

        //    var res = new HttpResponseMessage();
        //    res.Headers.AcceptRanges.Add("bytes");
        //    res.Headers.ETag = etag;
        //    res.Headers.CacheControl = new CacheControlHeaderValue { Public = true, MaxAge = TimeSpan.FromHours(1) };


        //    res.Headers.Add("Access-Control-Expose-Headers", "Content-Range,Accept-Ranges,ETag,Last-Modified");

        //    if (Request.Method != HttpMethod.Head)
        //    {
        //        var inm = Request.Headers.IfNoneMatch;
        //        if (inm != null && inm.Any() && inm.Any(t => t.Tag == etag.Tag))
        //            return new HttpResponseMessage(HttpStatusCode.NotModified);

        //        var ims = Request.Headers.IfModifiedSince;
        //        if (ims.HasValue && lastWriteUtc <= ims.Value.UtcDateTime)
        //            return new HttpResponseMessage(HttpStatusCode.NotModified);
        //    }

        //    if (Request.Method == HttpMethod.Head)
        //    {
        //        res.StatusCode = HttpStatusCode.OK;
        //        res.Content = new ByteArrayContent(Array.Empty<byte>());
        //        res.Content.Headers.ContentType = new MediaTypeHeaderValue(mime);
        //        res.Content.Headers.ContentLength = length;
        //        res.Content.Headers.LastModified = new DateTimeOffset(lastWriteUtc);

        //        var cdHead = new ContentDispositionHeaderValue("inline");
        //        cdHead.FileNameStar = Path.GetFileName(path);
        //        res.Content.Headers.ContentDisposition = cdHead;
        //        return res;
        //    }

        //    HttpContext.Current.Response.BufferOutput = false;

        //    var stream = new FileStream(
        //        path, FileMode.Open, FileAccess.Read, FileShare.Read,
        //        bufferSize: 1 << 20, options: FileOptions.SequentialScan);

        //    var useRange = (Request.Headers.Range != null && Request.Headers.Range.Ranges.Count == 1);

        //    var ifRange = Request.Headers.IfRange;
        //    if (useRange && ifRange != null)
        //    {
        //        if (ifRange.EntityTag != null && ifRange.EntityTag.Tag != etag.Tag) useRange = false;
        //        if (ifRange.Date != null && lastWriteUtc > ifRange.Date.Value.UtcDateTime) useRange = false;
        //    }


        //    if (useRange)
        //    {
        //        var range = Request.Headers.Range.Ranges.First();
        //        var from = range.From ?? 0;
        //        var to = range.To ?? (length - 1);

        //        if (from < 0 || to < from || from >= length)
        //        {
        //            stream.Dispose();
        //            var r416 = new HttpResponseMessage(HttpStatusCode.RequestedRangeNotSatisfiable);
        //            r416.Headers.Add("Content-Range", $"bytes */{length}");
        //            return r416;
        //        }
        //    }

        //    res.Content = useRange
        //        ? (HttpContent)new ByteRangeStreamContent(stream, Request.Headers.Range, mime)
        //        : new StreamContent(stream, bufferSize: 1 << 20);

        //    res.Content.Headers.ContentType = new MediaTypeHeaderValue(mime);
        //    res.Content.Headers.LastModified = new DateTimeOffset(lastWriteUtc);

        //    var cd = new ContentDispositionHeaderValue("inline");
        //    cd.FileNameStar = Path.GetFileName(path);
        //    res.Content.Headers.ContentDisposition = cd;

        //    if (!useRange)
        //        res.Content.Headers.ContentLength = length;

        //    res.StatusCode = useRange ? HttpStatusCode.PartialContent : HttpStatusCode.OK;

        //    Request.RegisterForDispose(stream);
        //    return res;
        //}


        //[Authorize(Roles = "admin, giáo viên, học viên")]
        //[AcceptVerbs("GET", "HEAD")]
        //[Route("video/stream")]
        //public HttpResponseMessage StreamVideo([FromUri(Name = "id_file")] int id_file)
        //{
        //    var file = _context.bai_Hoc_Files.Find(id_file);
        //    if (file == null || string.IsNullOrWhiteSpace(file.File_path))
        //        return new HttpResponseMessage(HttpStatusCode.NotFound);

        //    var path = HttpContext.Current.Server.MapPath(
        //        $"~/Uploads/BaiHocFiles/{GetSubFolder(file.File_path)}/{Path.GetFileName(file.File_path)}"
        //    );
        //    if (!File.Exists(path))
        //        return new HttpResponseMessage(HttpStatusCode.NotFound);

        //    var mime = "video/mp4";
        //    var fi = new FileInfo(path);
        //    var length = fi.Length;
        //    var lastMod = fi.LastWriteTimeUtc;

        //    if (HttpContext.Current.Request.HttpMethod == "HEAD")
        //    {
        //        var head = new HttpResponseMessage(HttpStatusCode.OK);
        //        head.Content = new StringContent(string.Empty);
        //        head.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(mime);
        //        head.Content.Headers.ContentLength = length;
        //        head.Headers.AcceptRanges.Add("bytes");
        //        head.Content.Headers.LastModified = lastMod;
        //        return head;
        //    }

        //    var stream = new FileStream(
        //        path, FileMode.Open, FileAccess.Read, FileShare.Read,
        //        1 << 16, 
        //        FileOptions.Asynchronous | FileOptions.SequentialScan
        //    );

        //    var reqRange = Request.Headers.Range;

        //    HttpResponseMessage resp;
        //    if (reqRange == null || !reqRange.Ranges.Any())
        //    {
        //        resp = new HttpResponseMessage(HttpStatusCode.OK)
        //        {
        //            Content = new StreamContent(stream, 1 << 16)
        //        };
        //        resp.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(mime);
        //        resp.Content.Headers.ContentLength = length;
        //    }
        //    else
        //    {
        //        try
        //        {

        //            var rangeContent = new ByteRangeStreamContent(stream, reqRange, mime);
        //            resp = new HttpResponseMessage(HttpStatusCode.PartialContent)
        //            {
        //                Content = rangeContent
        //            };
        //        }
        //        catch (InvalidByteRangeException)
        //        {

        //            stream.Dispose();
        //            resp = new HttpResponseMessage(HttpStatusCode.RequestedRangeNotSatisfiable);
        //            resp.Content = new StringContent(string.Empty);
        //            resp.Content.Headers.Add("Content-Range", $"bytes */{length}");
        //        }
        //    }

        //    resp.Headers.AcceptRanges.Add("bytes");
        //    resp.Content.Headers.LastModified = lastMod;
        //    Request.RegisterForDispose(stream);
        //    return resp;
        //}


        //[Authorize(Roles = "admin, giáo viên, học viên")]
		[AllowAnonymous]
		[AcceptVerbs("GET", "HEAD")]
		[Route("video/stream")]
		public HttpResponseMessage StreamVideo([FromUri(Name = "id_file")] int id_file, [FromUri] string token = null)
		{
			// Validate token từ query string
			if (string.IsNullOrEmpty(token))
			{
				var resp401 = new HttpResponseMessage(HttpStatusCode.Unauthorized);
				resp401.Content = new StringContent("Missing token");
				return resp401;
			}

			try
			{
				var ticket = Startup.OAuthOptions.AccessTokenFormat.Unprotect(token);
				if (ticket == null || !ticket.Identity.IsAuthenticated)
				{
					var resp401 = new HttpResponseMessage(HttpStatusCode.Unauthorized);
					resp401.Content = new StringContent("Invalid or expired token");
					return resp401;
				}

				// Kiểm tra token còn hạn
				if (ticket.Properties.ExpiresUtc.HasValue && ticket.Properties.ExpiresUtc.Value < DateTimeOffset.UtcNow)
				{
					var resp401 = new HttpResponseMessage(HttpStatusCode.Unauthorized);
					resp401.Content = new StringContent("Token expired");
					return resp401;
				}
			}
			catch
			{
				var resp401 = new HttpResponseMessage(HttpStatusCode.Unauthorized);
				resp401.Content = new StringContent("Invalid token format");
				return resp401;
			}

			// Phần code streaming video giữ nguyên
			var file = _context.bai_Hoc_Files.Find(id_file);
			if (file == null || string.IsNullOrWhiteSpace(file.File_path))
				return new HttpResponseMessage(HttpStatusCode.NotFound);

			var path = HttpContext.Current.Server.MapPath(
				$"~/Uploads/BaiHocFiles/{GetSubFolder(file.File_path)}/{Path.GetFileName(file.File_path)}"
			);
			if (!File.Exists(path))
				return new HttpResponseMessage(HttpStatusCode.NotFound);

			var mime = "video/mp4";
			var fi = new FileInfo(path);
			var length = fi.Length;
			var lastMod = fi.LastWriteTimeUtc;

			if (HttpContext.Current.Request.HttpMethod == "HEAD")
			{
				var head = new HttpResponseMessage(HttpStatusCode.OK);
				head.Content = new ByteArrayContent(Array.Empty<byte>());
				head.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(mime);
				head.Content.Headers.ContentLength = length;
				head.Content.Headers.LastModified = lastMod;
				head.Headers.AcceptRanges.Add("bytes");
				head.Headers.CacheControl = new System.Net.Http.Headers.CacheControlHeaderValue
				{
					NoStore = true,
					NoCache = true,
					MustRevalidate = true,
					NoTransform = true
				};
				head.Headers.Pragma.Add(new System.Net.Http.Headers.NameValueHeaderValue("no-cache"));
				head.Headers.Add("X-Content-Type-Options", "nosniff");
				head.Headers.TransferEncodingChunked = false;
				return head;
			}

			var stream = new FileStream(
				path, FileMode.Open, FileAccess.Read, FileShare.Read,
				1 << 16,
				FileOptions.Asynchronous | FileOptions.SequentialScan
			);

			HttpResponseMessage resp;
			var reqRange = Request.Headers.Range;

			long start = 0, end = length - 1;
			bool isPartial = false;

			if (reqRange != null && reqRange.Ranges.Count == 1)
			{
				var r = reqRange.Ranges.First();
				start = r.From ?? 0;
				end = r.To ?? (length - 1);

				if (start < 0 || end >= length || start > end)
				{
					stream.Dispose();
					var invalid = new HttpResponseMessage(HttpStatusCode.RequestedRangeNotSatisfiable);
					invalid.Content = new ByteArrayContent(Array.Empty<byte>());
					invalid.Content.Headers.Add("Content-Range", $"bytes */{length}");
					return invalid;
				}
				isPartial = true;
			}
			else if (reqRange != null && reqRange.Ranges.Count > 1)
			{
				stream.Dispose();
				return new HttpResponseMessage(HttpStatusCode.RequestedRangeNotSatisfiable);
			}

			if (isPartial)
			{
				stream.Position = start;
				var content = new StreamContent(stream, 1 << 16);
				var partLen = end - start + 1;

				resp = new HttpResponseMessage(HttpStatusCode.PartialContent) { Content = content };
				resp.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(mime);
				resp.Content.Headers.ContentLength = partLen;
				resp.Content.Headers.ContentRange = new System.Net.Http.Headers.ContentRangeHeaderValue(start, end, length);
			}
			else
			{
				var content = new StreamContent(stream, 1 << 16);
				resp = new HttpResponseMessage(HttpStatusCode.OK) { Content = content };
				resp.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(mime);
				resp.Content.Headers.ContentLength = length;
			}

			resp.Headers.AcceptRanges.Add("bytes");
			resp.Content.Headers.LastModified = lastMod;
			resp.Headers.CacheControl = new System.Net.Http.Headers.CacheControlHeaderValue
			{
				NoStore = true,
				NoCache = true,
				MustRevalidate = true,
				NoTransform = true
			};
			resp.Headers.Pragma.Add(new System.Net.Http.Headers.NameValueHeaderValue("no-cache"));
			resp.Headers.Add("X-Content-Type-Options", "nosniff");

			resp.Headers.TransferEncodingChunked = false;
			resp.Content.Headers.ContentEncoding.Clear();

			Request.RegisterForDispose(stream);
			return resp;
		}


		[Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpGet, Route("tailieu")]
        public async Task<IHttpActionResult> GetDocumentsByBaiHoc([FromUri(Name = "id_baihoc")] int baihocId)
        {
            // Lọc những file có ThoiGianBaiGiang > 0 ngay ở query DB
            var allFiles = await _context.bai_Hoc_Files
                        .Where(f => f.Id_baihoc == baihocId
                                    && !f.IsDelete
                                    && (f.Thoi_gian_bai_giang == null
                                        || f.Thoi_gian_bai_giang == TimeSpan.Zero))
                        .ToListAsync();

            var docExtConfig = ConfigurationManager.AppSettings["Tailieu"];
            if (string.IsNullOrWhiteSpace(docExtConfig))
                return InternalServerError(new Exception("Thiếu cấu hình khóa 'Tailieu' trong AppSettings"));

            var documentExtensions = docExtConfig
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(e =>
                {
                    var ext = e.Trim().ToLowerInvariant();
                    return ext.StartsWith(".") ? ext : "." + ext;
                })
                .ToHashSet();

            var baseUrl = ConfigurationManager.AppSettings["BaseUrl"];
            if (string.IsNullOrEmpty(baseUrl))
                return InternalServerError(new Exception("Missing BaseUrl config"));

            var documents = allFiles
                .Where(f => documentExtensions.Contains(Path.GetExtension(f.File_path)?.ToLower() ?? String.Empty))
                .Select(f => new
                {
                    f.Id,
                    f.Ten_file,
                    Url = $"{baseUrl}/Uploads/BaiHocFiles/{GetSubFolder(f.File_path)}/{Path.GetFileName(f.File_path)}",
                    f.File_size,
                    f.Loai_file,

                })
                .ToList();

            return Ok(documents);
        }




        //[Authorize(Roles = "admin, giáo viên, học viên")]
        //[HttpGet, Route("link/videos")]
        //public async Task<IHttpActionResult> GetVideoLinksByBaiHoc([FromUri(Name = "id_baihoc")] int baihocId)
        //{
        //    var videoLinks = await _context.bai_Hoc_Files
        //        .Where(f => f.Id_baihoc == baihocId
        //                    && !f.IsDelete
        //                    && (f.Loai_file == "video" || f.Loai_file == "youtube")
        //                    && f.File_path.StartsWith("http"))

        //        .ToListAsync();

        //    return Ok(videoLinks);
        //}


        //[Authorize(Roles = "admin, giáo viên, học viên")]
        //[HttpGet, Route("link/documents")]
        //public async Task<IHttpActionResult> GetDocumentLinksByBaiHoc([FromUri(Name = "id_baihoc")] int baihocId)
        //{
        //    // Các loại file được phép
        //    var allowedTypes = new[] { "document", "Words", "Excel", "Presentations" };

        //    var documentLinks = await _context.bai_Hoc_Files
        //        .Where(f => f.Id_baihoc == baihocId
        //                    && !f.IsDelete
        //                    // lọc theo 4 loại
        //                    && allowedTypes.Contains(f.Loai_file)
        //                    && f.File_path.StartsWith("http")

        //                    && (f.Loai_file == "document"
        //                        || (f.SiteName != null && f.SiteName != "")))

        //        .ToListAsync();

        //    return Ok(documentLinks);
        //}

        // thời gian học của người dùng đối với tưng bài học
        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpPost]
        [Route("thoi_gian_hoc_user")]
        public async Task<IHttpActionResult> PostProgress(
                        [FromUri] int fileId,
                        [FromBody] Bai_hoc_file_Progress model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Lấy userId từ claim
            var ci = (ClaimsIdentity)User.Identity;
            if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            // Lấy thông tin file để biết Thoi_gian_bai_giang
            var file = await _context.bai_Hoc_Files
                .FirstOrDefaultAsync(f => f.Id == fileId && !f.IsDelete);
            if (file == null)
                return NotFound();

            // Thời điểm UTC+7
            var now = DateTime.Now.AddHours(7);


            model.Bai_hoc_fileId = fileId;
            model.UserId = userGuid;
            model.LastUpdated = now;

            // Tìm record đã có
            var existing = await _context.bai_Hoc_File_Progresses
                .FirstOrDefaultAsync(p =>
                    p.Bai_hoc_fileId == fileId &&
                    p.UserId == userGuid);

            if (existing == null)
            {
                // Tạo mới với các giá trị client gửi
                existing = new Bai_hoc_file_Progress
                {
                    Bai_hoc_fileId = fileId,
                    UserId = userGuid,
                    Thoi_gian_dung_video = model.Thoi_gian_dung_video,
                    DurationWatched = model.DurationWatched,
                    LastUpdated = now
                };
                // Tính IsPassed: DurationWatched >= Thoi_gian_bai_giang
                existing.IsPassed = existing.DurationWatched >= file.Thoi_gian_bai_giang;

                _context.bai_Hoc_File_Progresses.Add(existing);
            }
            else
            {
                existing.Thoi_gian_dung_video = model.Thoi_gian_dung_video;
                existing.DurationWatched = model.DurationWatched;
                existing.LastUpdated = now;
                existing.IsPassed = existing.DurationWatched >= file.Thoi_gian_bai_giang;
            }

            await _context.SaveChangesAsync();

            // Trả về thông tin đã lưu
            return Ok(new
            {
                existing.Id,
                existing.Bai_hoc_fileId,
                existing.UserId,
                existing.Thoi_gian_dung_video,
                Duration_Watched = existing.DurationWatched,
                existing.IsPassed,
                existing.LastUpdated
            });
        }


        //tình trang bài học_user
        //[Authorize(Roles = "admin, giáo viên, học viên")]
        //[HttpGet]
        //[Route("get_thoi_gian_hoc_user")]
        //public async Task<IHttpActionResult> GetProgress([FromUri] int fileId)
        //{
        //    // Lấy userId từ claim
        //    var ci = (ClaimsIdentity)User.Identity;
        //    if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
        //        return Unauthorized();

        //    bool isLearner = User.IsInRole("học viên");

        //    var result = await (
        //        from f in _context.bai_Hoc_Files
        //        where f.Id == fileId && !f.IsDelete
        //        join p in _context.bai_Hoc_File_Progresses
        //            .Where(x => x.UserId == userGuid)
        //        on f.Id equals p.Bai_hoc_fileId into grp
        //        from p in grp.DefaultIfEmpty()
        //        select new
        //        {
        //            Bai_hoc_fileId = f.Id,
        //            Thoi_gian_bai_giang = f.Thoi_gian_bai_giang,
        //            //Thoi_gian_dung_video = isLearner
        //            //                       ? (TimeSpan?)(p != null ? p.Thoi_gian_dung_video : TimeSpan.Zero)
        //            //                       : null,
        //            //Duration_Watched = isLearner
        //            //                       ? (TimeSpan?)(p != null ? p.DurationWatched : TimeSpan.Zero)
        //            //                       : null,

        //            //IsPassed = isLearner
        //            //                       ? (bool?)(p != null && p.IsPassed)
        //            //                       : null,
        //            //LastUpdated = p != null ? (DateTime?)p.LastUpdated : null
        //            Thoi_gian_dung_video = (TimeSpan?)null,
        //            Duration_Watched = (TimeSpan?)null,
        //            IsPassed = (bool?)null,
        //            LastUpdated = p != null
        //                           ? (DateTime?)p.LastUpdated
        //                           : null
        //        })
        //    .FirstOrDefaultAsync();

        //    if (result == null)
        //        return NotFound();

        //    return Ok(result);
        //}







    }
}
