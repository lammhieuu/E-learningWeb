using System.Data.Entity;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using static System.Net.Mime.MediaTypeNames;

namespace Elearning.Models
{
    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit https://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
    public class ApplicationUser : IdentityUser
    {
        public bool Status { get; set; }

        public int Id_thanhpho { get; set; }
       
        public int Id_phuong_xa { get; set; }

        public string DisplayName { get; set; }


        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager, string authenticationType)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, authenticationType);
            // Add custom user claims here
            return userIdentity;
        }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("DefaultConnection", throwIfV1Schema: false)
        {
        }
        public DbSet<Khoa_hoc> khoa_Hocs { get; set; }
        public DbSet<Khoa_hoc_Users> khoa_Hoc_Users { get; set; }


        public DbSet<Khoa_hoc_file> khoa_Hoc_Files { get; set; }
        public DbSet<Bai_hoc> bai_Hocs { get; set; }
        public DbSet<Bai_hoc_file> bai_Hoc_Files { get; set; }
        
        public DbSet<Mien_kien_thuc> mien_Kien_Thucs  { get; set; }
        public DbSet<Mien_Kien_thuc_Khoa_hoc> mien_Kien_Thuc_Khoa_Hocs { get; set; }

        public DbSet<Ngan_hang_cau_hoi> ngan_Hang_Cau_Hois { get; set; }

        public DbSet<Dap_an_ngan_hang_cau_hoi> dap_An_Ngan_Hang_Cau_Hois { get; set; }

        public DbSet<Dethi_Khoahoc> dethi_Khoahocs { get; set; }
        public DbSet<Cauhoi_dethi_khoahoc> cauhoi_Dethi_Khoahocs { get; set; }

        public DbSet<Dapan_dethi_khoahoc> dapan_Dethi_Khoahocs { get; set; }

        public DbSet<Luat_de_thi> luat_De_This { get; set; }
        public DbSet<DM_ket_qua_thi> dm_Ket_Qua_This { get; set; }
        public DbSet<Chitiet_baithi_khoahoc> chitiet_Baithi_Khoahocs { get; set; }
        public DbSet<BaiThi_KetQua_KhoaHoc> baiThi_KetQua_KhoaHocs { get; set; }
        public DbSet<Mien_kien_thuc_cau_hoi> mien_Kien_Thuc_Cau_Hois { get; set; }

        public DbSet<Mien_kien_thuc_cauhoi_dethi_khoahoc> mien_Kien_Thuc_Cauhoi_Dethi_Khoahocs { get; set; }

        public DbSet<Dethi_baihoc> dethi_Baihocs { get; set; }

        public DbSet<Cauhoi_dethi_baihoc> cauhoi_Dethi_Baihocs { get; set; }
        public DbSet<Dapan_dethi_baihoc> dapan_Dethi_Baihocs{ get; set; }

        public DbSet<Mien_kien_thuc_cauhoi_dethi_baihoc> mien_Kien_Thuc_Cauhoi_Dethi_Baihocs{ get; set; }

        public DbSet<Chitiet_baithi_baihoc> chitiet_Baithi_Baihocs{ get; set; }
        public DbSet<Baithi_ketqua_baihoc> baithi_Ketqua_Baihocs { get; set; }



        public DbSet<Bai_hoc_file_Progress> bai_Hoc_File_Progresses { get; set; }
        public DbSet<DM_tinh_thanhpho> dM_Tinh_Thanhphos { get; set; }
        public DbSet<DM_phuong_xa> dM_Phuong_Xas { get; set; }

        public DbSet<Khoahoc_rating> khoahoc_Ratings{ get; set; }





        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }
    }
}