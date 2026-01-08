using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Elearning.Models;
using Newtonsoft.Json;

namespace Elearning.Models
{
    [Table("Cauhoi_dethi_baihoc")]
    public class Cauhoi_dethi_baihoc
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

        public Guid Createby { get; set; }

        public Guid? Updateby { get; set; }

        public Guid? Modifyby { get; set; }

        public DateTime Modify_Date { get; set; }

        public bool IsDelete { get; set; }

        public int Id_dethi { get; set; }
        [ForeignKey(nameof(Id_dethi))]
        public virtual Dethi_baihoc Dethi_Baihoc { get; set; }

        [JsonIgnore]
        public virtual ICollection<Dapan_dethi_baihoc> Dapan_Dethi_Baihocs { get; set; }
        [JsonIgnore]
        public virtual ICollection<Mien_kien_thuc_cauhoi_dethi_baihoc> Mien_Kien_Thuc_Cauhoi_Dethi_Baihocs { get; set; }
        [JsonIgnore]
        public virtual ICollection<Chitiet_baithi_baihoc> Chitiet_Baithi_Baihocs { get; set; }

    }
}
