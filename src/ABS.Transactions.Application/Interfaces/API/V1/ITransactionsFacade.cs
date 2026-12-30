using ABS.Core.Models.Transactions;
using ABS.Transactions.Domain.Entities;
using App.Core.AppResponse;

namespace ABS.Transactions.Application.Interfaces.API.V1
{
    public interface ITransactionsFacade
    {
        Task<AppResponse<IEnumerable<Transaction>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<AppResponse<Transaction>> GetAsync(Guid id, CancellationToken cancellationToken = default);
        Task<AppResponse<Transaction>> AddAsync(TransactionRequest request, CancellationToken cancellationToken = default);
        Task<AppResponse<Transaction>> UpdateAsync(TransactionRequest request, CancellationToken cancellationToken = default);
        Task<AppResponse<Transaction>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
