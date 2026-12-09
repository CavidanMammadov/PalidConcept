using PalidArt.Admin.Core.Entities.Common;

namespace PalidArt.Admin.Core.Entities;

public class OrderHistory : AuditableEntity
{
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public long PaymentOrderId { get; set; } // Kapital Bank order ID (rəqəm) — PalidArt-back ilə eyni olmalıdır
    public string PaymentPassword { get; set; } = null!;
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Pending";
    public bool IsFinished { get; set; } = false;
}