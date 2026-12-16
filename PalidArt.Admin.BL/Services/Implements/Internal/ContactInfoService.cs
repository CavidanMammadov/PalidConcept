using Microsoft.EntityFrameworkCore;
using PalidArt.Admin.BL.Common.Wrappers;
using PalidArt.Admin.BL.DTOs.ContactInfoGet;
using PalidArt.Admin.BL.Exceptions.Common;
using PalidArt.Admin.BL.Services.Abstracts.Internal;
using PalidArt.Admin.Core.Entities;
using PalidArt.Admin.DAL.Context;

namespace PalidArt.Admin.BL.Services.Implements.Internal;
public class ContactInfoService : IContactInfoService
{
    private readonly PalidArtDbContext _context;
    private readonly DbSet<ContactInfo> _contactInfos;

    public ContactInfoService(PalidArtDbContext context)
    {
        _context = context;
        _contactInfos = _context.Set<ContactInfo>();
    }

    public async Task<Response<ContactInfoGetDTO>> GetContactInfoAsync()
    {
        var contactInfo = await _contactInfos.AsNoTracking().FirstOrDefaultAsync();
        if (contactInfo is null)
            throw new NotFoundException("Əlaqə məlumatları tapılmadı.");

        var contactInfoGetDTO = new ContactInfoGetDTO
        {
            Id = contactInfo.Id,
            Email = contactInfo.Email,
            PhoneNumber = contactInfo.PhoneNumbers,
            Address = contactInfo.Address,
            FacebookLink = contactInfo.FacebookLink,
            InstagramLink = contactInfo.InstagramLink,
            LinkedInLink = contactInfo.LinkedInLink,
            YoutubeLink = contactInfo.YoutubeLink
        };

        return Response<ContactInfoGetDTO>.GetSuccessResponse(contactInfoGetDTO, "Əlaqə məlumatları uğurla əldə edildi.");
    }

    public async Task<Response<ContactInfoGetDTO>> UpdateContactInfoAsync(ContactInfoPutDTO contactInfoUpdateDTO)
    {
        var contactInfo = await _contactInfos.FirstOrDefaultAsync();
        // İlk dəfə yadda saxlayanda qeyd yaradılır
        if (contactInfo is null)
        {
            contactInfo = new ContactInfo { Id = Guid.NewGuid() };
            _contactInfos.Add(contactInfo);
        }
        contactInfo.Email = contactInfoUpdateDTO.Email;
        contactInfo.PhoneNumbers = contactInfoUpdateDTO.PhoneNumber;
        contactInfo.Address = contactInfoUpdateDTO.Address;
        contactInfo.FacebookLink = contactInfoUpdateDTO.FacebookLink;
        contactInfo.InstagramLink = contactInfoUpdateDTO.InstagramLink;
        contactInfo.LinkedInLink = contactInfoUpdateDTO.LinkedInLink;
        contactInfo.YoutubeLink = contactInfoUpdateDTO.YoutubeLink;
        await _context.SaveChangesAsync();
        var updatedContactInfoGetDTO = new ContactInfoGetDTO
        {
            Id = contactInfo.Id,
            Email = contactInfo.Email,
            PhoneNumber = contactInfo.PhoneNumbers,
            Address = contactInfo.Address,
            FacebookLink = contactInfo.FacebookLink,
            InstagramLink = contactInfo.InstagramLink,
            LinkedInLink = contactInfo.LinkedInLink,
            YoutubeLink = contactInfo.YoutubeLink
        };
        return Response<ContactInfoGetDTO>.GetSuccessResponse(updatedContactInfoGetDTO, "Əlaqə məlumatları uğurla yeniləndi.");
    }
}

