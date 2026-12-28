using ABS.Accounts.Domain.Entities;
using ABS.Core.Models.Accounts;

namespace ABS.Accounts.Infra.MappingExtentions
{
    public static class AccountsMappingExtensions
    {
        public static Account MapToEntity(this AccountRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            return new Account
            {
                Id = request.Id,
                AppuserId = request.AppuserId,
                AccountNumber = request.AccountNumber,
                Balance = request.Balance,
                Currency = request.Currency,
                AccountType = request.AccountType,
            };
        }
    }
}
