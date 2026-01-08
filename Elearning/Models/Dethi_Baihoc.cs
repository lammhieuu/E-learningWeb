using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Elearning.Models
{
    [Table("Dethi_baihoc")]
    public class Dethi_baihoc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id_dethi { get; set; }

        [Required]
        [StringLength(200)]
        public string Ten_de_thi { get; set; }

        [StringLength(500)]
        public string Mo_ta { get; set; }

        [Column(TypeName = "time")]
        public TimeSpan Thoi_gian_de_thi { get; set; }
        public int Dieu_kien_thi { get; set; }

        public Guid Createby { get; set; }

        public Guid? Updateby { get; set; }

        public Guid? Modifyby { get; set; }

        public DateTime Modify_Date { get; set; }

        public bool IsDelete { get; set; }

        // Khóa ngoại tới bài học
        public int Id_baihoc { get; set; }

        [ForeignKey(nameof(Id_baihoc))]
        public virtual Bai_hoc Bai_Hoc { get; set; }

        [JsonIgnore]
        public virtual ICollection<Cauhoi_dethi_baihoc> Cauhoi_Dethi_Baihocs { get; set; }

       
    }
}