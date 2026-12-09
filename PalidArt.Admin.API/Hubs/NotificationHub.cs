using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace PalidArt.Admin.API.Hubs;

/// <summary>
/// Admin panel bu hub-a qoşulur. Server -> client event-ləri:
///   "NewOrder"  { orderId, orderNumber, customerName, totalAmount, emailSent, smmEmail, error, sentAt }
/// </summary>
[Authorize]
public class NotificationHub : Hub
{
}
