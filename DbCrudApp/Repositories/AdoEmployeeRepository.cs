using DbCrudApp.Models;
using Npgsql;
using NpgsqlTypes;

namespace DbCrudApp.Repositories;
public class AdoEmployeeRepository : IEmployeeRepository
{
    private readonly string _connectionString;

    public AdoEmployeeRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<int> AddAsync(Employee employee)
    {
        // RETURNING id сразу возвращает Id новой записи
        const string sql = """
            INSERT INTO employees (first_name, last_name, email, salary)
            VALUES (@first_name, @last_name, @email, @salary)
            RETURNING id
            """;

        using (var connection = new NpgsqlConnection(_connectionString))
        using (var command = new NpgsqlCommand(sql, connection))
        {
            // Значения только через параметры, чтобы не словить SQL-инъекцию
            AddEmployeeParameters(command, employee);

            await connection.OpenAsync();

            var newId = await command.ExecuteScalarAsync();

            return Convert.ToInt32(newId);
        }
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        const string sql = """
            SELECT id, first_name, last_name, email, salary
            FROM employees
            ORDER BY id
            """;

        var employees = new List<Employee>();

        using (var connection = new NpgsqlConnection(_connectionString))
        using (var command = new NpgsqlCommand(sql, connection))
        {
            await connection.OpenAsync();

            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    employees.Add(ReadEmployee(reader));
                }
            }
        }

        return employees;
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT id, first_name, last_name, email, salary
            FROM employees
            WHERE id = @id
            """;

        using (var connection = new NpgsqlConnection(_connectionString))
        using (var command = new NpgsqlCommand(sql, connection))
        {
            command.Parameters.Add("id", NpgsqlDbType.Integer).Value = id;

            await connection.OpenAsync();

            using (var reader = await command.ExecuteReaderAsync())
            {
                if (await reader.ReadAsync())
                {
                    return ReadEmployee(reader);
                }
            }
        }

        return null;
    }

    public async Task<bool> UpdateAsync(Employee employee)
    {
        const string sql = """
            UPDATE employees
            SET first_name = @first_name,
                last_name = @last_name,
                email = @email,
                salary = @salary
            WHERE id = @id
            """;

        using (var connection = new NpgsqlConnection(_connectionString))
        using (var command = new NpgsqlCommand(sql, connection))
        {
            AddEmployeeParameters(command, employee);
            command.Parameters.Add("id", NpgsqlDbType.Integer).Value = employee.Id;

            await connection.OpenAsync();

            var affectedRows = await command.ExecuteNonQueryAsync();

            return affectedRows > 0;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM employees WHERE id = @id";

        using (var connection = new NpgsqlConnection(_connectionString))
        using (var command = new NpgsqlCommand(sql, connection))
        {
            command.Parameters.Add("id", NpgsqlDbType.Integer).Value = id;

            await connection.OpenAsync();

            var affectedRows = await command.ExecuteNonQueryAsync();

            return affectedRows > 0;
        }
    }

    private static void AddEmployeeParameters(NpgsqlCommand command, Employee employee)
    {
        command.Parameters.Add("first_name", NpgsqlDbType.Varchar, 50).Value = employee.FirstName;
        command.Parameters.Add("last_name", NpgsqlDbType.Varchar, 50).Value = employee.LastName;
        command.Parameters.Add("email", NpgsqlDbType.Varchar, 100).Value = employee.Email;
        command.Parameters.Add("salary", NpgsqlDbType.Numeric).Value = employee.Salary;
    }

    private static Employee ReadEmployee(NpgsqlDataReader reader)
    {
        return new Employee
        {
            Id = reader.GetInt32(reader.GetOrdinal("id")),
            FirstName = reader.GetString(reader.GetOrdinal("first_name")),
            LastName = reader.GetString(reader.GetOrdinal("last_name")),
            Email = reader.GetString(reader.GetOrdinal("email")),
            Salary = reader.GetDecimal(reader.GetOrdinal("salary"))
        };
    }
}
