using System;
using System.ComponentModel.DataAnnotations;

namespace martsystem.Models
{
    public class Promotion
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string Type { get; set; }
        public decimal Value { get; set; }

        public DateTime? Start_Date { get; set; }
        public DateTime? End_Date { get; set; }

        public decimal Min_Order { get; set; }
        public int Status { get; set; }

        public int? business_id { get; set; }

        public DateTime Created_At { get; set; }
    }
}