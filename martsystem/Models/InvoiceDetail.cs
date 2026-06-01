public class InvoiceDetail
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public Invoice Invoice { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal Price { get; set; }
    public int Qty { get; set; }
    public decimal Total { get; set; }
    public int business_id { get; set; }

    
}