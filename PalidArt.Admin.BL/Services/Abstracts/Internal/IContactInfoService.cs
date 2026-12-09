using PalidArt.Admin.BL.Common.Wrappers;
using PalidArt.Admin.BL.DTOs.ContactInfoGet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.Admin.BL.Services.Abstracts.Internal;
public interface IContactInfoService
{
    Task<Response<ContactInfoGetDTO>> GetContactInfoAsync();
    Task<Response<ContactInfoGetDTO>> UpdateContactInfoAsync(ContactInfoPutDTO contactInfoUpdateDTO);
}

