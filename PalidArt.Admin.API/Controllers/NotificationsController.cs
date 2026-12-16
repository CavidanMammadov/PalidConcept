using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using PalidArt.Admin.DAL.Context;

namespace PalidArt.Admin.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController(PalidArtDbContext context, IHubContext<PalidArt.Admin.API.Hubs.NotificationHub> hub) : ControllerBase
{
    // GET api/notifications?unreadOnly=false&page=1&pageSize=20
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] bool unreadOnly = false, [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = context.Notifications.AsNoTracking();
        if (unreadOnly) query = query.Where(n => !n.IsRead);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync(ct);

        // Sifariş detalları (müştəri, telefon, məhsullar) OrderId ilə əlavə olunur
        var orderIds = items.Where(n => n.OrderId != null).Select(n => n.OrderId!.Value).Distinct().ToList();
        var orders = await context.Orders.AsNoTracking()
            .Where(o => orderIds.Contains(o.Id))
            .Select(o => new
            {
                o.Id, o.CustomerName, o.CustomerPhone, o.CustomerNotes, o.TotalAmount,
                Lines = o.Items.Where(i => !i.IsDeleted).Select(i => new
                {
                    name = i.Product.Name,
                    notes = i.AdditionalNotes,
                    quantity = i.Quantity,
                    unitPrice = i.UnitPrice
                }).ToList()
            })
            .ToDictionaryAsync(o => o.Id, ct);

        var result = items.Select(n =>
        {
            var o = n.OrderId != null && orders.TryGetValue(n.OrderId.Value, out var found) ? found : null;
            return new
            {
                n.Id, n.Type, n.Title, n.Message, n.OrderId, n.EmailSent, n.Error, n.IsRead,
                CreatedAt = DateTime.SpecifyKind(n.CreatedAt, DateTimeKind.Utc), n.ReadAt,
                customerName = o?.CustomerName,
                customerPhone = o?.CustomerPhone,
                customerNotes = o?.CustomerNotes,
                totalAmount = o?.TotalAmount,
                items = o?.Lines
            };
        }).ToList();

        var unread = await context.Notifications.CountAsync(n => !n.IsRead, ct);
        return Ok(new { items = result, total, unreadCount = unread, page, pageSize });
    }

    // Diaqnostika: ödəniş etmədən test bildirişi göndərir. Swagger-dən çağırın.
    [HttpPost("test")]
    public async Task<IActionResult> Test(CancellationToken ct)
    {
        var id = Guid.NewGuid();
        string? dbError = null, hubError = null;
        try
        {
            context.Notifications.Add(new PalidArt.Admin.Core.Entities.Notification
            {
                Id = id, Type = "NewOrder", Title = "Test bildiriş",
                Message = "Bu test bildirişidir.", EmailSent = true, CreatedAt = DateTime.UtcNow
            });
            await context.SaveChangesAsync(ct);
        }
        catch (Exception ex) { dbError = ex.GetBaseException().Message; }

        try
        {
            await hub.Clients.All.SendAsync("NewOrder", new
            {
                id, type = "NewOrder", title = "Test bildiriş", message = "Bu test bildirişidir.",
                orderId = Guid.Empty, orderNumber = "TEST", customerName = "Test", totalAmount = 0,
                emailSent = true, smmEmail = (string?)null, error = (string?)null, sentAt = DateTime.UtcNow
            }, ct);
        }
        catch (Exception ex) { hubError = ex.GetBaseException().Message; }

        return Ok(new { savedToDb = dbError is null, dbError, pushed = hubError is null, hubError });
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> UnreadCount(CancellationToken ct)
        => Ok(new { count = await context.Notifications.CountAsync(n => !n.IsRead, ct) });

    [HttpPost("{id:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid id, CancellationToken ct)
    {
        var updated = await context.Notifications.Where(n => n.Id == id && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true)
                                      .SetProperty(n => n.ReadAt, (DateTime?)DateTime.UtcNow), ct);
        if (updated > 0 || await context.Notifications.AnyAsync(n => n.Id == id, ct)) return NoContent();
        return NotFound();
    }

    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllRead(CancellationToken ct)
    {
        await context.Notifications.Where(n => !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true)
                                      .SetProperty(n => n.ReadAt, (DateTime?)DateTime.UtcNow), ct);
        return NoContent();
    }
}
