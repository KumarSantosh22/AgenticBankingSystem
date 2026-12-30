using ABS.Transactions.Application.Repositories;
using ABS.Transactions.Domain.Entities;
using App.Repository.Npgsql.Repositories;

namespace ABS.Transactions.Infra.Repositories
{
    public class TransactionsRepository : Repository<Transaction, Guid>, ITransactionsRepository
    {
        public TransactionsRepository(TransactionDbContext context) : base(context)
        {
        }
    }
}
