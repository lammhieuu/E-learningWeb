using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using WebGrease.ImageAssemble;
using static System.Net.Mime.MediaTypeNames;

namespace Elearning.Models
{
    [Table("Khoa_hoc")]
    public class Khoa_hoc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id_khoahoc { get; set; }
        public string Ten_khoa_hoc { get; set; }
        public string Mo_ta { get; set; }

        //public int Dieu_kien_thi { get; set; }

        public Guid Createby { get; set; }
        public Guid Updateby { get; set; }
        public Guid Modifyby { get; set; }
        public DateTime Modify_Date { get; set; }
        public Boolean Status { get; set; }
        public Boolean IsDelete { get; set; }
        public DateTime Ngay_bat_dau { get; set; }
        public DateTime Ngay_ket_thuc { get; set; }

        public decimal Gia_tien { get; set; }

        public Guid UserID { get; set; }


        public string Anh_bia { get; set; }


        [JsonIgnore]
        //Quan hệ 1 1
        public virtual Chi_tiet_khoa_hoc Chi_tiet_Khoa_hoc { get; set; }
        //Quan hệ 1 N
        [JsonIgnore]
        public virtual ICollection<Khoa_hoc_file> Khoa_hoc_files { get; set; }
        [JsonIgnore]
        public virtual ICollection<Bai_hoc> Bai_Hocs { get; set; }
        //[JsonIgnore]
        //public virtual ICollection<Cau_hoi> Cau_Hois { get; set; }
        [JsonIgnore]
        public virtual ICollection<Mien_Kien_thuc_Khoa_hoc> Mien_Kien_Thuc_Khoa_Hocs { get; set; }

        [JsonIgnore]
        public virtual ICollection<Dethi_Khoahoc> Dethi_Khoahocs { get; set; }

        [JsonIgnore]
        public virtual ICollection<Khoahoc_rating> Khoa_hoc_ratings { get; set; }
    }
}