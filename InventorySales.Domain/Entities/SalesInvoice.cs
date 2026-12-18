namespace InventorySales.Domain.Entities;

public class SalesInvoice
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }
    public string PaymentType { get; set; } = "Cash"; // Cash, Credit, Card
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property — ek invoice mein kai items
    public List<SalesInvoiceItem> Items { get; set; } = new();
}