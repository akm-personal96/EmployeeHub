namespace EmployeeHub.Application.Common.Interfaces;

public interface IUnitOfWork : IAsyncDisposable
{
    IRepository<Domain.Entities.Employee> Employees { get; }
    IRepository<Domain.Entities.Department> Departments { get; }
    IRepository<Domain.Entities.Role> Roles { get; }
    IRepository<Domain.Entities.User> Users { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
