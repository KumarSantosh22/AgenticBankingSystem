using ABS.Transactions.Domain.Entities;
using App.Repository.Npgsql.Repositories;

namespace ABS.Transactions.Application.Repositories
{
    public interface ITransactionsRepository : IRepository<Transaction, Guid>
    {
    }
}
