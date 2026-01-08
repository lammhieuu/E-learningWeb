using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Elearning.Models
{
    [Table("Khoa_hoc_User")]
    public class Khoa_hoc_Users
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int Id_khoahoc { get; set; }
        [ForeignKey(nameof(Id_khoahoc))]
        public virtual Khoa_hoc Khoa_Hoc { get; set; }

        public Guid UserId { get; set; }

        public DateTime JoinDate { get; set; }

        public Boolean IsDeleted { get; set; }
    }
}