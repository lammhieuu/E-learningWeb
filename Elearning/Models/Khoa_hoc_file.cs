using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Elearning.Models
{
    [Table("Khoa_hoc_file")]
    public class Khoa_hoc_file
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string Ten_file { get; set; }
        public string Loai_file { get; set; }
        public string File_path { get; set; }
        public long File_size { get; set; }
        public Guid Createby { get; set; }
        public Guid Updateby { get; set; }
        public Guid Modifyby { get; set; }
        public DateTime Modify_Date { get; set; }
        public Boolean IsDelete { get; set; }
        public Guid UserID { get; set; }
        public int Id_khoahoc { get; set; }
        [ForeignKey(nameof(Id_khoahoc))]
        public virtual Khoa_hoc Khoa_hoc { get; set; }

    }
}