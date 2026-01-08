using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Elearning.Models
{
    public enum Do_kho_cau_hoi
    {
        [Display(Name = "Dễ")]
        De = 1,

        [Display(Name = "Bình thường")]
        Binhthuong = 2,

        [Display(Name = "Khó")]
        Kho = 3,


    }
}