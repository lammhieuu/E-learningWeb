using System;
using System.Data.Entity;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;
using Elearning.Models;

namespace Elearning.Controllers
{
    [Authorize(Roles = "admin, giáo viên, học viên")]
    [RoutePrefix("api/baithi")]
    public class ExamController : ApiController
    {
        private ApplicationDbContext CreateContext() => new ApplicationDbContext();

        // DTO nhận payload
        public class ExamSubmitDto
        {
         
            public Answer_baithi_Dto[] DanhSach { get; set; }
        }

        public class Answer_baithi_Dto
        {
            public int Id_CauHoi { get; set; }
            public int Id_DapAn_Chon { get; set; }
        }
        //[Authorize(Roles = "admin, giáo viên, học viên")]
        //[HttpPost, Route("thikhoahoc")]
        //public async Task<IHttpActionResult> SubmitExam([FromUri] int id_dethi, [FromBody] ExamSubmitDto dto)
        //{
        //    if (dto?.DanhSach == null || dto.DanhSach.Length == 0)
        //        return BadRequest("Dữ liệu nộp bài không hợp lệ.");

        //    // 1. Lấy userId
        //    var ci = (ClaimsIdentity)User.Identity;
        //    if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
        //        return Unauthorized();

        //    using (var context = CreateContext())
        //    using (var tx = context.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            // 2. Tạo bản ghi chung cho bài thi (chưa có điểm, thời gian kết thúc, kết quả)
        //            var ketQua = new BaiThi_KetQua_KhoaHoc
        //            {
        //                Id_dethi = id_dethi,
        //                User_id = userGuid,
        //                Ngay_Gio_BatDau = DateTime.UtcNow,
        //                CreateBy = userGuid,
        //                IsDelete = false
        //            };
        //            context.baiThi_KetQua_KhoaHocs.Add(ketQua);
        //            await context.SaveChangesAsync();

        //            // 3. Lấy đáp án đúng để so sánh
        //            var cauHoiIds = dto.DanhSach.Select(x => x.Id_CauHoi).ToList();
        //            var dapAns = await context.dapan_Dethi_Khoahocs
        //                .Where(a => cauHoiIds.Contains(a.Id_cauhoi) && !a.IsDelete)
        //                .Select(a => new { a.Id, a.La_dap_an, a.Id_cauhoi })
        //                .ToListAsync();

        //            int soDung = 0, soSai = 0;
        //            decimal diemTong = 0m;
        //            var diemCauHoiDict = await context.cauhoi_Dethi_Khoahocs
        //                .Where(q => cauHoiIds.Contains(q.Id_cauhoi) && !q.IsDelete)
        //                .ToDictionaryAsync(q => q.Id_cauhoi, q => q.Diem);

        //            foreach (var ans in dto.DanhSach)
        //            {
        //                bool isCorrect = dapAns.Any(a =>
        //                    a.Id_cauhoi == ans.Id_CauHoi &&
        //                    a.Id == ans.Id_DapAn_Chon &&
        //                    a.La_dap_an);
        //                diemCauHoiDict.TryGetValue(ans.Id_CauHoi, out var diemCauHoi);
        //                var chiTiet = new Chitiet_baithi_khoahoc
        //                {
        //                    Id_BaiThi_KetQua = ketQua.Id_BaiThi_KetQua,
        //                    Id_CauHoi = ans.Id_CauHoi,
        //                    Id_DapAn_Chon = ans.Id_DapAn_Chon,
        //                    IsCorrect = isCorrect,
        //                    Diem_CauHoi = isCorrect ? diemCauHoi : 0m,
        //                    CreateBy = userGuid,
        //                    User_id = userGuid,
        //                    IsDelete = false
        //                };
        //                context.chitiet_Baithi_Khoahocs.Add(chiTiet);

        //                if (isCorrect)
        //                {
        //                    soDung++;
        //                    diemTong += diemCauHoi;
        //                }
        //                else
        //                {
        //                    soSai++;
        //                }
        //            }

        //            var luat = await context.luat_De_This
        //                .FirstOrDefaultAsync(l => l.Id_dethi == id_dethi);
        //            if (luat == null)
        //            {
        //                tx.Rollback();
        //                return BadRequest("Chưa cấu hình luật cho đề thi này.");
        //            }

        //            ketQua.Id_ket_qua_thi = diemTong >= (decimal)luat.KetQuaDat ? 1 : 2;
        //            ketQua.Diem = diemTong;
        //            ketQua.Ngay_Gio_KetThuc = DateTime.UtcNow;
        //            ketQua.UpdateBy = userGuid;

        //            await context.SaveChangesAsync();
        //            tx.Commit();

        //            return Ok(new
        //            {
        //                ketQua.Id_BaiThi_KetQua,
        //                ketQua.Diem,
        //                So_Cau_Dung = soDung,
        //                So_Cau_Sai = soSai,
        //                KetQuaThi = ketQua.Id_ket_qua_thi
        //            });
        //        }
        //        catch (Exception ex)
        //        {
        //            tx.Rollback();
        //            return InternalServerError(ex);
        //        }
        //    }
        //}

        //[Authorize(Roles = "admin, giáo viên, học viên")]
        //[HttpPost, Route("thikhoahoc")]
        //public async Task<IHttpActionResult> SubmitExam([FromUri] int id_dethi, [FromBody] ExamSubmitDto dto)
        //{
        //    if (dto?.DanhSach == null || dto.DanhSach.Length == 0)
        //        return BadRequest("Dữ liệu nộp bài không hợp lệ.");

        //    var ci = (ClaimsIdentity)User.Identity;
        //    if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
        //        return Unauthorized();

        //    using (var context = CreateContext())
        //    using (var tx = context.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            // 1. Kiểm tra bài thi đã tồn tại
        //            var ketQua = await context.baiThi_KetQua_KhoaHocs
        //                .FirstOrDefaultAsync(x => x.Id_dethi == id_dethi && x.User_id == userGuid && !x.IsDelete);

        //            if (ketQua != null)
        //            {
        //                // Hard delete chi tiết bài thi cũ
        //                var oldChiTiet = await context.chitiet_Baithi_Khoahocs
        //                    .Where(c => c.Id_BaiThi_KetQua == ketQua.Id_BaiThi_KetQua)
        //                    .ToListAsync();

        //                context.chitiet_Baithi_Khoahocs.RemoveRange(oldChiTiet);
        //                await context.SaveChangesAsync();
        //            }
        //            else
        //            {
        //                // Tạo mới bản ghi bài thi
        //                ketQua = new BaiThi_KetQua_KhoaHoc
        //                {
        //                    Id_dethi = id_dethi,
        //                    User_id = userGuid,
        //                    CreateBy = userGuid,
        //                    Ngay_Gio_BatDau = DateTime.UtcNow.AddHours(7),


        //                    IsDelete = false
        //                };
        //                context.baiThi_KetQua_KhoaHocs.Add(ketQua);
        //                await context.SaveChangesAsync();
        //            }

        //            ketQua.Ngay_Gio_BatDau = DateTime.UtcNow;

        //            // 2. Lấy đáp án đúng để chấm điểm
        //            var cauHoiIds = dto.DanhSach.Select(x => x.Id_CauHoi).ToList();
        //            var dapAns = await context.dapan_Dethi_Khoahocs
        //                .Where(a => cauHoiIds.Contains(a.Id_cauhoi) && !a.IsDelete)
        //                .Select(a => new { a.Id, a.La_dap_an, a.Id_cauhoi })
        //                .ToListAsync();

        //            int soDung = 0, soSai = 0;
        //            decimal diemTong = 0m;
        //            var diemCauHoiDict = await context.cauhoi_Dethi_Khoahocs
        //                .Where(q => cauHoiIds.Contains(q.Id_cauhoi) && !q.IsDelete)
        //                .ToDictionaryAsync(q => q.Id_cauhoi, q => q.Diem);

        //            foreach (var ans in dto.DanhSach)
        //            {
        //                bool isCorrect = dapAns.Any(a =>
        //                    a.Id_cauhoi == ans.Id_CauHoi &&
        //                    a.Id == ans.Id_DapAn_Chon &&
        //                    a.La_dap_an);
        //                diemCauHoiDict.TryGetValue(ans.Id_CauHoi, out var diemCauHoi);

        //                var chiTiet = new Chitiet_baithi_khoahoc
        //                {
        //                    Id_BaiThi_KetQua = ketQua.Id_BaiThi_KetQua,
        //                    Id_CauHoi = ans.Id_CauHoi,
        //                    Id_DapAn_Chon = ans.Id_DapAn_Chon,
        //                    IsCorrect = isCorrect,
        //                    Diem_CauHoi = isCorrect ? diemCauHoi : 0m,
        //                    CreateBy = userGuid,
        //                    User_id = userGuid,
        //                    IsDelete = false
        //                };
        //                context.chitiet_Baithi_Khoahocs.Add(chiTiet);

        //                if (isCorrect)
        //                {
        //                    soDung++;
        //                    diemTong += diemCauHoi;
        //                }
        //                else
        //                {
        //                    soSai++;
        //                }
        //            }

        //            // 3. Luật điểm đậu/rớt
        //            //var luat = await context.luat_De_This
        //            //    .FirstOrDefaultAsync(l => l.Id_dethi == id_dethi);
        //            //if (luat == null)
        //            //{
        //            //    tx.Rollback();
        //            //    return BadRequest("Chưa cấu hình luật cho đề thi này.");
        //            //}

        //            //ketQua.Id_ket_qua_thi = diemTong >= (decimal)luat.KetQuaDat ? 1 : 2;
        //            ketQua.Diem = diemTong;
        //            ketQua.Ngay_Gio_KetThuc = DateTime.UtcNow.AddHours(7);
        //            ketQua.UpdateBy = userGuid;

        //            await context.SaveChangesAsync();
        //            tx.Commit();

        //            return Ok(new
        //            {
        //                ketQua.Id_BaiThi_KetQua,
        //                ketQua.Diem,
        //                So_Cau_Dung = soDung,
        //                So_Cau_Sai = soSai,
        //                //KetQuaThi = ketQua.Id_ket_qua_thi
        //            });
        //        }
        //        catch (Exception ex)
        //        {
        //            tx.Rollback();
        //            return InternalServerError(ex);
        //        }
        //    }
        //}


        //[Authorize(Roles = "admin, giáo viên, học viên")]
        //[HttpPost, Route("thikhoahoc")]
        //public async Task<IHttpActionResult> SubmitExam([FromUri] int id_dethi, [FromBody] ExamSubmitDto dto)
        //{
        //    if (dto?.DanhSach == null || dto.DanhSach.Length == 0)
        //        return BadRequest("Dữ liệu nộp bài không hợp lệ.");

        //    var ci = (ClaimsIdentity)User.Identity;
        //    if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
        //        return Unauthorized();

        //    using (var context = CreateContext())
        //    using (var tx = context.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            // 1. Kiểm tra hoặc tạo mới bản ghi kết quả
        //            var ketQua = await context.baiThi_KetQua_KhoaHocs
        //                .FirstOrDefaultAsync(x => x.Id_dethi == id_dethi && x.User_id == userGuid && !x.IsDelete);
        //            if (ketQua != null)
        //            {
        //                var oldChiTiet = await context.chitiet_Baithi_Khoahocs
        //                    .Where(c => c.Id_BaiThi_KetQua == ketQua.Id_BaiThi_KetQua)
        //                    .ToListAsync();
        //                context.chitiet_Baithi_Khoahocs.RemoveRange(oldChiTiet);
        //                await context.SaveChangesAsync();
        //            }
        //            else
        //            {
        //                ketQua = new BaiThi_KetQua_KhoaHoc
        //                {
        //                    Id_dethi = id_dethi,
        //                    User_id = userGuid,
        //                    CreateBy = userGuid,
        //                    Ngay_Gio_BatDau = DateTime.UtcNow.AddHours(7),
        //                    IsDelete = false
        //                };
        //                context.baiThi_KetQua_KhoaHocs.Add(ketQua);
        //                await context.SaveChangesAsync();
        //            }
        //            ketQua.Ngay_Gio_BatDau = DateTime.UtcNow;

        //            // 2. Lấy danh sách tất cả câu hỏi của đề thi
        //            var allQuestionIds = await context.cauhoi_Dethi_Khoahocs
        //                .Where(q => q.Id_dethi == id_dethi && !q.IsDelete)
        //                .Select(q => q.Id_cauhoi)
        //                .ToListAsync();

        //            // 3. Lấy đáp án đúng & điểm từng câu
        //            var submittedIds = dto.DanhSach.Select(x => x.Id_CauHoi).ToList();
        //            var dapAns = await context.dapan_Dethi_Khoahocs
        //                .Where(a => submittedIds.Contains(a.Id_cauhoi) && !a.IsDelete)
        //                .Select(a => new { a.Id, a.La_dap_an, a.Id_cauhoi })
        //                .ToListAsync();
        //            var diemCauHoiDict = await context.cauhoi_Dethi_Khoahocs
        //                .Where(q => allQuestionIds.Contains(q.Id_cauhoi) && !q.IsDelete)
        //                .ToDictionaryAsync(q => q.Id_cauhoi, q => q.Diem);

        //            int soDung = 0, soSai = 0;
        //            decimal diemTong = 0m;

        //            // 4. Chấm điểm các câu thí sinh đã nộp
        //            foreach (var ans in dto.DanhSach)
        //            {
        //                bool isCorrect = dapAns.Any(a =>
        //                    a.Id_cauhoi == ans.Id_CauHoi &&
        //                    a.Id == ans.Id_DapAn_Chon &&
        //                    a.La_dap_an);
        //                diemCauHoiDict.TryGetValue(ans.Id_CauHoi, out var diemCauHoi);

        //                context.chitiet_Baithi_Khoahocs.Add(new Chitiet_baithi_khoahoc
        //                {
        //                    Id_BaiThi_KetQua = ketQua.Id_BaiThi_KetQua,
        //                    Id_CauHoi = ans.Id_CauHoi,
        //                    Id_DapAn_Chon = ans.Id_DapAn_Chon,
        //                    IsCorrect = isCorrect,
        //                    Diem_CauHoi = isCorrect ? diemCauHoi : 0m,
        //                    CreateBy = userGuid,
        //                    User_id = userGuid,
        //                    IsDelete = false
        //                });

        //                if (isCorrect)
        //                {
        //                    soDung++;
        //                    diemTong += diemCauHoi;
        //                }
        //                else
        //                {
        //                    soSai++;
        //                }
        //            }

        //            // 5. Với những câu chưa nộp, tính sai hết
        //            var missingIds = allQuestionIds.Except(submittedIds).ToList();
        //            foreach (var missingId in missingIds)
        //            {
        //                context.chitiet_Baithi_Khoahocs.Add(new Chitiet_baithi_khoahoc
        //                {
        //                    Id_BaiThi_KetQua = ketQua.Id_BaiThi_KetQua,
        //                    Id_CauHoi = missingId,
        //                    Id_DapAn_Chon = null,      
        //                    IsCorrect = false,
        //                    Diem_CauHoi = 0m,
        //                    CreateBy = userGuid,
        //                    User_id = userGuid,
        //                    IsDelete = false
        //                });
        //            }
        //            soSai += missingIds.Count;

        //            // 6. Lưu kết quả và trả về
        //            ketQua.Diem = diemTong;
        //            ketQua.Ngay_Gio_KetThuc = DateTime.UtcNow.AddHours(7);
        //            ketQua.UpdateBy = userGuid;

        //            await context.SaveChangesAsync();
        //            tx.Commit();

        //            return Ok(new
        //            {
        //                ketQua.Id_BaiThi_KetQua,
        //                ketQua.Diem,
        //                So_Cau_Dung = soDung,
        //                So_Cau_Sai = soSai
        //            });
        //        }
        //        catch (Exception ex)
        //        {
        //            tx.Rollback();
        //            return InternalServerError(ex);
        //        }
        //    }
        //}


        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpPost, Route("thikhoahoc")]
        public async Task<IHttpActionResult> SubmitExam([FromUri] int id_dethi, [FromBody] ExamSubmitDto dto)
        {
            if (dto?.DanhSach == null || dto.DanhSach.Length == 0)
                return BadRequest("Dữ liệu nộp bài không hợp lệ.");

            var ci = (ClaimsIdentity)User.Identity;
            if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            using (var context = CreateContext())
            {
                // 0. Lấy số lần thi tối đa từ đề thi
                var examInfo = await context.dethi_Khoahocs
                    .Where(x => !x.IsDelete && x.Id_dethi == id_dethi)
                    .Select(x => new { x.So_lan_thi })
                    .FirstOrDefaultAsync();
                if (examInfo == null)
                    return NotFound();

                // 1. Đếm số lần thi đã có của user
                var usedAttempts = await context.baiThi_KetQua_KhoaHocs
                    .CountAsync(x => !x.IsDelete && x.Id_dethi == id_dethi && x.User_id == userGuid);

                if (usedAttempts >= examInfo.So_lan_thi)
                    return BadRequest($"Bạn đã vượt quá số lần thi tối đa ({examInfo.So_lan_thi} lần).");

                using (var tx = context.Database.BeginTransaction())
                {
                    try
                    {
                        // 2. Tạo mới bản ghi kết quả lần thi này
                        var ketQua = new BaiThi_KetQua_KhoaHoc
                        {
                            Id_dethi = id_dethi,
                            User_id = userGuid,
                            CreateBy = userGuid,
                            Ngay_Gio_BatDau = DateTime.UtcNow.AddHours(7),
                            IsDelete = false
                        };
                        context.baiThi_KetQua_KhoaHocs.Add(ketQua);
                        await context.SaveChangesAsync();

                        // 3. Lấy danh sách câu hỏi và đáp án
                        var allQuestionIds = await context.cauhoi_Dethi_Khoahocs
                            .Where(q => q.Id_dethi == id_dethi && !q.IsDelete)
                            .Select(q => q.Id_cauhoi)
                            .ToListAsync();

                        var submittedIds = dto.DanhSach.Select(x => x.Id_CauHoi).ToList();
                        var dapAns = await context.dapan_Dethi_Khoahocs
                            .Where(a => submittedIds.Contains(a.Id_cauhoi) && !a.IsDelete)
                            .Select(a => new { a.Id, a.La_dap_an, a.Id_cauhoi })
                            .ToListAsync();

                        var diemCauHoiDict = await context.cauhoi_Dethi_Khoahocs
                            .Where(q => allQuestionIds.Contains(q.Id_cauhoi) && !q.IsDelete)
                            .ToDictionaryAsync(q => q.Id_cauhoi, q => q.Diem);

                        int soDung = 0, soSai = 0;
                        decimal diemTong = 0m;

                        // 4. Chấm điểm các câu đã nộp
                        foreach (var ans in dto.DanhSach)
                        {
                            bool isCorrect = dapAns.Any(a =>
                                a.Id_cauhoi == ans.Id_CauHoi &&
                                a.Id == ans.Id_DapAn_Chon &&
                                a.La_dap_an);
                            diemCauHoiDict.TryGetValue(ans.Id_CauHoi, out var diemCauHoi);

                            context.chitiet_Baithi_Khoahocs.Add(new Chitiet_baithi_khoahoc
                            {
                                Id_BaiThi_KetQua = ketQua.Id_BaiThi_KetQua,
                                Id_CauHoi = ans.Id_CauHoi,
                                Id_DapAn_Chon = ans.Id_DapAn_Chon,
                                IsCorrect = isCorrect,
                                Diem_CauHoi = isCorrect ? diemCauHoi : 0m,
                                CreateBy = userGuid,
                                User_id = userGuid,
                                IsDelete = false
                            });

                            if (isCorrect)
                            {
                                soDung++;
                                diemTong += diemCauHoi;
                            }
                            else
                            {
                                soSai++;
                            }
                        }

                        // 5. Tính sai cho những câu chưa nộp
                        var missingIds = allQuestionIds.Except(submittedIds).ToList();
                        foreach (var missingId in missingIds)
                        {
                            context.chitiet_Baithi_Khoahocs.Add(new Chitiet_baithi_khoahoc
                            {
                                Id_BaiThi_KetQua = ketQua.Id_BaiThi_KetQua,
                                Id_CauHoi = missingId,
                                Id_DapAn_Chon = null,
                                IsCorrect = false,
                                Diem_CauHoi = 0m,
                                CreateBy = userGuid,
                                User_id = userGuid,
                                IsDelete = false
                            });
                        }
                        soSai += missingIds.Count;

                        // 6. Cập nhật điểm và thời gian kết thúc
                        ketQua.Diem = diemTong;
                        ketQua.Ngay_Gio_KetThuc = DateTime.UtcNow.AddHours(7);
                        ketQua.UpdateBy = userGuid;

                        await context.SaveChangesAsync();
                        tx.Commit();

                        return Ok(new
                        {
                            ketQua.Id_BaiThi_KetQua,
                            ketQua.Diem,
                            So_Cau_Dung = soDung,
                            So_Cau_Sai = soSai,
                            Lần_Thi = usedAttempts + 1 // lần thi hiện tại
                        });
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        return InternalServerError(ex);
                    }
                }
            }
        }







        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpGet]
        [Route("ketquathi_khoahoc")]
        public async Task<IHttpActionResult> GetKetQuaThi([FromUri] int? id_dethi = null)
        {
            var ci = User.Identity as ClaimsIdentity;
            if (ci == null || !Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            using (var context = new ApplicationDbContext())
            {
                var query = from kq in context.baiThi_KetQua_KhoaHocs
                            join dt in context.dethi_Khoahocs
                                on kq.Id_dethi equals dt.Id_dethi
                            where kq.User_id == userGuid && !kq.IsDelete
                            select new
                            {
                                kq.Id_BaiThi_KetQua,
                                kq.Id_dethi,
                                DeThiTieuDe = dt.Mo_ta,
                                kq.Diem,
                                kq.Ngay_Gio_BatDau,
                                kq.Ngay_Gio_KetThuc, 
                               
                            };

                // Nếu có id_dethi thì lọc thêm
                if (id_dethi.HasValue)
                {
                    query = query.Where(x => x.Id_dethi == id_dethi.Value);
                }

                var ketQuaList = await query.ToListAsync();

                return Ok(ketQuaList);
            }
        }



    }
}
