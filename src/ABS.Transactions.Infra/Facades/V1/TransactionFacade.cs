using ABS.Transactions.Application.Interfaces.API.V1;
using ABS.Transactions.Application.Repositories;
using ABS.Transactions.Domain.Entities;
using ABS.Transactions.Infra.MappingExtentions;
using ABS.Core.Models.Transactions;
using App.Core.AppResponse;
using App.Core.Constants;
using App.Core.Enums;
using EnterpriseApp.Core.Utils.Services.Caching;
using Microsoft.Extensions.Logging;

namespace ABS.Transactions.Infra.Facades.V1
{
    public class TransactionFacade : ITransactionsFacade
    {
        private readonly ITransactionsRepository _repository;
        private readonly ICacheService _cache;
        private readonly ILogger<TransactionFacade> _logger;
        private readonly TimeSpan _cacheExpiry = TimeSpan.FromMinutes(60);

        public TransactionFacade(
            ITransactionsRepository repository,
            ICacheService cache,
            ILogger<TransactionFacade> logger)
        {
            _repository = repository;
            _cache = cache;
            _logger = logger;
        }

        public async Task<AppResponse<Transaction>> AddAsync(
            TransactionRequest request,
            CancellationToken cancellationToken = default)
        {
            var response = new AppResponse<Transaction>();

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
                    "Service: {Service}, Method: {Method}, Failed to add Transaction",
                    nameof(TransactionFacade), nameof(AddAsync));

                return response.Failure(
                    error: new Error { Message = "Failed to add Transaction.", Details = ex.Message },
                    statusCode: StatusCode.InternalServerError);
            }
        }

        public async Task<AppResponse<Transaction>> DeleteAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var response = new AppResponse<Transaction>();

            try
            {
                var existing = await _repository.GetAsync(id, cancellationToken);
                if (existing == null)
                {
                    return response.Failure(
                        error: new Error
                        {
                            Message = $"Transaction with Id: {id} not found.",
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
                            Message = $"Transaction with Id: {id} not found.",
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
                    "Service: {Service}, Method: {Method}, Failed to delete Transaction with Id: {Id}",
                    nameof(TransactionFacade), nameof(DeleteAsync), id);

                return response.Failure(
                    error: new Error
                    {
                        Message = $"Failed to delete Transaction with Id: {id}.",
                        Details = ex.Message
                    },
                    statusCode: StatusCode.InternalServerError);
            }
        }

        public async Task<AppResponse<IEnumerable<Transaction>>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var response = new AppResponse<IEnumerable<Transaction>>();

            try
            {
                var data = await _repository.GetAllAsync(cancellationToken) ?? [];
                return response.Success(data, ResponseMessages.Success);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Service: {Service}, Method: {Method}, Failed to get all Transactions",
                    nameof(TransactionFacade), nameof(GetAllAsync));

                return response.Failure(
                    error: new Error { Message = "Failed to get Transactions.", Details = ex.Message },
                    statusCode: StatusCode.InternalServerError);
            }
        }

        public async Task<AppResponse<Transaction>> GetAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var response = new AppResponse<Transaction>();

            try
            {
                var data = await _cache.GetAsync<Transaction>(GetKey(id.ToString()), cancellationToken);
                if (data != null)
                    return response.Success(data, ResponseMessages.Success);

                data = await _repository.GetAsync(id, cancellationToken);
                if (data == null)
                {
                    return response.Failure(
                        error: new Error
                        {
                            Message = $"Transaction with Id: {id} not found.",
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
                    "Service: {Service}, Method: {Method}, Failed to get Transaction with Id: {Id}",
                    nameof(TransactionFacade), nameof(GetAsync), id);

                return response.Failure(
                    error: new Error
                    {
                        Message = $"Failed to get Transaction with Id: {id}.",
                        Details = ex.Message
                    },
                    statusCode: StatusCode.InternalServerError);
            }
        }

        public async Task<AppResponse<Transaction>> UpdateAsync(
            TransactionRequest request,
            CancellationToken cancellationToken = default)
        {
            var response = new AppResponse<Transaction>();

            try
            {
                var existing = await _repository.GetAsync(request.Id, cancellationToken);
                if (existing == null)
                {
                    return response.Failure(
                        error: new Error
                        {
                            Message = $"Transaction with Id: {request.Id} not found.",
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
                    "Service: {Service}, Method: {Method}, Failed to update Transaction",
                    nameof(TransactionFacade), nameof(UpdateAsync));

                return response.Failure(
                    error: new Error { Message = "Failed to update Transaction.", Details = ex.Message },
                    statusCode: StatusCode.InternalServerError);
            }
        }

        private static string GetKey(string id) => $"transactions:{id}";
    }
}
