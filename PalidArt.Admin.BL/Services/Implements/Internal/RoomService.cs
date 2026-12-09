using Microsoft.EntityFrameworkCore;
using PalidArt.Admin.BL.DTOs.Room;
using PalidArt.Admin.BL.Exceptions.Common;
using PalidArt.Admin.BL.Services.Abstracts.External;
using PalidArt.Admin.BL.Services.Abstracts.Internal;
using PalidArt.Admin.Core.Entities;
using PalidArt.Admin.DAL.Context;

namespace PalidArt.Admin.BL.Services.Implements.Internal;

public class RoomService : IRoomService
{
    private const string ImageFolder = "Rooms";
    private readonly PalidArtDbContext _context;
    private readonly IFileService _fileService;
    private readonly ICurrentUserService _currentUserService;

    public RoomService(
        PalidArtDbContext context,
        IFileService fileService,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _fileService = fileService;
        _currentUserService = currentUserService;
    }

    public async Task<List<RoomGetAllDto>> GetAllAsync(bool isDeleted = false, bool? isActive = null)
    {
        var query = _context.Rooms
            .IgnoreQueryFilters()
            .Where(x => x.IsDeleted == isDeleted);

        if (isActive.HasValue)
            query = query.Where(x => x.IsActive == isActive.Value);

        return await query
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Name)
            .Select(x => new RoomGetAllDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                ImageUrl = x.ImageUrl,
                IsActive = x.IsActive,
                DisplayOrder = x.DisplayOrder
            })
            .ToListAsync();
    }

    public async Task<RoomGetByIdDto?> GetByIdAsync(Guid id)
    {
        return await _context.Rooms
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new RoomGetByIdDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                ImageUrl = x.ImageUrl,
                IsActive = x.IsActive,
                DisplayOrder = x.DisplayOrder,
                Images = x.Images
                    .OrderBy(image => image.DisplayOrder)
                    .Select(image => new RoomImageGetDto
                    {
                        Id = image.Id,
                        ImageUrl = image.ImageUrl,
                        DisplayOrder = image.DisplayOrder,
                        IsPrimary = image.IsPrimary
                    })
                    .ToList(),
                Hotspots = x.Hotspots
                    .OrderBy(hotspot => hotspot.Label)
                    .Select(hotspot => new RoomHotspotGetDto
                    {
                        Id = hotspot.Id,
                        ProductId = hotspot.ProductId,
                        ProductName = hotspot.Product.Name,
                        ProductPrice = hotspot.Product.Price,
                        ProductDiscountedPrice = hotspot.Product.DiscountedPrice,
                        ProductDisplayPrice = hotspot.Product.DiscountedPrice ?? hotspot.Product.Price,
                        ProductImageUrl = hotspot.Product.ImageUrl,
                        Label = hotspot.Label,
                        X = hotspot.X,
                        Y = hotspot.Y,
                        Description = hotspot.Description
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<Room> CreateAsync(RoomCreateDto dto)
    {
        EnsureAuthenticated();

        var imageUrl = await _fileService.SaveImageAsync(dto.Image, ImageFolder);
        var room = new Room
        {
            Name = dto.Name,
            Description = dto.Description,
            ImageUrl = imageUrl,
            IsActive = dto.IsActive,
            DisplayOrder = dto.DisplayOrder
        };

        await _context.Rooms.AddAsync(room);
        await _context.SaveChangesAsync();
        return room;
    }

    public async Task<Room> UpdateAsync(Guid id, RoomUpdateDto dto)
    {
        EnsureAuthenticated();

        var room = await FindRoomAsync(id);
        var oldImageUrl = room.ImageUrl;

        if (dto.Image is { Length: > 0 })
            room.ImageUrl = await _fileService.SaveImageAsync(dto.Image, ImageFolder);

        room.Name = dto.Name;
        room.Description = dto.Description;
        room.IsActive = dto.IsActive;
        room.DisplayOrder = dto.DisplayOrder;

        await _context.SaveChangesAsync();

        if (dto.Image is { Length: > 0 } && !string.IsNullOrWhiteSpace(oldImageUrl))
            await _fileService.DeleteImageAsync(oldImageUrl);

        return room;
    }

    public async Task DeleteAsync(Guid id)
    {
        EnsureAuthenticated();

        var room = await _context.Rooms
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new NotFoundException("Otaq tapılmadı.");

        var imageUrls = room.Images.Select(x => x.ImageUrl).ToList();
        if (!string.IsNullOrWhiteSpace(room.ImageUrl))
            imageUrls.Add(room.ImageUrl);

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();

        foreach (var imageUrl in imageUrls.Distinct())
            await _fileService.DeleteImageAsync(imageUrl);
    }

    public async Task<bool> ToggleVisibilityAsync(Guid id)
    {
        EnsureAuthenticated();

        var room = await FindRoomAsync(id);
        room.IsActive = !room.IsActive;
        await _context.SaveChangesAsync();
        return room.IsActive;
    }

    public async Task<RoomImage> AddImageAsync(Guid roomId, RoomImageCreateDto dto)
    {
        EnsureAuthenticated();
        await FindRoomAsync(roomId);

        if (dto.IsPrimary)
            await ClearPrimaryImageAsync(roomId);

        var image = new RoomImage
        {
            RoomId = roomId,
            ImageUrl = await _fileService.SaveImageAsync(dto.Image, ImageFolder),
            DisplayOrder = dto.DisplayOrder,
            IsPrimary = dto.IsPrimary
        };

        await _context.RoomImages.AddAsync(image);
        await _context.SaveChangesAsync();
        return image;
    }

    public async Task<RoomImage> UpdateImageAsync(Guid imageId, RoomImageUpdateDto dto)
    {
        EnsureAuthenticated();

        var image = await _context.RoomImages.FirstOrDefaultAsync(x => x.Id == imageId)
            ?? throw new NotFoundException("Otaq şəkli tapılmadı.");

        if (dto.IsPrimary)
            await ClearPrimaryImageAsync(image.RoomId, image.Id);

        image.DisplayOrder = dto.DisplayOrder;
        image.IsPrimary = dto.IsPrimary;
        await _context.SaveChangesAsync();
        return image;
    }

    public async Task DeleteImageAsync(Guid imageId)
    {
        EnsureAuthenticated();

        var image = await _context.RoomImages.FirstOrDefaultAsync(x => x.Id == imageId)
            ?? throw new NotFoundException("Otaq şəkli tapılmadı.");

        _context.RoomImages.Remove(image);
        await _context.SaveChangesAsync();
        await _fileService.DeleteImageAsync(image.ImageUrl);
    }

    public async Task<RoomHotspot> AddHotspotAsync(Guid roomId, RoomHotspotCreateDto dto)
    {
        EnsureAuthenticated();
        await FindRoomAsync(roomId);
        await EnsureProductExistsAsync(dto.ProductId);

        var hotspot = new RoomHotspot
        {
            RoomId = roomId,
            ProductId = dto.ProductId,
            Label = dto.Label,
            X = dto.X,
            Y = dto.Y,
            Description = dto.Description
        };

        await _context.RoomHotspots.AddAsync(hotspot);
        await _context.SaveChangesAsync();
        return hotspot;
    }

    public async Task<RoomHotspot> UpdateHotspotAsync(Guid hotspotId, RoomHotspotUpdateDto dto)
    {
        EnsureAuthenticated();
        await EnsureProductExistsAsync(dto.ProductId);

        var hotspot = await _context.RoomHotspots.FirstOrDefaultAsync(x => x.Id == hotspotId)
            ?? throw new NotFoundException("Məhsul nöqtəsi tapılmadı.");

        hotspot.ProductId = dto.ProductId;
        hotspot.Label = dto.Label;
        hotspot.X = dto.X;
        hotspot.Y = dto.Y;
        hotspot.Description = dto.Description;
        await _context.SaveChangesAsync();
        return hotspot;
    }

    public async Task DeleteHotspotAsync(Guid hotspotId)
    {
        EnsureAuthenticated();

        var hotspot = await _context.RoomHotspots.FirstOrDefaultAsync(x => x.Id == hotspotId)
            ?? throw new NotFoundException("Məhsul nöqtəsi tapılmadı.");

        _context.RoomHotspots.Remove(hotspot);
        await _context.SaveChangesAsync();
    }

    private void EnsureAuthenticated()
    {
        _ = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException("İstifadəçi daxil olmayıb.");
    }

    private async Task<Room> FindRoomAsync(Guid id) =>
        await _context.Rooms.FirstOrDefaultAsync(x => x.Id == id)
        ?? throw new NotFoundException("Otaq tapılmadı.");

    private async Task EnsureProductExistsAsync(Guid productId)
    {
        if (!await _context.Products.AnyAsync(x => x.Id == productId))
            throw new NotFoundException("Məhsul tapılmadı.");
    }

    private async Task ClearPrimaryImageAsync(Guid roomId, Guid? exceptImageId = null)
    {
        var images = await _context.RoomImages
            .Where(x => x.RoomId == roomId && x.IsPrimary && (!exceptImageId.HasValue || x.Id != exceptImageId.Value))
            .ToListAsync();

        foreach (var image in images)
            image.IsPrimary = false;
    }
}
