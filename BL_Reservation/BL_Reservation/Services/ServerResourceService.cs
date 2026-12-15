using BL_Reservation.Data;
using BL_Reservation.Entities;
using BL_Reservation.Shared.DTOs.Resources;
using BL_Reservation.Shared.Enums;
using BL_Reservation.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BL_Reservation.Services
{
    public class ServerResourceService(AppDbContext dbContext) : IResourceService
    {
        public async Task<List<ResourceDto>> GetAllResourcesAsync(ResourceType? type = null, bool activeOnly = false)
        {
            var query = dbContext.Resources
                .AsNoTracking()
                .Include(r => r.OperatingHours)
                .AsQueryable();

            if (type.HasValue)
            {
                query = query.Where(r => r.Type == type.Value);
            }

            if (activeOnly)
            {
                query = query.Where(r => r.IsActive);
            }

            var resources = await query
                .OrderBy(r => r.Type)
                .ThenBy(r => r.Name)
                .ToListAsync();

            return resources.Select(MapToDto).ToList();
        }

        public async Task<ResourceDto?> GetResourceByIdAsync(int id)
        {
            var resource = await dbContext.Resources
                .AsNoTracking()
                .Include(r => r.OperatingHours)
                .FirstOrDefaultAsync(r => r.Id == id);

            return resource is null ? null : MapToDto(resource);
        }

        public async Task<ResourceDto> CreateResourceAsync(CreateOrUpdateResourceDto dto)
        {
            var resource = new Resource
            {
                Name = dto.Name,
                Description = dto.Description,
                Type = dto.Type,
                ImageUrl = dto.ImageUrl,
                Capacity = dto.Capacity,
                Location = dto.Location,
                Identifier = dto.Identifier,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow,
                OperatingHours = dto.OperatingHours.Select(oh => new ResourceOperatingHours
                {
                    DayOfWeek = oh.DayOfWeek,
                    OpenTime = oh.OpenTime,
                    CloseTime = oh.CloseTime,
                    IsClosed = oh.IsClosed
                }).ToList()
            };

            dbContext.Resources.Add(resource);
            await dbContext.SaveChangesAsync();

            return MapToDto(resource);
        }

        public async Task<bool> UpdateResourceAsync(int id, CreateOrUpdateResourceDto dto)
        {
            var resource = await dbContext.Resources
                .Include(r => r.OperatingHours)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (resource is null)
            {
                return false;
            }

            resource.Name = dto.Name;
            resource.Description = dto.Description;
            resource.Type = dto.Type;
            resource.ImageUrl = dto.ImageUrl;
            resource.Capacity = dto.Capacity;
            resource.Location = dto.Location;
            resource.Identifier = dto.Identifier;
            resource.IsActive = dto.IsActive;

            foreach (var dtoHour in dto.OperatingHours)
            {
                var existingHour = resource.OperatingHours.FirstOrDefault(oh => oh.DayOfWeek == dtoHour.DayOfWeek);
                if (existingHour is not null)
                {
                    existingHour.OpenTime = dtoHour.OpenTime;
                    existingHour.CloseTime = dtoHour.CloseTime;
                    existingHour.IsClosed = dtoHour.IsClosed;
                }
                else
                {
                    resource.OperatingHours.Add(new ResourceOperatingHours
                    {
                        DayOfWeek = dtoHour.DayOfWeek,
                        OpenTime = dtoHour.OpenTime,
                        CloseTime = dtoHour.CloseTime,
                        IsClosed = dtoHour.IsClosed
                    });
                }
            }

            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ToggleResourceStatusAsync(int id)
        {
            var resource = await dbContext.Resources.FindAsync(id);
            if (resource is null)
            {
                return false;
            }

            resource.IsActive = !resource.IsActive;
            await dbContext.SaveChangesAsync();
            return true;
        }

        private static ResourceDto MapToDto(Resource resource)
        {
            return new ResourceDto
            {
                Id = resource.Id,
                Name = resource.Name,
                Description = resource.Description,
                Type = resource.Type,
                ImageUrl = resource.ImageUrl,
                Capacity = resource.Capacity,
                Location = resource.Location,
                Identifier = resource.Identifier,
                IsActive = resource.IsActive,
                CreatedAt = resource.CreatedAt,
                OperatingHours = resource.OperatingHours
                    // Order Monday (1) to Saturday (6), then Sunday (0 -> 7)
                    .OrderBy(oh => oh.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)oh.DayOfWeek)
                    .Select(oh => new ResourceOperatingHoursDto
                    {
                        Id = oh.Id,
                        DayOfWeek = oh.DayOfWeek,
                        OpenTime = oh.OpenTime,
                        CloseTime = oh.CloseTime,
                        IsClosed = oh.IsClosed
                    })
                    .ToList()
            };
        }
    }
}
