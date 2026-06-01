using System;

namespace martsystem.Models
{
    public class StockoutModel{
    public int Id { get; set; }
    public int product_id { get; set; }
    public int quantity { get; set; }
    public int business_id { get; set; }
    public DateTime created_at { get; set; } = DateTime.Now;
    
    }
}