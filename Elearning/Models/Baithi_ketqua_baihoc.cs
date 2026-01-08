using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Elearning.Models
{
    [Table("BaiThi_KetQua_BaiHoc")]
    public class Baithi_ketqua_baihoc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id_BaiThi_KetQua { get; set; }

        public int Id_dethi { get; set; }
        [ForeignKey(nameof(Id_dethi))]
        public virtual Dethi_Khoahoc DeThi { get; set; }

        public Guid User_id { get; set; }

        public decimal Diem { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime Ngay_Gio_BatDau { get; set; }
        [Column(TypeName = "datetime2")]
        public DateTime Ngay_Gio_KetThuc { get; set; }

        public int Id_ketquathi { get; set; }

        public bool IsDelete { get; set; } = false;
        public Guid CreateBy { get; set; }
        public Guid UpdateBy { get; set; }
        public Guid ModifyBy { get; set; }


        public virtual ICollection<Chitiet_baithi_baihoc> Chitiet_Baithi_Baihocs { get; set; }
    }
}