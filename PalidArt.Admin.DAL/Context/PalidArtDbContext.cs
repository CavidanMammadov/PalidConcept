using Microsoft.EntityFrameworkCore;
using PalidArt.Admin.Core.Entities;
using PalidArt.Admin.Core.Entities.Common;
using PalidArt.Admin.Core.Entities.Identity;

namespace PalidArt.Admin.DAL.Context
{
    public class PalidArtDbContext :DbContext
    {
        public PalidArtDbContext(DbContextOptions<PalidArtDbContext> options) : base(options) { }
        public DbSet<Test> Tests { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<RoomImage> RoomImages { get; set; }
        public DbSet<RoomHotspot> RoomHotspots { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<TeamMember> TeamMembers { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<ProductTranslation> ProductTranslations => Set<ProductTranslation>();
        public DbSet<AdminUser> AdminUsers { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<ContactInfo> ContactInfos { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<OrderHistory> OrderHistories { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<CategoryTranslation> CategoryTranslations => Set<CategoryTranslation>();   
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PalidArtDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
        
    }
}
