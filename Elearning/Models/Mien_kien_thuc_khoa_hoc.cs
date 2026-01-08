using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace Elearning.Models
{
        [Table("Mien_Kien_thuc_khoa_hoc")]
        public class Mien_Kien_thuc_Khoa_hoc
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int Id { get; set; }

            public int Id_khoahoc { get; set; }
            [ForeignKey(nameof(Id_khoahoc))]
            [JsonIgnore]    
            public virtual Khoa_hoc KhoaHoc { get; set; }
            public int Id_mien_kien_thuc { get; set; }

            [ForeignKey(nameof(Id_mien_kien_thuc))]
            
            public virtual Mien_kien_thuc MienKienThuc { get; set; }

       
            public Guid Createby { get; set; }
            public Guid Updateby { get; set; }
            public Guid Modifyby { get; set; }
            public DateTime CreateDate { get; set; }
            
            public Boolean IsDelete { get; set; }

        }
    
}