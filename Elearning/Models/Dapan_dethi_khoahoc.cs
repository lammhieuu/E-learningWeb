using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Elearning.Models
{
    [Table("Dapan_dethi_khoahoc")]
    public class Dapan_dethi_khoahoc
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int Thu_tu_dap_an { get; set; }
        public string Noi_dung { get; set; }
        public Boolean La_dap_an { get; set; }
        public Guid Createby { get; set; }
        public Guid Updateby { get; set; }
        public Guid Modifyby { get; set; }
        public DateTime Modify_Date { get; set; }
        public Boolean IsDelete { get; set; }
        public Guid UserID { get; set; }
        public int Id_cauhoi { get; set; }
        [ForeignKey(nameof(Id_cauhoi))]
        public virtual Cauhoi_dethi_khoahoc Cauhoi_Dethi_Khoahoc { get; set; }
    }
}