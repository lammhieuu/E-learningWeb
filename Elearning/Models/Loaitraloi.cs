using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Elearning.Models
{
    public enum LoaiTraLoi
    {
        [Display(Name = "Một đáp án")]
        MotDapAn = 1,

        [Display(Name = "Nhiều đáp án")]
        NhieuDapAn = 2
    }
}