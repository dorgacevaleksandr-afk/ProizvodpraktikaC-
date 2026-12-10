using DbCrudApp.Data;
using DbCrudApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DbCrudApp.Repositories;
public class EfEmployeeRepository : IEmployeeRepository
{
    private readonly DbContextOptions<AppDbContext> _options;

    public EfEmployeeRepository(DbContextOptions<AppDbContext> options)
    {
        _options = options;
    }

    public async Task<int> AddAsync(Employee employee)
    {
        using (var context = new AppDbContext(_options))
        {
            context.Employees.Add(employee);

            await context.SaveChangesAsync();

            // После сохранения EF сам заполняет Id.
            return employee.Id;
        }
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        using (var context = new AppDbContext(_options))
        {
            return await context.Employees
                .AsNoTracking()
                .OrderBy(e => e.Id)
                .ToListAsync();
        }
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        using (var context = new AppDbContext(_options))
        {
            return await context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);
        }
    }

    public async Task<bool> UpdateAsync(Employee employee)
    {
        using (var context = new AppDbContext(_options))
        {
            var existing = await context.Employees.FirstOrDefaultAsync(e => e.Id == employee.Id);

            if (existing == null)
            {
                return false;
            }

            existing.FirstName = employee.FirstName;
            existing.LastName = employee.LastName;
            existing.Email = employee.Email;
            existing.Salary = employee.Salary;

            await context.SaveChangesAsync();

            return true;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using (var context = new AppDbContext(_options))
        {
            var existing = await context.Employees.FirstOrDefaultAsync(e => e.Id == id);

            if (existing == null)
            {
                return false;
            }

            context.Employees.Remove(existing);
            await context.SaveChangesAsync();

            return true;
        }
    }
}
