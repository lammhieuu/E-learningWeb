using Elearning.Models;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq; // You need this for FirstOrDefault
using System.Web.Mvc;


namespace TenProject.Controllers
{
    public class AdminController : Controller
    {
        // ... (Dashboard, Lophoc, Nguoidung, Khoahoc actions are correct and unchanged) ...

        public ActionResult Dashboard()
        {
            return View();
        }
        public ActionResult Khoahoc()
        {
            // Logic xử lý để hiển thị trang quản lý danh mục
            ViewBag.Breadcrumbs = new List<BreadcrumbItem>
            {
                new BreadcrumbItem { Name = "Khóa học", Url = Url.Action("Khoahoc", "Admin"), IsActive = true }
            };
            return View();
        }
        public ActionResult Danhmuc()
        {
            // Logic xử lý để hiển thị trang quản lý danh mục
            return View();
        }

        public ActionResult Phuongxa()
        {
            // Logic xử lý để hiển thị trang quản lý danh mục
            return View();
        }
        public ActionResult Mienkienthuc()
        {
            // Logic xử lý để hiển thị trang quản lý danh mục
            return View();
        }
        public ActionResult Lophoc()
        {
            ViewBag.Breadcrumbs = new List<BreadcrumbItem>
            {
                new BreadcrumbItem { Name = "Lớp học", Url = Url.Action("Lophoc", "Admin"), IsActive = true }
            };
            return View();
        }


        public ActionResult Nguoidung()
        {
            ViewBag.Breadcrumbs = new List<BreadcrumbItem>
            {
                new BreadcrumbItem { Name = "Người dùng", Url = Url.Action("Nguoidung", "Admin"), IsActive = true }
            };
            return View();
        }

        [Route("support")]
        public ActionResult ChinhSach()
        {
            return View();
        }

        





        // Trong KhoaHocTheoLop
        //    public ActionResult KhoaHocTheoLop(int id_lophoc)
        //    {
        //        ViewBag.IdLopHoc = id_lophoc;

        //        // Lấy tên lớp học
        //        string tenLopHoc = GetTenLopHoc(id_lophoc);

        //        ViewBag.Breadcrumbs = new List<BreadcrumbItem>
        //{
        //    new BreadcrumbItem { Name = tenLopHoc, Url = Url.Action("Lophoc", "Admin"), IsActive = false },
        //    new BreadcrumbItem { Name = "Khóa học", Url = Url.Action("KhoaHocTheoLop", "Admin", new { id_lophoc = id_lophoc }), IsActive = true }
        //};
        //        return View();
        //    }

        // Trong BaiHocTheoKhoaHoc
        public ActionResult BaiHocTheoKhoaHoc(int id_khoahoc)
        {
            ViewBag.IdKhoaHoc = id_khoahoc;

            //int id_lophoc = GetLopHocIdFromKhoaHoc(id_khoahoc);

            // Lấy tên lớp học và khóa học
            //string tenLopHoc = GetTenLopHoc(id_lophoc);
            string tenKhoaHoc = GetTenKhoaHoc(id_khoahoc);

            ViewBag.Breadcrumbs = new List<BreadcrumbItem>
            {
                //new BreadcrumbItem { Name = tenLopHoc, Url = Url.Action("Lophoc", "Admin"), IsActive = false },
                new BreadcrumbItem { Name = tenKhoaHoc, Url = Url.Action("KhoaHoc", "Admin"),  IsActive = false },
                new BreadcrumbItem { Name = "Bài học", Url = Url.Action("BaiHocTheoKhoaHoc", "Admin", new { id_khoahoc = id_khoahoc }), IsActive = true }
            };
            return View();
        }

        // Trong ChiTietBaiHoc
        public ActionResult ChiTietBaiHoc(int id_baihoc)
        {
            ViewBag.IdBaiHoc = id_baihoc;

            int id_khoahoc = GetKhoaHocIdFromBaiHoc(id_baihoc);
            //int id_lophoc = GetLopHocIdFromKhoaHoc(id_khoahoc);

            // Lấy tên lớp học, khóa học và bài học
            //string tenLopHoc = GetTenLopHoc(id_lophoc);
            string tenKhoaHoc = GetTenKhoaHoc(id_khoahoc);
            string tenBaiHoc = GetTenBaiHoc(id_baihoc);

            ViewBag.Breadcrumbs = new List<BreadcrumbItem>
    {
        //new BreadcrumbItem { Name = tenLopHoc, Url = Url.Action("Lophoc", "Admin"), IsActive = false },
                new BreadcrumbItem { Name = tenKhoaHoc, Url = Url.Action("KhoaHoc", "Admin"),  IsActive = false },
        new BreadcrumbItem { Name = tenBaiHoc, Url = Url.Action("BaiHocTheoKhoaHoc", "Admin", new { id_khoahoc = id_khoahoc }), IsActive = false },
        new BreadcrumbItem { Name = "Chi tiết bài học", Url = Url.Action("ChiTietBaiHoc", "Admin", new { id_baihoc = id_baihoc }), IsActive = true }
    };
            return View();
        }

        // Trong CauHoiDeThi
        public ActionResult CauHoiDeThi(int id_dethi)
        {
            ViewBag.IdDeThi = id_dethi;

            int id_khoahoc = GetKhoaHocIdFromDeThi(id_dethi);
            //int id_lophoc = GetLopHocIdFromKhoaHoc(id_khoahoc);

            // Lấy tên lớp học, khóa học và đề thi
            //string tenLopHoc = GetTenLopHoc(id_lophoc);
            string tenKhoaHoc = GetTenKhoaHoc(id_khoahoc);
            string tenDeThi = GetTenDeThi(id_dethi);

            ViewBag.Breadcrumbs = new List<BreadcrumbItem>
    {
        //new BreadcrumbItem { Name = tenLopHoc, Url = Url.Action("Lophoc", "Admin"), IsActive = false },
                new BreadcrumbItem { Name = tenKhoaHoc, Url = Url.Action("KhoaHoc", "Admin"),  IsActive = false },
        new BreadcrumbItem { Name = tenDeThi, Url = Url.Action("BaiHocTheoKhoaHoc", "Admin", new { id_khoahoc = id_khoahoc }), IsActive = false },
        new BreadcrumbItem { Name = "Câu hỏi đề thi", Url = Url.Action("CauHoiDeThi", "Admin", new { id_dethi = id_dethi }), IsActive = true }
    };
            return View();
        }

        //private int GetLopHocIdFromKhoaHoc(int id_khoahoc)
        //{
        //    using (var db = new ApplicationDbContext())
        //    {
        //        var khoahoc = db.khoa_Hocs.FirstOrDefault(k => k.Id_khoahoc == id_khoahoc);
        //        return khoahoc?.Id_lophoc ?? 0; // Assuming the property name is Id_lophoc
        //    }
        //}

        private int GetKhoaHocIdFromBaiHoc(int id_baihoc)
        {
            using (var db = new ApplicationDbContext())
            {
                var baihoc = db.bai_Hocs.FirstOrDefault(b => b.Id_baihoc == id_baihoc);
                return baihoc?.Id_khoahoc ?? 0; // Assuming the property name is Id_khoahoc
            }
        }

        private int GetKhoaHocIdFromDeThi(int id_dethi)
        {
            using (var db = new ApplicationDbContext())
            {
                var dethi = db.dethi_Khoahocs.FirstOrDefault(d => d.Id_dethi == id_dethi);
                return dethi?.Id_khoahoc ?? 0; // Assuming the property name is Id_khoahoc
            }
        }

        //private string GetTenLopHoc(int id_lophoc)
        //{
        //    using (var db = new ApplicationDbContext())
        //    {
        //        var lophoc = db.lop_Hocs.FirstOrDefault(l => l.Id_lophoc == id_lophoc);
        //        return lophoc?.Ten_lop ?? "Lớp học"; // Trả về tên lớp hoặc một giá trị mặc định
        //    }
        //}

        private string GetTenKhoaHoc(int id_khoahoc)
        {
            using (var db = new ApplicationDbContext())
            {
                var khoahoc = db.khoa_Hocs.FirstOrDefault(k => k.Id_khoahoc == id_khoahoc);
                return khoahoc?.Ten_khoa_hoc ?? "Khóa học"; // Trả về tên khóa học hoặc một giá trị mặc định
            }
        }

        private string GetTenBaiHoc(int id_baihoc)
        {
            using (var db = new ApplicationDbContext())
            {
                var baihoc = db.bai_Hocs.FirstOrDefault(b => b.Id_baihoc == id_baihoc);
                return baihoc?.Ten_bai_hoc ?? "Bài học"; // Trả về tên bài học hoặc một giá trị mặc định
            }
        }

        private string GetTenDeThi(int id_dethi)
        {
            using (var db = new ApplicationDbContext())
            {
                var dethi = db.dethi_Khoahocs.FirstOrDefault(d => d.Id_dethi == id_dethi);
                return dethi?.Ten_de_thi ?? "Đề thi"; // Trả về tên đề thi hoặc một giá trị mặc định
            }
        }

        public ActionResult test()
        {
            
            return View();
        }
    }
}