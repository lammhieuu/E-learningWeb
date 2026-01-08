using Elearning.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;
using static Elearning.Controllers.ExamController;

namespace Elearning.Controllers
{
    [Authorize(Roles = "admin, giáo viên, giáo viên")]
    [RoutePrefix("api/baithi_baihoc")]
    public class ChitietbaithibaihocController : ApiController
    {
        private readonly ApplicationDbContext _context;

        public ChitietbaithibaihocController()
        {
            _context = new ApplicationDbContext();
        }
        // DTO định nghĩa input
        public class Exam_SubmitDto
        {
            public int Id_dethi { get; set; }
            public Answer_Dto[] DanhSach { get; set; }

            public class Answer_Dto
            {
                public int Id_CauHoi { get; set; }
                public int Id_DapAn_Chon { get; set; }
            }

        }
        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpPost]
        [Route("thikhoahoc")]
        public async Task<IHttpActionResult> SubmitExam([FromUri] int id_dethi, [FromBody] ExamSubmitDto dto)

        {
            if (dto?.DanhSach == null || dto.DanhSach.Length == 0)
                return BadRequest("Dữ liệu nộp bài không hợp lệ.");

            // 1. Lấy userId
            var ci = (ClaimsIdentity)User.Identity;
            if (!Guid.TryParse(ci.FindFirst("userId")?.Value, out var userGuid))
                return Unauthorized();

            using (var context = new ApplicationDbContext()) // hoặc tên context thực tế của bạn

            using (var tx = context.Database.BeginTransaction())
            {
                try
                {
                    // 2. Tạo bản ghi chung cho bài thi (chưa có điểm, thời gian kết thúc, kết quả)
                    var ketQua = new BaiThi_KetQua_KhoaHoc
                    {
                        Id_dethi = id_dethi,
                        User_id = userGuid,
                        Ngay_Gio_BatDau = DateTime.UtcNow,
                        CreateBy = userGuid,
                        IsDelete = false
                    };
                    context.baiThi_KetQua_KhoaHocs.Add(ketQua);
                    await context.SaveChangesAsync();  // EF sinh Id_BaiThi_KetQua

                    // 3. Lấy đáp án đúng để so sánh
                    var cauHoiIds = dto.DanhSach.Select(x => x.Id_CauHoi).ToList();
                    var dapAns = await context.dapan_Dethi_Khoahocs
                        .Where(a => cauHoiIds.Contains(a.Id_cauhoi) && !a.IsDelete)
                        .Select(a => new { a.Id, a.La_dap_an, a.Id_cauhoi })
                        .ToListAsync();

                    int soDung = 0, soSai = 0;
                    decimal diemTong = 0m;
                    var diemCauHoiDict = await context.cauhoi_Dethi_Khoahocs
                                        .Where(q => cauHoiIds.Contains(q.Id_cauhoi) && !q.IsDelete)
                                        .ToDictionaryAsync(q => q.Id_cauhoi, q => q.Diem);

                    // 4. Lưu chi tiết từng câu và tính điểm
                    foreach (var ans in dto.DanhSach)
                    {
                        bool isCorrect = dapAns.Any(a =>
                            a.Id_cauhoi == ans.Id_CauHoi &&
                            a.Id == ans.Id_DapAn_Chon &&
                            a.La_dap_an);

                        diemCauHoiDict.TryGetValue(ans.Id_CauHoi, out var diemCauHoi);

                        var chiTiet = new Chitiet_baithi_khoahoc
                        {
                            Id_BaiThi_KetQua = ketQua.Id_BaiThi_KetQua,
                            Id_CauHoi = ans.Id_CauHoi,
                            Id_DapAn_Chon = ans.Id_DapAn_Chon,
                            IsCorrect = isCorrect,
                            Diem_CauHoi = isCorrect ? diemCauHoi : 0,
                            CreateBy = userGuid,
                            User_id = userGuid,
                            IsDelete = false
                        };
                        context.chitiet_Baithi_Khoahocs.Add(chiTiet);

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

                    // 5. Lấy luật đề thi để xác định "Đạt/Không đạt"
                    var luat = await context.luat_De_This
                        .FirstOrDefaultAsync(l => l.Id_dethi == id_dethi);
                    if (luat == null)
                    {
                        tx.Rollback();
                        return BadRequest("Chưa cấu hình luật cho đề thi này.");
                    }

                    // 6. Gán kết quả đạt hay không (1 = Đạt, 2 = Không đạt)
                    ketQua.Id_ket_qua_thi = diemTong >= (decimal)luat.KetQuaDat ? 1 : 2;

                    // 7. Cập nhật tổng kết quả vào ketQua
                    ketQua.Diem = diemTong;
                    ketQua.Ngay_Gio_KetThuc = DateTime.UtcNow;
                    ketQua.UpdateBy = userGuid;

                    await context.SaveChangesAsync();
                    tx.Commit();

                    // 8. Trả về kết quả tóm tắt
                    return Ok(new
                    {
                        ketQua.Id_BaiThi_KetQua,
                        ketQua.Diem,
                        So_Cau_Dung = soDung,
                        So_Cau_Sai = soSai,
                        KetQuaThi = ketQua.Id_ket_qua_thi  // 1 hoặc 2
                    });
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    return InternalServerError(ex);
                }
            }
        }

        //[Authorize(Roles = "admin, giáo viên, học viên")]
        //[HttpGet]
        //[Route("ketquathi")]
        //public async Task<IHttpActionResult> GetKetQuaThi([FromUri] Guid userId)
        //{
        //    using (var context = new ApplicationDbContext()) // ← Sửa dòng này
        //    {
        //        var ketQuaList = await context.baiThi_KetQua_KhoaHocs
        //            .Where(x => x.User_id == userId && !x.IsDelete)
        //            .Select(x => new
        //            {
        //                x.Id_BaiThi_KetQua,
        //                x.Id_dethi,
        //                x.Diem,
        //                //x.Ngay_Gio_BatDau,
        //                //x.Ngay_Gio_KetThuc,
        //                KetQuaThi = x.Id_ket_qua_thi == 1 ? "Đạt" : "Không đạt"
        //            })
        //            .ToListAsync();

                
        //        return Ok(ketQuaList);
        //    }
        //}





        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _context.Dispose();
            base.Dispose(disposing);
        }
    }

    
}
