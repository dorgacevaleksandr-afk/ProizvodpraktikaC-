using DbCrudApp.Models;

namespace DbCrudApp.Repositories;

public interface IEmployeeRepository
{
    /// <summary>Create: добавляет сотрудника и возвращает его новый Id.</summary>
    Task<int> AddAsync(Employee employee);

    /// <summary>Read: возвращает всех сотрудников.</summary>
    Task<List<Employee>> GetAllAsync();

    /// <summary>Read: ищет одного сотрудника по Id, если не нашли, вернёт null.</summary>
    Task<Employee?> GetByIdAsync(int id);

    /// <summary>Update: обновляет сотрудника, вернёт true, если такая запись была.</summary>
    Task<bool> UpdateAsync(Employee employee);

    /// <summary>Delete: удаляет сотрудника, вернёт true, если такая запись была.</summary>
    Task<bool> DeleteAsync(int id);
}
