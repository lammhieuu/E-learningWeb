using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Elearning.Models
{
    [Table("Bai_hoc_file")]
    public class Bai_hoc_file
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string Ten_file { get; set; }
        public string Loai_file { get; set; }

        //public string Loai_file_goc { get; set; }
        public string File_path { get; set; }
        public long File_size { get; set; }


        public string VideoDescription { get; set; }
        public string ThumbnailUrl { get; set; }
        public string SiteName { get; set; }


        [Column(TypeName = "time")]
        public TimeSpan Thoi_gian_bai_giang { get; set; }



        public Guid Createby { get; set; }
        public Guid Updateby { get; set; }
        public Guid Modifyby { get; set; }
        public DateTime Modify_Date { get; set; }
        public Boolean IsDelete { get; set; }
        public Guid UserID { get; set; }
        public int Id_baihoc { get; set; }
        [ForeignKey(nameof(Id_baihoc))]

        [JsonIgnore]
        public virtual Bai_hoc Bai_hoc { get; set; }


        [JsonIgnore]
        public virtual ICollection<Bai_hoc_file_Progress> Bai_Hoc_File_Progresses { get; set; }
    }
}