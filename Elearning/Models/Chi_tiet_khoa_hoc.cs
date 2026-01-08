using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static System.Net.Mime.MediaTypeNames;

namespace Elearning.Models
{
    [Table("Chi_tiet_khoa_hoc")]
    public class Chi_tiet_khoa_hoc
    {
        [Key, ForeignKey(nameof(Khoa_hoc))]
        public int Id_khoahoc { get; set; }
        public virtual Khoa_hoc Khoa_hoc { get; set; }
        public string Thoi_gian_khoa_hoc { get; set; }
        public Guid Createby { get; set; }
        public Guid Updateby { get; set; }
        public Guid Modifyby { get; set; }
        public DateTime Modify_Date { get; set; }
        public Boolean IsDelete { get; set; }
        public Guid UserID { get; set; }
      
    }
}