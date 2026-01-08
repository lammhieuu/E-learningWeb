using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Elearning.Models
{
    [Table("Bai_hoc")]
    public class Bai_hoc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id_baihoc { get; set; }
        [Required]
        public int Stt { get; set; }
        public string Ten_bai_hoc { get; set; }
        public string Mo_ta {  get; set; }
        [Column(TypeName = "time")]
        public TimeSpan Thoi_gian_bai_Hoc { get; set; }
        public Guid Createby { get; set; }
        public Guid Updateby { get; set; }
        public Guid Modifyby { get; set; }
        public DateTime Modify_Date { get; set; }
        public Boolean IsDelete { get; set; }
        public Guid UserID { get; set; }
        public int Id_khoahoc { get; set; }
        [ForeignKey(nameof(Id_khoahoc))]         
        
        [JsonIgnore]
        public virtual Khoa_hoc Khoa_hoc { get; set; }
        [JsonIgnore]
        public virtual ICollection<Bai_hoc_file> Bai_Hoc_Files { get; set; }
        [JsonIgnore]
        public virtual ICollection<Dethi_baihoc> Dethi_Baihocs { get; set; }
    }
}