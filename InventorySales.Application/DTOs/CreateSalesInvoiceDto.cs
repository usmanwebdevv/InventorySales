using System;
using System.Collections.Generic;

namespace InventorySales.Application.DTOs;

public class CreateSalesInvoiceDto
{
    public string CustomerName { get; set; } = string.Empty;
    public string PaymentType { get; set; } = "Cash";
    public List<CreateSalesInvoiceItemDto> Items { get; set; } = new();
}

public class CreateSalesInvoiceItemDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}