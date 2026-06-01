// Models/RecipeModel.cs
using System.ComponentModel.DataAnnotations.Schema;

namespace martsystem.Models
{
    [Table("Recipes")] // បញ្ជាក់ឈ្មោះ Table ឱ្យច្បាស់
    public class RecipeModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string IngredientName { get; set; }
        public double QtyPerUnit { get; set; }
        public decimal CostPerUnit { get; set; }
        public string UnitName { get; set; } = "Unit";
        public int business_id { get; set; }
    }
}