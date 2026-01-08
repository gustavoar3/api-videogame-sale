using api_videogames_sales.Models;
using api_videogames_sales.Repositories;

namespace api_videogames_sales.Services;

public class VideogameSaleService : IVideogameSaleService
{
    private readonly IVideogameSaleRepository _videogameSaleRepository;

    public VideogameSaleService(IVideogameSaleRepository videogameSaleRepository)
    {
        _videogameSaleRepository = videogameSaleRepository;
    }

    public async Task<List<VideogameSale>> GetAsync() =>
        await _videogameSaleRepository.GetAsync();

    public async Task<VideogameSale?> GetAsync(string id) =>
        await _videogameSaleRepository.GetAsync(id);

    public async Task CreateAsync(VideogameSale newVideogameSale) =>
        await _videogameSaleRepository.CreateAsync(newVideogameSale);

    public async Task UpdateAsync(string id, VideogameSale updatedVideogameSale) =>
        await _videogameSaleRepository.UpdateAsync(id, updatedVideogameSale);

    public async Task RemoveAsync(string id) =>
        await _videogameSaleRepository.RemoveAsync(id);
}