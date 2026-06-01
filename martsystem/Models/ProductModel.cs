using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

using System.ComponentModel.DataAnnotations.Schema;

namespace martsystem.Models
{
    public class ProductModel
    {
        public int Id { get; set; }

        [Required]
        public string product_name { get; set; } = string.Empty;

        [Required]
        public int category_id { get; set; }

        [Required]
        public decimal price { get; set; }

        public int stock_quantity { get; set; } = 0;

        public string? barcode { get; set; }

        public string unit { get; set; } = "Piece";

        public string? description { get; set; }

        public string? product_image{ get; set; }

        public int status { get; set; }

        public int min_stock { get; set; } = 0;

        public DateTime created_at { get; set; } = DateTime.Now;

        [Column("business_id")]
    public int BusinessId { get; set; }

    }
}