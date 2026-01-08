using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Elearning.Models
{
    [Table("Chitiet_baithi_baihoc")]
    public class Chitiet_baithi_baihoc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id_ChiTiet { get; set; }


        public int Id_BaiThi_KetQua { get; set; }
        [ForeignKey(nameof(Id_BaiThi_KetQua))]
        public virtual Baithi_ketqua_baihoc Baithi_Ketqua_Baihoc { get; set; }


        public int Id_CauHoi { get; set; }
        [ForeignKey(nameof(Id_CauHoi))]
        public virtual Cauhoi_dethi_baihoc CauHoi { get; set; }


        public int Id_DapAn_Chon { get; set; }
        public decimal Diem_CauHoi { get; set; }

        public bool IsCorrect { get; set; }

        // Hệ thống
        public bool IsDelete { get; set; }
        public Guid CreateBy { get; set; }
        public Guid UpdateBy { get; set; }
        public Guid ModifyBy { get; set; }
        public Guid User_id { get; set; }
    }
}