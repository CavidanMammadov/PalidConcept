using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PalidArt.Admin.Core.Entities;

namespace PalidArt.Admin.DAL.Configurations;

// OrderHistories cədvəli PalidArt-back tərəfindən yaradılır (eyni DB)
public class OrderHistoryConfiguration : IEntityTypeConfiguration<OrderHistory>
{
    public void Configure(EntityTypeBuilder<OrderHistory> builder)
    {
        builder.ToTable("OrderHistories");
        builder.HasKey(oh => oh.Id);

        builder.Property(oh => oh.Amount).HasColumnType("decimal(18,2)");
    }
}
