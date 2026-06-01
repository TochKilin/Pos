using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace martsystem.Models
{
    [Table("businesses")]
    public class BusinesModel
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name_kh")]
        [MaxLength(255)]
        public string? NameKh { get; set; }

        [Column("name_en")]
        [Required]
        [MaxLength(255)]
        public string NameEn { get; set; } = string.Empty;

        [Column("currency")]
        [MaxLength(10)]
        public string? Currency { get; set; }

        [Column("biz_type")]
        [MaxLength(100)]
        public string? BizType { get; set; }

        [Column("address")]
        public string? Address { get; set; }

        [Column("logo_path")]
        public string? LogoPath { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public virtual ICollection<UserModel> Users { get; set; } = new List<UserModel>();
    }
}