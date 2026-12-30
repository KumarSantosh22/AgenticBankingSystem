using ABS.Core.Models.Services;
using ABS.Services.Domain.Entities;

namespace ABS.Services.Infra.MappingExtentions
{
    public static class ServicesMappingExtensions
    {
        public static Service MapToEntity(this ServiceRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            return new Service
            {
                Id = request.Id,
                Name = request.Name,
                Category = request.Category,
                Description = request.Description,
                MonthlyFee = request.MonthlyFee,
                Currency = request.Currency,
                IsActive = request.IsActive
            };
        }
    }
}
