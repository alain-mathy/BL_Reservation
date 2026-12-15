using BL_Reservation.Shared.DTOs.Resources;
using BL_Reservation.Shared.Enums;
using BL_Reservation.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Reservation.Client.Services
{
    public class ClientResourceService(HttpClient httpClient) : IResourceService
    {
        public async Task<List<ResourceDto>> GetAllResourcesAsync(ResourceType? type = null, bool activeOnly = false)
        {
            var queryParams = new List<string> { $"activeOnly={activeOnly.ToString().ToLowerInvariant()}" };
            if (type.HasValue)
            {
                queryParams.Add($"type={type.Value}");
            }

            string url = $"api/resources?{string.Join("&", queryParams)}";
            return await httpClient.GetFromJsonAsync<List<ResourceDto>>(url) ?? [];
        }

        public async Task<ResourceDto?> GetResourceByIdAsync(int id)
        {
            return await httpClient.GetFromJsonAsync<ResourceDto>($"api/resources/{id}");
        }

        public async Task<ResourceDto> CreateResourceAsync(CreateOrUpdateResourceDto dto)
        {
            var response = await httpClient.PostAsJsonAsync("api/resources", dto);
            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<ResourceDto>())!;
        }

        public async Task<bool> UpdateResourceAsync(int id, CreateOrUpdateResourceDto dto)
        {
            var response = await httpClient.PutAsJsonAsync($"api/resources/{id}", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ToggleResourceStatusAsync(int id)
        {
            var response = await httpClient.PatchAsync($"api/resources/{id}/toggle-status", null);
            return response.IsSuccessStatusCode;
        }
    }
}
