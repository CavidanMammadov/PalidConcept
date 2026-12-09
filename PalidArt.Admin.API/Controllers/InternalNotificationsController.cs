using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using PalidArt.Admin.API.Hubs;

namespace PalidArt.Admin.API.Controllers;

/// <summary>Yalnız müştəri API-si (server-to-server) üçün. Açar X-Internal-Key header-i ilə yoxlanılır.</summary>
[ApiController]
[Route("api/internal/notifications")]
[AllowAnonymous]
public class InternalNotificationsController(
    IHubContext<NotificationHub> hub,
    IConfiguration configuration) : ControllerBase
{
    public record OrderLine(string Name, int Quantity, decimal UnitPrice);

    public record NewOrderNotification(
        Guid Id, string? Type, string Title, string Message,
        Guid OrderId, string OrderNumber, string CustomerName, decimal TotalAmount,
        bool EmailSent, string? SmmEmail, string? Error, DateTime SentAt,
        string? CustomerPhone = null, string? RecipientPhone = null, List<OrderLine>? Items = null);

    [HttpPost("new-order")]
    public async Task<IActionResult> NewOrder([FromBody] NewOrderNotification model, CancellationToken ct)
    {
        var expected = configuration["InternalApi:Key"];
        var provided = Request.Headers["X-Internal-Key"].ToString();

        if (string.IsNullOrWhiteSpace(expected) || !FixedTimeEquals(expected, provided))
            return Unauthorized();

        await hub.Clients.All.SendAsync(model.Type == "OrderFailed" ? "OrderFailed" : "NewOrder", model, ct);
        return Ok();
    }

    private static bool FixedTimeEquals(string a, string b)
        => CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
}
