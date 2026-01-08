using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Elearning.Models
{
    [Table("Mien_Kien_thuc_cauhoi_dethi_khoahoc")]
    public class Mien_kien_thuc_cauhoi_dethi_khoahoc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int Id_cauhoi { get; set; }

        [ForeignKey(nameof(Id_cauhoi))]
        [JsonIgnore]
        public virtual Cauhoi_dethi_khoahoc Cauhoi_Dethi_Khoahoc { get; set; }

        public int Id_mien_kien_thuc { get; set; }

        [ForeignKey(nameof(Id_mien_kien_thuc))]
        public virtual Mien_kien_thuc MienKienThuc { get; set; }

        public Guid Createby { get; set; }
        public Guid Updateby { get; set; }
        public Guid Modifyby { get; set; }
        public DateTime CreateDate { get; set; }
        public bool IsDelete { get; set; }
    }
}