using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace Elearning.Models
{
    [Table("DM_phuong_xa")]
    public class DM_phuong_xa
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id_phuong_xa { get; set; }

        [Required, MaxLength(200)]
        public string Ten_phuong_xa { get; set; }


        [ForeignKey(nameof(TinhThanhPho))]
        public int Id_tinh_thanh_Pho { get; set; }


        [JsonIgnore] 
        public virtual DM_tinh_thanhpho TinhThanhPho { get; set; }

     
        public bool IsDelete { get; set; } = false;

  
        public Guid CreateBy { get; set; }

        public Guid UpdateBy { get; set; }

        public Guid? ModifyBy { get; set; }

    }
}

