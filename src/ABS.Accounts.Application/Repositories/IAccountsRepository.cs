using ABS.Accounts.Domain.Entities;
using App.Repository.Npgsql.Repositories;

namespace ABS.Accounts.Application.Repositories
{
    public interface IAccountsRepository : IRepository<Account, Guid>
    {
    }
}
