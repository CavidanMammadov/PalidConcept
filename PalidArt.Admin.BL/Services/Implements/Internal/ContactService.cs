using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using PalidArt.Admin.BL.Common.Wrappers;
using PalidArt.Admin.BL.DTOs.Contact;
using PalidArt.Admin.BL.Exceptions.Common;
using PalidArt.Admin.BL.Services.Abstracts.Internal;
using PalidArt.Admin.DAL.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.Admin.BL.Services.Implements.Internal;
public class ContactService : IContactService
{
    private readonly PalidArtDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public ContactService(PalidArtDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    #region GetAll
    public async Task<Response<PagedResponse<ContactGetDto>>> GetAllAsync(
    int page = 1,
    int size = 10,
    CancellationToken cancellationToken = default)
    {
        page = Math.Max(page, 1);
        size = Math.Clamp(size, 1, 100);

        var query = _context.Contacts
            .AsNoTracking()
            .Where(c => !c.IsDeleted);

        var totalItems = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling((double)totalItems / size);

        var contacts = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(c => new ContactGetDto
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                Phone = c.Phone,
                Message = c.Message,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var pagedResponse = new PagedResponse<ContactGetDto>
        {
            Items = contacts,
            Meta = new PaginationMeta
            {
                Page = page,
                PageSize = size,
                TotalItems = totalItems,
                TotalPages = totalPages
            }
        };

        return Response<PagedResponse<ContactGetDto>>.GetSuccessResponse(pagedResponse, "Müraciətlər siyahısı uğurla gətirildi.");
    }
    #endregion

    #region GetById
    public async Task<Response<ContactGetDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var contact = await _context.Contacts
            .AsNoTracking()
            .Where(c => c.Id == id && !c.IsDeleted)
            .Select(c => new ContactGetDto
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                Phone = c.Phone,
                Message = c.Message,
                CreatedAt = c.CreatedAt
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"'{id}' ID-li müraciət tapılmadı və ya artıq silinib.");

        return Response<ContactGetDto>.GetSuccessResponse(contact, "Müraciət məlumatları uğurla gətirildi.");
    }
    #endregion

    #region Delete
    public async Task<Response<NoContent>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var currentUserId = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");

        var contact = await _context.Contacts
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, cancellationToken)
            ?? throw new NotFoundException($"'{id}' ID-li müraciət tapılmadı və ya artıq silinib.");

        contact.IsDeleted = true;

        _context.Contacts.Update(contact);
        await _context.SaveChangesAsync(cancellationToken);

        return Response<NoContent>.GetSuccessResponse(default, "Müraciət uğurla silindi.");
    }
    #endregion
}