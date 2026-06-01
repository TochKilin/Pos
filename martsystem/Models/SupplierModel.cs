using System;

namespace martsystem.Models
{
    public class SupplierModel
    {
        public int Id { get; set; }
        public string name { get; set; }
        public string? phone { get; set; }
        public string? email { get; set; }
        public string? address { get; set; }
        public int business_id { get; set; }
        public DateTime created_at { get; set; } = DateTime.Now;
    }
}