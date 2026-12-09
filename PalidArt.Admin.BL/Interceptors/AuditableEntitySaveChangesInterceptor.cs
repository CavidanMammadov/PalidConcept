using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using PalidArt.Admin.BL.Services.Abstracts.Internal;
using PalidArt.Admin.Core.Entities.Common;

namespace PalidArt.Admin.Core.Interceptors;

public sealed class AuditableEntitySaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUserService _currentUserService;

    public AuditableEntitySaveChangesInterceptor(ICurrentUserService currentUserService)
    {
        _currentUserService = currentUserService;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        UpdateAuditProperties(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        UpdateAuditProperties(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void UpdateAuditProperties(DbContext? context)
    {
        if (context == null) return;

        var entries = context.ChangeTracker.Entries<AuditableEntity>()
            .Where(e => e.State == EntityState.Added
                     || e.State == EntityState.Modified
                     || e.State == EntityState.Deleted)
            .ToList();

        var userId = _currentUserService?.UserId ?? "system";
        var now = DateTime.UtcNow; // DB-də bütün tarixlər UTC saxlanılır (dashboard Bakı vaxtına özü çevirir)

        foreach (var entry in entries)
        {
            var auditable = entry.Entity;

            switch (entry.State)
            {
                case EntityState.Added:
                    auditable.CreatedAt = now;
                    auditable.CreatedBy = userId;
                    break;

                case EntityState.Modified:
                    auditable.LastModifiedAt = now;
                    auditable.LastModifiedBy = userId;
                    break;

                case EntityState.Deleted:

                    var existingEntry = context.ChangeTracker.Entries<AuditableEntity>()
                        .FirstOrDefault(e => e.Entity.Id == entry.Entity.Id && e != entry);

                    if (existingEntry is not null)
                    {
                        context.Entry(existingEntry.Entity).State = EntityState.Detached;
                    }

                    auditable.IsDeleted = true;
                    auditable.DeletedAt = now;
                    auditable.DeletedBy = userId;
                    entry.State = EntityState.Modified;
                    break;
            }
        }
    }
}