using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Elearning.Models
{

    public class CourseDto
    {
        public string Ten_khoa_hoc { get; set; }
        public string Mo_ta { get; set; }
        public DateTime? Ngay_bat_dau { get; set; }
        public DateTime? Ngay_ket_thuc { get; set; }

        public decimal Gia_tien { get; set; }

        public string Anh_bia { get; set; } 
    }
    public class TaoKhoaHocFullRequest
    {
        public CourseDto Course { get; set; }
        public List<int> MienIds { get; set; }
    }
}