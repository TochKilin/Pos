using System;
using System.ComponentModel.DataAnnotations;

namespace martsystem.Models
{
    public class CategoryModel
    {
        public int Id { get; set; }
        [Required]
        public string TemplateName { get; set; } = string.Empty;
        public string TypeProduct { get; set; } = string.Empty;
        public string CustomAttribute { get; set; } = string.Empty;
        public string? Image { get; set; }
        public int? business_id { get; set; }
        public int? category_id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}