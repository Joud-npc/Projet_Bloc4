using Microsoft.EntityFrameworkCore;
using Projet_Bloc4.Data;
using Projet_Bloc4.Models;
using Projet_Bloc4.Services.Interfaces;

namespace Projet_Bloc4.Services;

public class ServiceService : IServiceService
{
    private readonly AppDbContext _context;

    public ServiceService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Service>> GetAllAsync()
        => await _context.Services.ToListAsync();

    public async Task<Service?> GetByIdAsync(int id)
        => await _context.Services.FindAsync(id);

    public async Task AddAsync(Service service)
    {
        _context.Services.Add(service);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Service service)
    {
        _context.Services.Update(service);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var service = await _context.Services.FindAsync(id);
        if (service != null)
        {
            _context.Services.Remove(service);
            await _context.SaveChangesAsync();
        }
    }
}