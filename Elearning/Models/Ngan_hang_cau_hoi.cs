using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace Elearning.Models
{
    public class Ngan_hang_cau_hoi
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id_cauhoi { get; set; }
        [Required]
        public string Noi_dung { get; set; }
        public string Doi_tuong { get; set; }
    



        [Required]
        public Do_kho_cau_hoi Do_kho_cau_hoi { get; set; }
        public string Ghi_chu { get; set; }
        [Required]
        public int Diem { get; set; }
        [Required]
        public LoaiTraLoi Loai_tra_loi { get; set; }
        public Guid Createby { get; set; }
        public Guid? Updateby { get; set; }
        public Guid? Modifyby { get; set; }
        public DateTime Modify_Date { get; set; }
        public Boolean IsDelete { get; set; }

        public int Id_khoahoc { get; set; }

        public Guid UserID { get; set; }
        [JsonIgnore]
        public virtual ICollection<Dap_an_ngan_hang_cau_hoi> Dap_An_Ngan_Hang_Cau_Hois { get; set; }
        [JsonIgnore]
        public virtual ICollection<Mien_kien_thuc_cau_hoi> Mien_Kien_thuc_Cau_Hois { get; set; }

    }
}