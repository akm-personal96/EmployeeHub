using EmployeeHub.Application.Common.Interfaces;
using EmployeeHub.Infrastructure.Persistence;
using EmployeeHub.Infrastructure.Repositories;

namespace EmployeeHub.Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IRepository<Domain.Entities.Employee>? _employees;
    private IRepository<Domain.Entities.Department>? _departments;
    private IRepository<Domain.Entities.Role>? _roles;
    private IRepository<Domain.Entities.User>? _users;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IRepository<Domain.Entities.Employee> Employees => _employees ??= new Repository<Domain.Entities.Employee>(_context);
    public IRepository<Domain.Entities.Department> Departments => _departments ??= new Repository<Domain.Entities.Department>(_context);
    public IRepository<Domain.Entities.Role> Roles => _roles ??= new Repository<Domain.Entities.Role>(_context);
    public IRepository<Domain.Entities.User> Users => _users ??= new Repository<Domain.Entities.User>(_context);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => _context.SaveChangesAsync(cancellationToken);

    public ValueTask DisposeAsync() => _context.DisposeAsync();
}
