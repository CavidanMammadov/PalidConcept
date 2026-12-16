using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PalidArt.Admin.Core.Entities;
using PalidArt.Admin.Core.Enums;
using PalidArt.Admin.DAL.Context;

namespace PalidArt.Admin.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController(PalidArtDbContext context) : ControllerBase
{
    public record UpdateStatusRequest(OrderStatuses Status);

    // GET api/orders?status=Pending&page=1&pageSize=20
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] OrderStatuses? status = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = context.Orders.AsNoTracking().Where(o => !o.IsDeleted);
        if (status.HasValue) query = query.Where(o => o.Status == status.Value);

        var total = await query.CountAsync(ct);
        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(o => new
            {
                o.Id, o.CustomerName, o.CustomerPhone, o.TotalAmount, o.Status, o.CreatedAt,
                ItemCount = o.Items.Where(i => !i.IsDeleted).Sum(i => i.Quantity)
            })
            .ToListAsync(ct);

        var items = orders.Select(o => new
        {
            o.Id,
            OrderNumber = Number(o.Id),
            o.CustomerName,
            o.CustomerPhone,
            o.TotalAmount,
            o.Status,
            o.ItemCount,
            CreatedAt = DateTime.SpecifyKind(o.CreatedAt, DateTimeKind.Utc)
        });

        return Ok(new { items, total, page, pageSize });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        // Sonradan silinmiş məhsul da köhnə sifarişdə görünməlidir
        var order = await context.Orders.AsNoTracking()
            .IgnoreQueryFilters()
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted, ct);

        return order is null ? NotFound() : Ok(ToDetail(order));
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusRequest request, CancellationToken ct)
    {
        if (!Enum.IsDefined(request.Status))
            return BadRequest(new { message = "Status düzgün deyil." });

        var order = await context.Orders.FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted, ct);
        if (order is null) return NotFound();

        order.Status = request.Status;
        await context.SaveChangesAsync(ct);

        return Ok(new { order.Id, order.Status });
    }

    private static string Number(Guid id) => id.ToString("N")[..8].ToUpperInvariant();

    private static object ToDetail(Order o) => new
    {
        o.Id,
        OrderNumber = Number(o.Id),
        o.CustomerName,
        o.CustomerPhone,
        o.CustomerNotes,
        o.TotalAmount,
        o.Status,
        CreatedAt = DateTime.SpecifyKind(o.CreatedAt, DateTimeKind.Utc),
        Items = o.Items.Where(i => !i.IsDeleted).Select(i => new
        {
            i.ProductId,
            Name = i.Product?.Name,
            ImageUrl = i.Product?.ImageUrl,
            i.Quantity,
            i.UnitPrice,
            Total = i.UnitPrice * i.Quantity,
            Notes = i.AdditionalNotes
        })
    };
}
