using Projet_Bloc4.Data;
using Projet_Bloc4.Models;
using Projet_Bloc4.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Projet_Bloc4.Services;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _db;

    public EmployeeService(AppDbContext db) => _db = db;

    public async Task<List<Employee>> SearchByNameAsync(string partial) =>
        await _db.Employees
            .Include(e => e.Service)
            .Include(e => e.Site)
            .Where(e => EF.Functions.ILike(e.LastName + " " + e.FirstName, $"%{partial}%"))
            .ToListAsync();

    public async Task<Employee?> GetByIdAsync(int id) =>
        await _db.Employees.Include(e => e.Service).Include(e => e.Site)
            .FirstOrDefaultAsync(e => e.Id == id);

    public async Task<Employee> CreateAsync(Employee e)
    {
        _db.Employees.Add(e);
        await _db.SaveChangesAsync();
        return e;
    }

    public async Task UpdateAsync(Employee e)
    {
        _db.Employees.Update(e);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var emp = await _db.Employees.FindAsync(id);
        if (emp != null)
        {
            _db.Employees.Remove(emp);
            await _db.SaveChangesAsync();
        }
    }
}