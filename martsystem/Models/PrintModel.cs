using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace martsystem.Models
{
    public class PrintModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public string? printer_name { get; set; }
        public string? printer_type { get; set; }
        public string? paper_size { get; set; }
        public string? connection { get; set; }
        public string? store_name { get; set; }
        public string? footer { get; set; }
        public string? header { get; set; }

    }

}