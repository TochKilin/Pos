using System;

namespace martsystem.Models
{
    public class StockinModel
    {
        public int Id { get; set; }
        public int product_id { get; set; }
        public int quantity { get; set; }

        public decimal cost_price { get; set; } 
        public decimal total_cost { get; set; }
        public DateTime? expiry_date { get; set; }
        public int? supplier_id { get; set; } 
         public string note { get; set; } 
        public string? invoice_no { get; set; }

        public int business_id { get; set; }
        public DateTime date_received { get; set; } = DateTime.Now;
        public DateTime created_at { get; set; } = DateTime.Now;
    }
}