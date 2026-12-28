using ABS.Accounts.Application.Repositories;
using ABS.Accounts.Domain.Entities;
using App.Repository.Npgsql.Repositories;

namespace ABS.Accounts.Infra.Repositories
{
    public class AccountsRepository : Repository<Account, Guid>, IAccountsRepository
    {
        public AccountsRepository(AccountsDbContext context) : base(context) { }
    }
}
