using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PalidArt.Admin.DAL.Context;

public class PalidArtDbContextFactory : IDesignTimeDbContextFactory<PalidArtDbContext>
{
    public PalidArtDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<PalidArtDbContext>()
            .UseSqlServer("Server=.\\SQLEXPRESS;Database=PalidArtTestDB;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True")
            .Options;

        return new PalidArtDbContext(options);
    }
}
