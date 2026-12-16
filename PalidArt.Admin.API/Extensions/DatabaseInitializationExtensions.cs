using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using PalidArt.Admin.BL.Services.Abstracts.External;
using PalidArt.Admin.Core.Entities.Identity;
using PalidArt.Admin.DAL.Context;

namespace PalidArt.Admin.API.Extensions;

public static class DatabaseInitializationExtensions
{
    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var context = scope.ServiceProvider.GetRequiredService<PalidArtDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IHasher>();

        await context.Database.MigrateAsync();
        await EnsureCustomerTablesAsync(context);

        var initialAdmin = configuration.GetSection("InitialAdmin");
        var email = initialAdmin["Email"];
        var password = initialAdmin["Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return;

        var normalizedEmail = email.Trim().ToLowerInvariant();
        var adminExists = await context.AdminUsers.AnyAsync(user => user.Email == normalizedEmail);

        if (adminExists)
            return;

        context.AdminUsers.Add(new AdminUser
        {
            Name = initialAdmin["Name"] ?? "System",
            Surname = initialAdmin["Surname"] ?? "Administrator",
            Email = normalizedEmail,
            PasswordHash = hasher.Hash(password),
            PhoneNumber = initialAdmin["PhoneNumber"] ?? string.Empty
        });

        await context.SaveChangesAsync();
    }

    // Müştəri API-si eyni bazadan istifadə edir: onun səbət/istifadəçi cədvəlləri burada tamamlanır
    private static async Task EnsureCustomerTablesAsync(PalidArtDbContext context)
    {
        await using var stream = typeof(PalidArtDbContext).Assembly.GetManifestResourceStream("EnsureCustomerTables.sql")
            ?? throw new InvalidOperationException("EnsureCustomerTables.sql tapılmadı.");
        using var reader = new StreamReader(stream);
        var script = await reader.ReadToEndAsync();

        foreach (var batch in Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline))
        {
            if (!string.IsNullOrWhiteSpace(batch))
                await context.Database.ExecuteSqlRawAsync(batch);
        }
    }
}
