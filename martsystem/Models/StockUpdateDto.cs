using System;

namespace martsystem.Models
{
public class StockUpdateDto
{
    public int Id { get; set; }
    public int Stock { get; set; }
    public int MinStock { get; set; }
    public int Status { get; set; }
}
}