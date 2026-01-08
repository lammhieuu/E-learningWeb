using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Elearning.Models
{
    [Table("Mien_kien_thuc")]
    public class Mien_kien_thuc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id_mien_kien_thuc { get; set; }
        public string Ten_mien_kien_thuc { get; set; }
        public string Mo_ta { get; set; }
        public Guid Createby { get; set; }
        public Guid Updateby { get; set; }
        public Guid Modifyby { get; set; }
        public DateTime Modify_Date { get; set; }
        public Boolean Status { get; set; }
        public Boolean IsDelete { get; set; }
        public Guid UserID { get; set; }
        [JsonIgnore]
        public virtual ICollection<Mien_Kien_thuc_Khoa_hoc> Mien_Kien_Thuc_Khoa_Hocs { get; set; }

        [JsonIgnore]
        public virtual ICollection<Mien_kien_thuc_cau_hoi> Mien_Kien_Thuc_Cau_Hois { get; set; }
        [JsonIgnore]
        public virtual ICollection<Mien_kien_thuc_cauhoi_dethi_baihoc> Mien_Kien_Thuc_Cauhoi_Dethi_Baihocs { get; set; }
        [JsonIgnore]
        public virtual ICollection<Mien_kien_thuc_cauhoi_dethi_khoahoc> Mien_Kien_Thuc_Cauhoi_Dethi_Khoahocs { get; set; }
    }
}