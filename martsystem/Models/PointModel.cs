using System;

namespace martsystem.Models
{
    public class PointModel
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public int TotalPoint { get; set; }

        public decimal TotalSpent { get; set; }

        public int Status { get; set; }

        public int? business_id { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}