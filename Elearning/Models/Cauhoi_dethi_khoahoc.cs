using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using System.Data.Entity;

namespace Elearning.Models
{
    [Table("Cauhoi_dethi_khoahoc")]
    public class Cauhoi_dethi_khoahoc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id_cauhoi { get; set; }
        [Required]
        public string Noi_dung { get; set; }
        public string Doi_tuong { get; set; }
        public string Ghi_chu { get; set; }

        [Required]
        public Do_kho_cau_hoi Do_kho_cau_hoi { get; set; }
        [Required]
        public int Diem { get; set; }
        [Required]
        public LoaiTraLoi Loai_tra_loi { get; set; }


        public String File_dinh_kem { get; set; }   

        public Guid Createby { get; set; }
        public Guid? Updateby { get; set; }
        public Guid? Modifyby { get; set; }
        public DateTime Modify_Date { get; set; }
        public Boolean IsDelete { get; set; }

        
        public int Id_dethi { get; set; }
        [ForeignKey(nameof(Id_dethi))]
        public virtual Dethi_Khoahoc Dethi_Khoahoc { get; set; }

        [JsonIgnore]
        public virtual ICollection<Dapan_dethi_khoahoc> Dapan_Dethi_Khoahocs { get; set; }

        [JsonIgnore]
        public virtual ICollection<Chitiet_baithi_khoahoc> ChiTiet_BaiThis { get; set; }
        [JsonIgnore]
        public virtual ICollection<Mien_kien_thuc_cauhoi_dethi_khoahoc> Mien_Kien_Thuc_Cauhoi_Dethi_Khoahocs { get; set; }
    }
}