using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Elearning.Models
{
    [Table("Bai_hoc_file_Progress")]
    public class Bai_hoc_file_Progress
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // Khóa ngoại tới file bài học
        public int Bai_hoc_fileId { get; set; }
        [ForeignKey(nameof(Bai_hoc_fileId))]
        [JsonIgnore]
        public virtual Bai_hoc_file Bai_hoc_file { get; set; }

        // Khóa ngoại tới user (Identity)
        public Guid UserId { get; set; }
       
        [Column(TypeName = "time")]
        public TimeSpan DurationWatched { get; set; }

        [Column(TypeName = "time")]
        public TimeSpan Thoi_gian_dung_video { get; set; }


        public DateTime LastUpdated { get; set; }

        public Boolean IsPassed { get; set; }
    }
}