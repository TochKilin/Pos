using System;
using System.ComponentModel.DataAnnotations;

namespace martsystem.Models
{
    public class PromotionProduct
{
    public int Id { get; set; }
    public int PromotionId { get; set; }
    public int ProductId { get; set; }
}
}