using ABS.Services.Domain.Entities;
using App.Repository.Npgsql.Repositories;

namespace ABS.Services.Application.Repositories
{
    public interface IServicesRepository : IRepository<Service, Guid>
    {
    }
}
