using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Elearning.Models
{
    [Table("Luat_Dethi_khoahoc")]
    public class Luat_de_thi
    {
        [Key]
        [ForeignKey(nameof(DeThi))]
        public int Id_dethi { get; set; }

        [Required]
        public int? SlDe { get; set; }

        [Required]
        public int? SlBinhThuong { get; set; }
        
        [Required]
        public int? SlKho { get; set; }
        [Required]
        public double KetQuaDat { get; set; }

        public Guid Createby { get; set; }
        public Guid Updateby { get; set; }
        public Guid Modifyby { get; set; }
        public DateTime Modify_Date { get; set; }

        // Navigation property 1-1 về Dethi_Khoahoc
        [JsonIgnore]
        public virtual Dethi_Khoahoc DeThi { get; set; }
    }
}