using Microsoft.EntityFrameworkCore;
using PalidArt.Admin.Core.Entities;
using PalidArt.Admin.DAL.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.Admin.BL.SeedData
{
    public static class ContactInfoSeeder
    {
        public static async Task SeedAsync(PalidArtDbContext context)
        {
            bool exists = await context.Set<ContactInfo>().AnyAsync();

            if (exists)
                return;

            var contactInfo = new ContactInfo
            {
                Id = Guid.NewGuid(),
                PhoneNumbers = new List<string>
            {
                "050-894-77-00"
            },
                Email = "info@palidart.az",
                Address = "Bakı, Azərbaycan",
                InstagramLink = new List<string>(),
                FacebookLink = null,
                LinkedInLink = null,
                YoutubeLink = null
            };

            await context.Set<ContactInfo>().AddAsync(contactInfo);
            await context.SaveChangesAsync();
        }
    }

}
