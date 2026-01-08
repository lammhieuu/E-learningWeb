using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Elearning.Models
{
    [Table("DM_ket_qua_thi")]
    public class DM_ket_qua_thi
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id_ket_qua_thi { get; set; }
        public string Ten_ket_qua_thi { get; set; }
        public bool IsDelete { get; set; } = false;

        public Guid CreateBy { get; set; }
        public Guid? UpdateBy { get; set; }
        public Guid? ModifyBy { get; set; }
    }
}