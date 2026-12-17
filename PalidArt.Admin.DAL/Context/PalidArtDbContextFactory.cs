using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PalidArt.Admin.DAL.Context;

public class PalidArtDbContextFactory : IDesignTimeDbContextFactory<PalidArtDbContext>
{
    public PalidArtDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<PalidArtDbContext>()
            .UseSqlServer("Server=db88635.public.databaseasp.net; Database=db88635; User Id=db88635; Password=sC!3?q5Z7Kw@; Encrypt=True; TrustServerCertificate=True; MultipleActiveResultSets=True;")
            .Options;

        return new PalidArtDbContext(options);
    }
}
