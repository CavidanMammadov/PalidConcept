using Microsoft.AspNetCore.Http.HttpResults;
using PalidArt.Admin.BL.Common.Wrappers;
using PalidArt.Admin.BL.DTOs.Contact;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.Admin.BL.Services.Abstracts.Internal;
public interface IContactService
{
    Task<Response<PagedResponse<ContactGetDto>>> GetAllAsync(
        int page = 1,
        int size = 10,
        CancellationToken cancellationToken = default);
    Task<Response<ContactGetDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Response<NoContent>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}