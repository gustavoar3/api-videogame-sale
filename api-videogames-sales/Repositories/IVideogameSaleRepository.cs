using api_videogames_sales.Models;

namespace api_videogames_sales.Repositories;

public interface IVideogameSaleRepository
{
    Task<List<VideogameSale>> GetAsync();
    Task<VideogameSale?> GetAsync(string id);
    Task CreateAsync(VideogameSale newVideogameSale);
    Task UpdateAsync(string id, VideogameSale updatedVideogameSale);
    Task RemoveAsync(string id);
}