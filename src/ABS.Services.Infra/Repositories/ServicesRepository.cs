using ABS.Services.Application.Repositories;
using ABS.Services.Domain.Entities;
using App.Repository.Npgsql.Repositories;

namespace ABS.Services.Infra.Repositories
{
    public class ServicesRepository : Repository<Service, Guid>, IServicesRepository
    {
        public ServicesRepository(ServicesDbContext context) : base(context)
        {
        }
    }
}
