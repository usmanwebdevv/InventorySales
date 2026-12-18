namespace InventorySales.Domain.Entities;

public class SalesInvoiceItem
{
    public int Id { get; set; }
    public int SalesInvoiceId { get; set; }  // Foreign key
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }

    // Navigation properties
    public SalesInvoice SalesInvoice { get; set; } = null!;
    public Product Product { get; set; } = null!;
}