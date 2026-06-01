public class Invoice
{
    public int Id { get; set; }
    public string InvoiceNo { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }
    public decimal Cash { get; set; }
    public decimal ChangeAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public int business_id { get; set; }
    public List<InvoiceDetail> InvoiceDetails { get; set; }
}