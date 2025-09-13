using Microsoft.EntityFrameworkCore;
using Projet_Bloc4.Data;
using Projet_Bloc4.Models;
using Projet_Bloc4.Services.Interfaces;

namespace Projet_Bloc4.Services;

public class SiteService : ISiteService
{
    private readonly AppDbContext _context;

    public SiteService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Site>> GetAllAsync()
        => await _context.Sites.ToListAsync();

    public async Task<Site?> GetByIdAsync(int id)
        => await _context.Sites.FindAsync(id);

    public async Task AddAsync(Site site)
    {
        _context.Sites.Add(site);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Site site)
    {
        _context.Sites.Update(site);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var site = await _context.Sites.FindAsync(id);
        if (site != null)
        {
            _context.Sites.Remove(site);
            await _context.SaveChangesAsync();
        }
    }
}