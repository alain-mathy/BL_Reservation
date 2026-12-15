using BL_Reservation.Shared.DTOs.Resources;
using BL_Reservation.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Reservation.Shared.Interfaces
{
    public interface IResourceService
    {
        Task<List<ResourceDto>> GetAllResourcesAsync(ResourceType? type = null, bool activeOnly = false);
        Task<ResourceDto?> GetResourceByIdAsync(int id);
        Task<ResourceDto> CreateResourceAsync(CreateOrUpdateResourceDto dto);
        Task<bool> UpdateResourceAsync(int id, CreateOrUpdateResourceDto dto);
        Task<bool> ToggleResourceStatusAsync(int id);
    }
}
