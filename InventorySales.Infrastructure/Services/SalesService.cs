using System.Linq;
using InventorySales.Application.DTOs;
using InventorySales.Application.Interfaces;
using InventorySales.Domain.Entities;
using InventorySales.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.Infrastructure.Services;

public class SalesService : ISalesService
{
    private readonly AppDbContext _context;

    public SalesService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SalesInvoiceDto> CreateInvoiceAsync(CreateSalesInvoiceDto dto)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var productIds = dto.Items.Select(i => i.ProductId).Distinct().ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync();

            var invoiceItems = new List<SalesInvoiceItem>();
            decimal totalAmount = 0;

            foreach (var itemDto in dto.Items)
            {
                var product = products.FirstOrDefault(p => p.Id == itemDto.ProductId);

                if (product == null)
                    throw new InvalidOperationException($"Product with ID {itemDto.ProductId} not found.");

                if (product.StockQuantity < itemDto.Quantity)
                    throw new InvalidOperationException(
                        $"Insufficient stock for '{product.Name}'. Available: {product.StockQuantity}, Requested: {itemDto.Quantity}.");

                var lineTotal = product.SalePrice * itemDto.Quantity;

                invoiceItems.Add(new SalesInvoiceItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = itemDto.Quantity,
                    UnitPrice = product.SalePrice,
                    LineTotal = lineTotal
                });

                totalAmount += lineTotal;
                product.StockQuantity -= itemDto.Quantity;
            }

            var invoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}";

            var invoice = new SalesInvoice
            {
                InvoiceNumber = invoiceNumber,
                CustomerName = dto.CustomerName,
                PaymentType = dto.PaymentType,
                TotalAmount = totalAmount,
                Items = invoiceItems
            };

            _context.SalesInvoices.Add(invoice);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return new SalesInvoiceDto
            {
                Id = invoice.Id,
                InvoiceNumber = invoice.InvoiceNumber,
                CustomerName = invoice.CustomerName,
                InvoiceDate = invoice.InvoiceDate,
                TotalAmount = invoice.TotalAmount,
                PaymentType = invoice.PaymentType,
                Items = invoice.Items.Select(i => new SalesInvoiceItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    LineTotal = i.LineTotal
                }).ToList()
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}