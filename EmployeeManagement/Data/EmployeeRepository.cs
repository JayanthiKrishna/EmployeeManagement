using System.Data;
using Dapper;
using EmployeeManagement.Models;
using Microsoft.Data.SqlClient;

namespace EmployeeManagement.Data
{
    public class EmployeeRepository
    {
        private readonly string _connectionString;
        public EmployeeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private IDbConnection Connection => new SqlConnection(_connectionString);

        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            using var db = Connection;
            return await db.QueryAsync<Employee>("sp_GetAllEmployees", commandType: CommandType.StoredProcedure);
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            using var db = Connection;
            return await db.QueryFirstOrDefaultAsync<Employee>("sp_GetEmployeeById", new { Id = id }, commandType: CommandType.StoredProcedure);
        }

        public async Task AddAsync(Employee employee)
        {
            using var db = Connection;
            await db.ExecuteAsync("sp_InsertEmployee", new
            {
                employee.Name,
                employee.Email,
                employee.Department,
                employee.JoiningDate
            }, commandType: CommandType.StoredProcedure);
        }

        public async Task UpdateAsync(Employee employee)
        {
            using var db = Connection;
            await db.ExecuteAsync("sp_UpdateEmployee", new
            {
                employee.Id,
                employee.Name,
                employee.Email,
                employee.Department,
                employee.JoiningDate
            }, commandType: CommandType.StoredProcedure);
        }

        public async Task DeleteAsync(int id)
        {
            using var db = Connection;
            await db.ExecuteAsync("sp_DeleteEmployee", new { Id = id }, commandType: CommandType.StoredProcedure);
        }
    }
}
