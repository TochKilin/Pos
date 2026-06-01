using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace martsystem.Models
{
    public class SettingModel
    {
public int Id { get; set; }

    [Column("store_name")] 
    public string StoreName { get; set; }

    [Column("currency")]
    public string Currency { get; set; }

    [Column("tax_rate")]
    public double TaxRate { get; set; }

    [Column("language")]
    public string Language { get; set; }

    public int? business_id { get; set; }

    [Column("admin_password")] 
    public string AdminPassword { get; set; }
    }

}