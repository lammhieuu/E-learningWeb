using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace Elearning.Models
{
    [Table("Dethi_khoahoc")]
    public class Dethi_Khoahoc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id_dethi { get; set; }
        public string Ten_de_thi { get; set; }
        public string Mo_ta { get; set; }

        [Column(TypeName = "time")]
        public TimeSpan Thoi_gian_de_thi { get; set; }

        public int Dieu_kien_thi { get; set; } // điều kiện để được thi

        public int So_lan_thi {get; set; }

        public int Ket_qua_dat { get; set; } // kêt quả cần được để biết đạt hay k
        public Guid Createby { get; set; }
        public Guid Updateby { get; set; }
        public Guid Modifyby { get; set; }
        public int Id_khoahoc { get; set; }
        public Boolean IsDelete { get; set; }

        public Boolean Active { get; set; } // trạng thái kích hoạt hay không

        [ForeignKey(nameof(Id_khoahoc))]
        public virtual Khoa_hoc Khoa_Hoc { get; set; }
        [JsonIgnore]
        public virtual ICollection<Cauhoi_dethi_khoahoc> Cauhoi_Dethi_Khoahocs { get; set; }
        // 1-1 với luật đề thi
        [JsonIgnore]
        public virtual Luat_de_thi LuatDeThi { get; set; }
    }
}