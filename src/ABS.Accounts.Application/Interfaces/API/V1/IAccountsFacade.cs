using ABS.Accounts.Domain.Entities;
using ABS.Core.Models.Accounts;
using App.Core.AppResponse;

namespace ABS.Accounts.Application.Interfaces.API.V1
{
    public interface IAccountsFacade
    {
        Task<AppResponse<IEnumerable<Account>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<AppResponse<Account>> GetAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<AppResponse<Account>> AddAsync(
            AccountRequest request,
            CancellationToken cancellationToken = default);

        Task<AppResponse<Account>> UpdateAsync(
            AccountRequest request,
            CancellationToken cancellationToken = default);

        Task<AppResponse<Account>> DeleteAsync(
            Guid id,
            CancellationToken cancellationToken = default);
    }
}
