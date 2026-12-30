using ABS.Core.Models.Transactions;
using ABS.Transactions.Domain.Entities;

namespace ABS.Transactions.Infra.MappingExtentions
{
    public static class TransactionsMappingExtensions
    {
        public static Transaction MapToEntity(this TransactionRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            return new Transaction
            {
                Id = request.Id,
                AccountId = request.AccountId,
                Amount = request.Amount,
                Currency = request.Currency,
                TransactionType = request.TransactionType,
                Status = request.Status,
                Description = request.Description,
                TransactionDate = request.TransactionDate
            };
        }
    }
}
