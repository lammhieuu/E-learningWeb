using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Windows.Input;

namespace Elearning.Models
{
    [Table("Khoa_hoc_rating")]
    public class Khoahoc_rating
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

  
        public int Id_khoahoc { get; set; }
        public virtual Khoa_hoc Khoa_Hoc { get; set; }


        public string UserId { get; set; }
        public virtual ApplicationUser User { get; set; }

        public int Rating { get; set; }
   
        public DateTime CreatedAt { get; set; } 
        public DateTime UpdatedAt { get; set; } 
    }
}