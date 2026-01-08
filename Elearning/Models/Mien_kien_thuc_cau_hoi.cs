using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Elearning.Models
{
    [Table("Mien_Kien_thuc_cau_hoi")]
    public class Mien_kien_thuc_cau_hoi
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int Id_cauhoi { get; set; }

        [ForeignKey(nameof(Id_cauhoi))]
        [JsonIgnore]
        public virtual Ngan_hang_cau_hoi Ngan_Hang_Cau_Hoi { get; set; }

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