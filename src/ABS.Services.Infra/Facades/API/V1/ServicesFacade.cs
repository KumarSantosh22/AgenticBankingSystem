using ABS.Core.Models.Services;
using ABS.Services.Application.Interfaces.API.V1;
using ABS.Services.Application.Repositories;
using ABS.Services.Domain.Entities;
using ABS.Services.Infra.MappingExtentions;
using App.Core.AppResponse;
using App.Core.Constants;
using App.Core.Enums;
using EnterpriseApp.Core.Utils.Services.Caching;
using Microsoft.Extensions.Logging;

namespace ABS.Services.Infra.Facades.API.V1
{
    public class ServicesFacade : IServicesFacade
    {
        private readonly IServicesRepository _repository;
        private readonly ICacheService _cache;
        private readonly ILogger<ServicesFacade> _logger;
        private readonly TimeSpan _cacheExpiry = TimeSpan.FromMinutes(60);

        public ServicesFacade(
            IServicesRepository repository,
            ICacheService cache,
            ILogger<ServicesFacade> logger)
        {
            _repository = repository;
            _cache = cache;
            _logger = logger;
        }

        public async Task<AppResponse<Service>> AddAsync(
            ServiceRequest request,
            CancellationToken cancellationToken = default)
        {
            var response = new AppResponse<Service>();

            try
            {
                var data = request.MapToEntity();
                data.Id = Guid.NewGuid();
                data = await _repository.AddAsync(data, cancellationToken);
                await _repository.SaveChangesAsync(cancellationToken);
                await _cache.SetAsync(GetKey(data.Id.ToString()), data, _cacheExpiry, cancellationToken);

                return response.Success(data, ResponseMessages.Success);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Service: {Service}, Method: {Method}, Failed to add Service",
                    nameof(ServicesFacade), nameof(AddAsync));

                return response.Failure(
                    error: new Error { Message = "Failed to add Service.", Details = ex.Message },
                    statusCode: StatusCode.InternalServerError);
            }
        }

        public async Task<AppResponse<Service>> DeleteAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var response = new AppResponse<Service>();

            try
            {
                var existing = await _repository.GetAsync(id, cancellationToken);
                if (existing == null)
                {
                    return response.Failure(
                        error: new Error
                        {
                            Message = $"Service with Id: {id} not found.",
                            Details = ResponseMessages.NotFound
                        },
                        statusCode: StatusCode.NotFound);
                }

                var data = await _repository.RemoveAsync(id, cancellationToken);
                if (data == null)
                {
                    return response.Failure(
                        error: new Error
                        {
                            Message = $"Service with Id: {id} not found.",
                            Details = ResponseMessages.NotFound
                        },
                        statusCode: StatusCode.NotFound);
                }

                await _repository.SaveChangesAsync(cancellationToken);
                await _cache.RemoveAsync(GetKey(id.ToString()), cancellationToken);

                return response.Success(data, ResponseMessages.Success);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Service: {Service}, Method: {Method}, Failed to delete Service with Id: {Id}",
                    nameof(ServicesFacade), nameof(DeleteAsync), id);

                return response.Failure(
                    error: new Error
                    {
                        Message = $"Failed to delete Service with Id: {id}.",
                        Details = ex.Message
                    },
                    statusCode: StatusCode.InternalServerError);
            }
        }

        public async Task<AppResponse<IEnumerable<Service>>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var response = new AppResponse<IEnumerable<Service>>();

            try
            {
                var data = await _repository.GetAllAsync(cancellationToken) ?? [];
                return response.Success(data, ResponseMessages.Success);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Service: {Service}, Method: {Method}, Failed to get all Services",
                    nameof(ServicesFacade), nameof(GetAllAsync));

                return response.Failure(
                    error: new Error { Message = "Failed to get Services.", Details = ex.Message },
                    statusCode: StatusCode.InternalServerError);
            }
        }

        public async Task<AppResponse<Service>> GetAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var response = new AppResponse<Service>();

            try
            {
                var data = await _cache.GetAsync<Service>(GetKey(id.ToString()), cancellationToken);
                if (data != null)
                    return response.Success(data, ResponseMessages.Success);

                data = await _repository.GetAsync(id, cancellationToken);
                if (data == null)
                {
                    return response.Failure(
                        error: new Error
                        {
                            Message = $"Service with Id: {id} not found.",
                            Details = ResponseMessages.NotFound
                        },
                        statusCode: StatusCode.NotFound);
                }

                await _cache.SetAsync(GetKey(id.ToString()), data, _cacheExpiry, cancellationToken);
                return response.Success(data, ResponseMessages.Success);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Service: {Service}, Method: {Method}, Failed to get Service with Id: {Id}",
                    nameof(ServicesFacade), nameof(GetAsync), id);

                return response.Failure(
                    error: new Error
                    {
                        Message = $"Failed to get Service with Id: {id}.",
                        Details = ex.Message
                    },
                    statusCode: StatusCode.InternalServerError);
            }
        }

        public async Task<AppResponse<Service>> UpdateAsync(
            ServiceRequest request,
            CancellationToken cancellationToken = default)
        {
            var response = new AppResponse<Service>();

            try
            {
                var existing = await _repository.GetAsync(request.Id, cancellationToken);
                if (existing == null)
                {
                    return response.Failure(
                        error: new Error
                        {
                            Message = $"Service with Id: {request.Id} not found.",
                            Details = ResponseMessages.NotFound
                        },
                        statusCode: StatusCode.NotFound);
                }

                var data = request.MapToEntity();
                data = await _repository.UpdateAsync(data.Id, data, cancellationToken);
                await _repository.SaveChangesAsync(cancellationToken);
                await _cache.SetAsync(GetKey(data.Id.ToString()), data, _cacheExpiry, cancellationToken);

                return response.Success(data, ResponseMessages.Success);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Service: {Service}, Method: {Method}, Failed to update Service",
                    nameof(ServicesFacade), nameof(UpdateAsync));

                return response.Failure(
                    error: new Error { Message = "Failed to update Service.", Details = ex.Message },
                    statusCode: StatusCode.InternalServerError);
            }
        }

        private static string GetKey(string id) => $"services:{id}";
    }
}
