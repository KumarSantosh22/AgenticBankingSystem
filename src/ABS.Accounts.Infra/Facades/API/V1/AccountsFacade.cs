using ABS.Accounts.Application.Interfaces.API.V1;
using ABS.Accounts.Application.Repositories;
using ABS.Accounts.Domain.Entities;
using ABS.Accounts.Infra.MappingExtentions;
using ABS.Core.Models.Accounts;
using App.Core.AppResponse;
using App.Core.Constants;
using App.Core.Enums;
using EnterpriseApp.Core.Utils.Services.Caching;
using Microsoft.Extensions.Logging;

namespace ABS.Accounts.Infra.Facades.API.V1
{
    public class AccountsFacade : IAccountsFacade
    {
        private readonly IAccountsRepository _repository;
        private readonly ICacheService _cache;
        private readonly ILogger<AccountsFacade> _logger;
        private readonly TimeSpan _cacheExpiry;

        public AccountsFacade(
            IAccountsRepository repository,
            ICacheService cache,
            ILogger<AccountsFacade> logger)
        {
            _repository = repository;
            _cache = cache;
            _logger = logger;
            _cacheExpiry = TimeSpan.FromMinutes(60);
        }

        public async Task<AppResponse<Account>> AddAsync(AccountRequest request, CancellationToken cancellationToken = default)
        {
            var response = new AppResponse<Account>();

            try
            {
                var data = request.MapToEntity();
                data.Id = Guid.NewGuid();

                data = await _repository.AddAsync(
                    data, cancellationToken);

                await _repository.SaveChangesAsync(
                    cancellationToken);

                await _cache.SetAsync(
                    GetKey(data.Id.ToString()), data, _cacheExpiry, cancellationToken);

                return response.Success(data, ResponseMessages.Success);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Service: {Service}, Method: {Method}, Failed to add Account, Payload: {@Payload}",
                    nameof(AccountsFacade),
                    nameof(AddAsync),
                    request);

                return response.Failure(
                    error: new Error
                    {
                        Message = "Failed to add Account.",
                        Details = ex.Message
                    },
                    statusCode: StatusCode.InternalServerError);
            }
        }

        public async Task<AppResponse<Account>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var response = new AppResponse<Account>();

            try
            {
                var data = await _repository.GetAsync(
                    id, cancellationToken);

                if (data == null)
                {
                    return response.Failure(
                        error: new Error
                        {
                            Message = $"Failed to delete Appuser with Id: {id}.",
                            Details = ResponseMessages.NotFound
                        },
                        statusCode: StatusCode.BadRequest);
                }

                data = await _repository.RemoveAsync(
                    id, cancellationToken);

                if (data == null)
                {
                    return response.Failure(
                        error: new Error
                        {
                            Message = $"Failed to delete Appuser with Id: {id}.",
                            Details = ResponseMessages.NotFound
                        },
                        statusCode: StatusCode.BadRequest);
                }

                await _repository.SaveChangesAsync(
                    cancellationToken);

                await _cache.RemoveAsync(
                    GetKey(id.ToString()), cancellationToken);

                return response.Success(data, ResponseMessages.Success);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Service: {Service}, Method: {Method}, Failed to delete Account with Id: {Id}",
                    nameof(AccountsFacade),
                    nameof(DeleteAsync),
                    id);

                return response.Failure(
                    error: new Error
                    {
                        Message = $"Failed to delete Account with Id: {id}.",
                        Details = ex.Message
                    },
                    statusCode: StatusCode.InternalServerError);
            }
        }

        public async Task<AppResponse<IEnumerable<Account>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var response = new AppResponse<IEnumerable<Account>>();

            try
            {

                var data = await _repository.GetAllAsync(cancellationToken)
                    ?? [];
                return response.Success(data, ResponseMessages.Success);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Service: {Service}, Method: {Method}, Failed to get all Accounts",
                    nameof(AccountsFacade),
                    nameof(GetAllAsync));

                return response.Failure(
                    error: new Error
                    {
                        Message = "Failed to get Accounts.",
                        Details = ex.Message
                    },
                    statusCode: StatusCode.InternalServerError);
            }
        }

        public async Task<AppResponse<Account>> GetAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var response = new AppResponse<Account>();

            try
            {
                var data = await _cache.GetAsync<Account>(
                    GetKey(id.ToString()), cancellationToken);

                if (data != null)
                    return response.Success(data);

                data = await _repository.GetAsync(
                    id, cancellationToken);

                if (data == null)
                {
                    return response.Failure(
                        error: new Error
                        {
                            Message = $"Account with Id: {id} not found.",
                            Details = ResponseMessages.NotFound
                        },
                        statusCode: StatusCode.NotFound);
                }

                await _cache.SetAsync(
                    GetKey(id.ToString()), data, _cacheExpiry, cancellationToken);

                return response.Success(data, ResponseMessages.Success);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Service: {Service}, Method: {Method}, Failed to get Account with Id: {Id}",
                    nameof(AccountsFacade),
                    nameof(GetAsync),
                    id);

                return response.Failure(
                    error: new Error
                    {
                        Message = $"Failed to get Account with Id: {id}.",
                        Details = ex.Message
                    },
                    statusCode: StatusCode.InternalServerError);
            }
        }

        public async Task<AppResponse<Account>> UpdateAsync(AccountRequest request, CancellationToken cancellationToken = default)
        {
            var response = new AppResponse<Account>();

            try
            {
                var data = request.MapToEntity();

                data = await _repository.UpdateAsync(
                    data.Id, data, cancellationToken);

                await _repository.SaveChangesAsync(
                    cancellationToken);

                await _cache.SetAsync(
                    GetKey(data.Id.ToString()), data, _cacheExpiry, cancellationToken);

                return response.Success(data, ResponseMessages.Success);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Service: {Service}, Method: {Method}, Failed to update Account, Payload: {@Payload}",
                    nameof(AccountsFacade),
                    nameof(UpdateAsync),
                    request);

                return response.Failure(
                    error: new Error
                    {
                        Message = "Failed to update Account.",
                        Details = ex.Message
                    },
                    statusCode: StatusCode.InternalServerError);
            }
        }

        private string GetKey(string key)
        {
            return $"accounts:{key}";
        }
    }
}
