using Projet_Bloc4.Models;

namespace Projet_Bloc4.Services.Interfaces;

public interface IEmployeeService
{
    Task<List<Employee>> SearchByNameAsync(string partial);
    Task<Employee?> GetByIdAsync(int id);
    Task<Employee> CreateAsync(Employee e);
    Task UpdateAsync(Employee e);
    Task DeleteAsync(int id);
}