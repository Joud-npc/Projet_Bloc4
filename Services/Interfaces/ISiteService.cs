using Projet_Bloc4.Models;

namespace Projet_Bloc4.Services.Interfaces;

public interface ISiteService
{
    Task<List<Site>> GetAllAsync();
    Task<Site?> GetByIdAsync(int id);
    Task AddAsync(Site site);
    Task UpdateAsync(Site site);
    Task DeleteAsync(int id);
}