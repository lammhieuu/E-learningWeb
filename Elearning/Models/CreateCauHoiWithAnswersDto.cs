using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Elearning.Models
{
    public class CreateCauHoiWithAnswersDto
    {
        [Required]
        public string NoiDung { get; set; }

        public string DoiTuong { get; set; }

        [Required]
        public Do_kho_cau_hoi DoKho { get; set; }

        public string GhiChu { get; set; }

        [Required]
        public int Diem { get; set; }

        [Required]
        public LoaiTraLoi LoaiTraLoi { get; set; }

        // Danh sách đáp án
        public List<AnswerDto> DapAn { get; set; }
        public List<int> IdMienKienThuc { get; set; }

        public int Dieu_kien_thi { get; set; }

        public string File_dinh_kem { get; set; }   
        public class AnswerDto
        {
            public int? Id { get; set; }
            [Required]
            public string NoiDung { get; set; }
            public bool LaDapAn { get; set; }
        }
    }
}