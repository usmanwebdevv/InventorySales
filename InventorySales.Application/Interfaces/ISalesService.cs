using InventorySales.Application.DTOs;

namespace InventorySales.Application.Interfaces;

public interface ISalesService
{
    Task<SalesInvoiceDto> CreateInvoiceAsync(CreateSalesInvoiceDto dto);
}