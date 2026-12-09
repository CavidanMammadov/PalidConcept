namespace PalidArt.Admin.Application.DTOs.Dashboard;

public class DashboardDto
{
    public DashboardCountsDto Counts { get; set; } = new();
    public DashboardSalesDto Sales { get; set; } = new();
    public DashboardRatingDto Testimonials { get; set; } = new();
    public DashboardContentHealthDto ContentHealth { get; set; } = new();

    public List<CategoryProductCountDto> ProductsPerCategory { get; set; } = new();
    public List<MonthlyCountDto> ContactsLastSixMonths { get; set; } = new();

    public List<RecentContactDto> RecentContacts { get; set; } = new();
    public List<RecentProductDto> RecentProducts { get; set; } = new();
    public List<RecentBlogDto> RecentBlogs { get; set; } = new();
}

public class DashboardCountsDto
{
    public int Products { get; set; }
    public int Categories { get; set; }
    public int Blogs { get; set; }
    public int Sliders { get; set; }
    public int Testimonials { get; set; }
    public int Contacts { get; set; }
    public int ContactsThisMonth { get; set; }
    public int ActiveAdmins { get; set; }
}

public class DashboardRatingDto
{
    public double AverageRating { get; set; }
    // key: 1..5, value: say
    public Dictionary<int, int> Distribution { get; set; } = new();
}

public class DashboardContentHealthDto
{
    public int ProductsWithoutImage { get; set; }
    public int ProductsWithoutTranslation { get; set; }
    public int EmptyCategories { get; set; }
    // key: dil kodu (az, en, ru), value: tərcüməsi olan məhsul sayı
    public Dictionary<string, int> TranslationCoverage { get; set; } = new();
}

public class CategoryProductCountDto
{
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int ProductCount { get; set; }
}

public class MonthlyCountDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string Label { get; set; } = string.Empty; // 2026-10
    public int Count { get; set; }
}

public class RecentContactDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class RecentProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? DiscountedPrice { get; set; }
    public decimal DisplayPrice { get; set; }
    public string? ImageUrl { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class DashboardSalesDto
{
    public decimal TotalRevenue { get; set; }
    public decimal RevenueToday { get; set; }
    public decimal RevenueThisMonth { get; set; }
    public decimal RevenueLastMonth { get; set; }
    // Keçən ay 0 idisə null qayıdır
    public decimal? MonthlyGrowthPercent { get; set; }

    public int TotalSoldOrders { get; set; }
    public int OrdersThisMonth { get; set; }
    public decimal AverageOrderValue { get; set; }
    public decimal TotalDeliveryFees { get; set; }

    // key: OrderStatuses adı, value: sifariş sayı
    public Dictionary<string, int> OrdersByStatus { get; set; } = new();
    // key: OrderHistory.Status (Pending, Approved, ...), value: say
    public Dictionary<string, int> PaymentsByStatus { get; set; } = new();

    public List<MonthlyRevenueDto> RevenueLastSixMonths { get; set; } = new();
    public List<TopProductDto> TopProducts { get; set; } = new();
    public List<CategorySalesDto> SalesPerCategory { get; set; } = new();
    public List<RecentOrderDto> RecentOrders { get; set; } = new();
}

public class MonthlyRevenueDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string Label { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public int OrderCount { get; set; }
}

public class TopProductDto
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int QuantitySold { get; set; }
    public decimal Revenue { get; set; }
}

public class CategorySalesDto
{
    public string CategoryName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal Revenue { get; set; }
}

public class RecentOrderDto
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class RecentBlogDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}
