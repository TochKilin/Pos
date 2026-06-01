using System;

namespace martsystem.Models
{
    public class SpentModel
    {
        public int Id { get; set; }
        public string title { get; set; }
        public decimal amount { get; set; }  
        public string note { get; set; }
        public int? user_id { get; set; }
      
        public int category_id { get; set; }

        public int? business_id { get; set; }
        public DateTime? created_at { get; set; }
    }
}