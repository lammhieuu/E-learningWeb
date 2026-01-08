using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Elearning.Models
{
    [Table("Dap_an_ngan_hang_cau_hoi")]
    public class Dap_an_ngan_hang_cau_hoi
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
        public virtual Ngan_hang_cau_hoi Ngan_Hang_Cau_Hoi { get; set; }
    }
}