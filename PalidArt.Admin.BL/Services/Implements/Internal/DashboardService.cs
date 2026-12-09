using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PalidArt.Admin.Application.DTOs.Dashboard;
using PalidArt.Admin.Core.Entities;
using PalidArt.Admin.Core.Enums;
using PalidArt.Admin.DAL.Context;

namespace PalidArt.Admin.Application.Services;

public class DashboardService : IDashboardService
{
    private static readonly string[] SupportedLanguages = { "az", "en", "ru" };
    private const int RecentCount = 5;
    private const int ChartMonths = 6;

    // Biznes Bakı vaxtı ilə işləyir (UTC+4, yay vaxtı yoxdur). DB-də tarixlər UTC saxlanılır.
    private static readonly TimeSpan BakuOffset = TimeSpan.FromHours(4);

    // Satış sayılan sifarişlər — yalnız pulu ödənmiş olanlar (statusları burada bir yerdən idarə edin).
    // Pending (ödənilməyib) və Cancelled (ləğv) gəlirə daxil EDİLMİR.
    private static readonly Expression<Func<Order, bool>> SoldOrderFilter = o =>
        !o.IsDeleted &&
        (o.Status == OrderStatuses.Paid ||
         o.Status == OrderStatuses.Confirmed ||
         o.Status == OrderStatuses.Delivered);

    private static readonly Expression<Func<OrderItem, bool>> SoldItemFilter = i =>
        !i.IsDeleted &&
        !i.Order.IsDeleted &&
        (i.Order.Status == OrderStatuses.Paid ||
         i.Order.Status == OrderStatuses.Confirmed ||
         i.Order.Status == OrderStatuses.Delivered);

    private readonly PalidArtDbContext _context;

    public DashboardService(PalidArtDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        // DbContext thread-safe deyil, ona görə ardıcıl çağırılır
        return new DashboardDto
        {
            Counts = await GetCountsAsync(cancellationToken),
            Sales = await GetSalesAsync(cancellationToken),
            Testimonials = await GetTestimonialStatsAsync(cancellationToken),
            ContentHealth = await GetContentHealthAsync(cancellationToken),
            ProductsPerCategory = await GetProductsPerCategoryAsync(cancellationToken),
            ContactsLastSixMonths = await GetContactsLastSixMonthsAsync(cancellationToken),
            RecentContacts = await GetRecentContactsAsync(cancellationToken),
            RecentProducts = await GetRecentProductsAsync(cancellationToken),
            RecentBlogs = await GetRecentBlogsAsync(cancellationToken)
        };
    }

    private static DateTime BakuNow() => DateTime.UtcNow + BakuOffset;

    // Bakı vaxtı ilə ayın başlanğıcı, UTC-yə çevrilmiş (DB sorğuları üçün)
    private static DateTime BakuMonthStartUtc(DateTime bakuDate) =>
        DateTime.SpecifyKind(new DateTime(bakuDate.Year, bakuDate.Month, 1) - BakuOffset, DateTimeKind.Utc);

    // DB-dən gələn UTC tarixi Bakı vaxtına çevirir (ay üzrə qruplaşdırma üçün)
    private static DateTime ToBaku(DateTime utc) => utc + BakuOffset;

    // DB-dən Kind=Unspecified gəlir; UTC kimi işarələyirik ki, JSON-da "Z" ilə getsin və brauzer düzgün göstərsin
    private static DateTime AsUtc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);

    private async Task<DashboardCountsDto> GetCountsAsync(CancellationToken ct)
    {
        var monthStart = BakuMonthStartUtc(BakuNow());

        return new DashboardCountsDto
        {
            Products = await _context.Set<Product>().AsNoTracking().CountAsync(x => !x.IsDeleted, ct),
            Categories = await _context.Set<Category>().AsNoTracking().CountAsync(x => !x.IsDeleted, ct),
            Blogs = await _context.Set<Blog>().AsNoTracking().CountAsync(x => !x.IsDeleted, ct),
            Sliders = await _context.Set<Slider>().AsNoTracking().CountAsync(x => !x.IsDeleted, ct),
            Testimonials = await _context.Set<Testimonial>().AsNoTracking().CountAsync(x => !x.IsDeleted, ct),
            Contacts = await _context.Set<Contact>().AsNoTracking().CountAsync(x => !x.IsDeleted, ct),
            ContactsThisMonth = await _context.Set<Contact>().AsNoTracking()
                .CountAsync(x => !x.IsDeleted && x.CreatedAt >= monthStart, ct),
            ActiveAdmins = await _context.Set<Core.Entities.Identity.AdminUser>().AsNoTracking()
                .CountAsync(x => x.IsActive, ct)
        };
    }

    private async Task<DashboardRatingDto> GetTestimonialStatsAsync(CancellationToken ct)
    {
        var groups = await _context.Set<Testimonial>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .GroupBy(x => x.Rating)
            .Select(g => new { Rating = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var distribution = Enumerable.Range(1, 5)
            .ToDictionary(r => r, r => groups.FirstOrDefault(g => g.Rating == r)?.Count ?? 0);

        var total = groups.Sum(g => g.Count);
        var average = total == 0
            ? 0
            : Math.Round(groups.Sum(g => (double)g.Rating * g.Count) / total, 2);

        return new DashboardRatingDto
        {
            AverageRating = average,
            Distribution = distribution
        };
    }

    private async Task<DashboardContentHealthDto> GetContentHealthAsync(CancellationToken ct)
    {
        var products = _context.Set<Product>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        var withoutImage = await products.CountAsync(
            p => string.IsNullOrEmpty(p.ImageUrl) && !p.Images.Any(i => !i.IsDeleted), ct);

        var withoutTranslation = await products.CountAsync(p => !p.Translations.Any(), ct);

        var emptyCategories = await _context.Set<Category>()
            .AsNoTracking()
            .CountAsync(c => !c.IsDeleted && !c.Products.Any(p => !p.IsDeleted), ct);

        var coverage = new Dictionary<string, int>();
        foreach (var lang in SupportedLanguages)
        {
            coverage[lang] = await products.CountAsync(
                p => p.Translations.Any(t => t.LanguageCode == lang), ct);
        }

        return new DashboardContentHealthDto
        {
            ProductsWithoutImage = withoutImage,
            ProductsWithoutTranslation = withoutTranslation,
            EmptyCategories = emptyCategories,
            TranslationCoverage = coverage
        };
    }

    private async Task<List<CategoryProductCountDto>> GetProductsPerCategoryAsync(CancellationToken ct)
    {
        return await _context.Set<Category>()
            .AsNoTracking()
            .Where(c => !c.IsDeleted)
            .Select(c => new CategoryProductCountDto
            {
                CategoryId = c.Id,
                CategoryName = c.Name,
                ProductCount = c.Products.Count(p => !p.IsDeleted)
            })
            .OrderByDescending(x => x.ProductCount)
            .ToListAsync(ct);
    }

    private async Task<List<MonthlyCountDto>> GetContactsLastSixMonthsAsync(CancellationToken ct)
    {
        var bakuNow = BakuNow();
        var firstMonthBaku = new DateTime(bakuNow.Year, bakuNow.Month, 1).AddMonths(-(ChartMonths - 1));
        var firstMonthUtc = BakuMonthStartUtc(firstMonthBaku);

        var dates = (await _context.Set<Contact>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CreatedAt >= firstMonthUtc)
            .Select(x => x.CreatedAt)
            .ToListAsync(ct))
            .Select(ToBaku)
            .ToList();

        return Enumerable.Range(0, ChartMonths)
            .Select(i =>
            {
                var month = firstMonthBaku.AddMonths(i);
                return new MonthlyCountDto
                {
                    Year = month.Year,
                    Month = month.Month,
                    Label = $"{month.Year}-{month.Month:D2}",
                    Count = dates.Count(d => d.Year == month.Year && d.Month == month.Month)
                };
            })
            .ToList();
    }

    private async Task<List<RecentContactDto>> GetRecentContactsAsync(CancellationToken ct)
    {
        return await _context.Set<Contact>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Take(RecentCount)
            .Select(x => new RecentContactDto
            {
                Id = x.Id,
                FullName = x.FirstName + " " + x.LastName,
                Email = x.Email,
                Phone = x.Phone,
                Message = x.Message,
                CreatedAt = AsUtc(x.CreatedAt)
            })
            .ToListAsync(ct);
    }

    private async Task<List<RecentProductDto>> GetRecentProductsAsync(CancellationToken ct)
    {
        return await _context.Set<Product>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Take(RecentCount)
            .Select(x => new RecentProductDto
            {
                Id = x.Id,
                Name = x.Name,
                Price = x.Price,
                DiscountedPrice = x.DiscountedPrice,
                DisplayPrice = x.DiscountedPrice ?? x.Price,
                ImageUrl = x.ImageUrl,
                CategoryName = x.Category.Name,
                CreatedAt = AsUtc(x.CreatedAt)
            })
            .ToListAsync(ct);
    }

    private async Task<List<RecentBlogDto>> GetRecentBlogsAsync(CancellationToken ct)
    {
        return await _context.Set<Blog>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Take(RecentCount)
            .Select(x => new RecentBlogDto
            {
                Id = x.Id,
                Title = x.Title,
                ImageUrl = x.ImageUrl,
                CreatedAt = AsUtc(x.CreatedAt)
            })
            .ToListAsync(ct);
    }

    private async Task<DashboardSalesDto> GetSalesAsync(CancellationToken ct)
    {
        // Bütün sərhədlər Bakı vaxtı ilə hesablanır, sorğu üçün UTC-yə çevrilir
        var bakuNow = BakuNow();
        var today = DateTime.SpecifyKind(bakuNow.Date - BakuOffset, DateTimeKind.Utc);
        var thisMonthBaku = new DateTime(bakuNow.Year, bakuNow.Month, 1);
        var thisMonthStart = BakuMonthStartUtc(thisMonthBaku);
        var lastMonthStart = BakuMonthStartUtc(thisMonthBaku.AddMonths(-1));
        var sixMonthsBaku = thisMonthBaku.AddMonths(-(ChartMonths - 1));
        var sixMonthsStart = BakuMonthStartUtc(sixMonthsBaku);

        var soldOrders = _context.Set<Order>().AsNoTracking().Where(SoldOrderFilter);

        // Məhsul/kateqoriya sonradan silinsə də (soft delete + global query filter) satış statistikasından itməməlidir
        var soldItems = _context.Set<OrderItem>().AsNoTracking().IgnoreQueryFilters().Where(SoldItemFilter);

        var totalRevenue = await soldOrders.SumAsync(o => (decimal?)o.TotalAmount, ct) ?? 0;
        var totalOrders = await soldOrders.CountAsync(ct);
        var totalDeliveryFees = await soldOrders.SumAsync(o => (decimal?)o.DeliveryFee, ct) ?? 0;

        var revenueToday = await soldOrders
            .Where(o => o.CreatedAt >= today)
            .SumAsync(o => (decimal?)o.TotalAmount, ct) ?? 0;

        var revenueThisMonth = await soldOrders
            .Where(o => o.CreatedAt >= thisMonthStart)
            .SumAsync(o => (decimal?)o.TotalAmount, ct) ?? 0;

        var revenueLastMonth = await soldOrders
            .Where(o => o.CreatedAt >= lastMonthStart && o.CreatedAt < thisMonthStart)
            .SumAsync(o => (decimal?)o.TotalAmount, ct) ?? 0;

        var ordersThisMonth = await soldOrders.CountAsync(o => o.CreatedAt >= thisMonthStart, ct);

        decimal? growth = revenueLastMonth == 0
            ? null
            : Math.Round((revenueThisMonth - revenueLastMonth) / revenueLastMonth * 100, 2);

        var statusGroups = await _context.Set<Order>()
            .AsNoTracking()
            .Where(o => !o.IsDeleted)
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var ordersByStatus = Enum.GetValues<OrderStatuses>()
            .ToDictionary(s => s.ToString(), s => statusGroups.FirstOrDefault(g => g.Status == s)?.Count ?? 0);

        var paymentGroups = await _context.Set<OrderHistory>()
            .AsNoTracking()
            .Where(h => !h.IsDeleted)
            .GroupBy(h => h.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var paymentsByStatus = paymentGroups
            .GroupBy(g => string.IsNullOrWhiteSpace(g.Status) ? "Unknown" : g.Status)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Count));

        var monthlyRaw = (await soldOrders
            .Where(o => o.CreatedAt >= sixMonthsStart)
            .Select(o => new { o.CreatedAt, o.TotalAmount })
            .ToListAsync(ct))
            .Select(x => new { CreatedAt = ToBaku(x.CreatedAt), x.TotalAmount })
            .ToList();

        var monthly = Enumerable.Range(0, ChartMonths)
            .Select(i =>
            {
                var m = sixMonthsBaku.AddMonths(i);
                var inMonth = monthlyRaw
                    .Where(x => x.CreatedAt.Year == m.Year && x.CreatedAt.Month == m.Month)
                    .ToList();

                return new MonthlyRevenueDto
                {
                    Year = m.Year,
                    Month = m.Month,
                    Label = $"{m.Year}-{m.Month:D2}",
                    Revenue = inMonth.Sum(x => x.TotalAmount),
                    OrderCount = inMonth.Count
                };
            })
            .ToList();

        var topProducts = await soldItems
            .GroupBy(i => new { i.ProductId, i.Product.Name, i.Product.ImageUrl })
            .Select(g => new TopProductDto
            {
                ProductId = g.Key.ProductId,
                Name = g.Key.Name,
                ImageUrl = g.Key.ImageUrl,
                QuantitySold = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.UnitPrice * x.Quantity)
            })
            .OrderByDescending(x => x.QuantitySold)
            .Take(RecentCount)
            .ToListAsync(ct);

        var salesPerCategory = await soldItems
            .GroupBy(i => i.Product.Category.Name ?? "—")
            .Select(g => new CategorySalesDto
            {
                CategoryName = g.Key,
                QuantitySold = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.UnitPrice * x.Quantity)
            })
            .OrderByDescending(x => x.Revenue)
            .ToListAsync(ct);

        var recentOrdersRaw = await _context.Set<Order>()
            .AsNoTracking()
            .Where(o => !o.IsDeleted)
            .OrderByDescending(o => o.CreatedAt)
            .Take(RecentCount)
            .Select(o => new { o.Id, o.CustomerName, o.CustomerPhone, o.TotalAmount, o.Status, o.CreatedAt })
            .ToListAsync(ct);

        var recentOrders = recentOrdersRaw
            .Select(o => new RecentOrderDto
            {
                Id = o.Id,
                CustomerName = o.CustomerName,
                CustomerPhone = o.CustomerPhone,
                TotalAmount = o.TotalAmount,
                Status = o.Status.ToString(),
                CreatedAt = AsUtc(o.CreatedAt)
            })
            .ToList();

        return new DashboardSalesDto
        {
            TotalRevenue = totalRevenue,
            RevenueToday = revenueToday,
            RevenueThisMonth = revenueThisMonth,
            RevenueLastMonth = revenueLastMonth,
            MonthlyGrowthPercent = growth,
            TotalSoldOrders = totalOrders,
            OrdersThisMonth = ordersThisMonth,
            AverageOrderValue = totalOrders == 0 ? 0 : Math.Round(totalRevenue / totalOrders, 2),
            TotalDeliveryFees = totalDeliveryFees,
            OrdersByStatus = ordersByStatus,
            PaymentsByStatus = paymentsByStatus,
            RevenueLastSixMonths = monthly,
            TopProducts = topProducts,
            SalesPerCategory = salesPerCategory,
            RecentOrders = recentOrders
        };
    }
}
