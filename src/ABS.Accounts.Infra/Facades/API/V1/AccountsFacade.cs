using ABS.Accounts.Application.Interfaces.API.V1;
using ABS.Accounts.Domain.Entities;
using ABS.Core.Models.Accounts;
using App.Core.AppResponse;

namespace ABS.Accounts.Infra.Facades.API.V1
{
    public class AccountsFacade : IAccountsFacade
    {
        public async Task<AppResponse<Account>> AddAsync(AccountRequest request, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<AppResponse<Account>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<AppResponse<Account>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<AppResponse<Account>> GetAsync(Guid id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<AppResponse<Account>> UpdateAsync(AccountRequest request, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
