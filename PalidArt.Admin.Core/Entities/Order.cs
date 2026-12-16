using PalidArt.Admin.Core.Entities.Common;
using PalidArt.Admin.Core.Enums;

namespace PalidArt.Admin.Core.Entities;

public class Order : AuditableEntity
{
    public string? UserId { get; set; }
    public string? GuestId { get; set; }
    public string CustomerName { get; set; }
    public string CustomerPhone { get; set; }
    public string?  CustomerNotes { get; set; }

    public decimal TotalAmount { get; set; }


    public OrderStatuses Status { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

}
