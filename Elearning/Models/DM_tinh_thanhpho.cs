using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace Elearning.Models
{
    [Table("DM_tinh_thanh_pho")]
    public class DM_tinh_thanhpho
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id_tinh_thanh_Pho { get; set; }
        public string Ten_tinh_thanh_pho { get; set; }
        public bool IsDelete { get; set; } = false;

        public Guid CreateBy { get; set; }
        public Guid? UpdateBy { get; set; }
        public Guid? ModifyBy { get; set; }

        [JsonIgnore]
        public virtual ICollection<DM_phuong_xa> DM_Phuong_Xas { get; set; }
    }
}