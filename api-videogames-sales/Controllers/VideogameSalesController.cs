using api_videogames_sales.Models;
using api_videogames_sales.Services;
using Microsoft.AspNetCore.Mvc;

namespace api_videogames_sales.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VideogameSalesController : ControllerBase
{
    private readonly IVideogameSaleService _videogameSaleService;

    public VideogameSalesController(IVideogameSaleService videogameSaleService) =>
        _videogameSaleService = videogameSaleService;

    [HttpGet]
    public async Task<List<VideogameSale>> Get() =>
        await _videogameSaleService.GetAsync();

    [HttpGet("{id:length(24)}")]
    public async Task<ActionResult<VideogameSale>> Get(string id)
    {
        var videogameSale = await _videogameSaleService.GetAsync(id);

        if (videogameSale is null)
        {
            return NotFound();
        }

        return videogameSale;
    }

    [HttpPost]
    public async Task<IActionResult> Post(VideogameSale newVideogameSale)
    {
        await _videogameSaleService.CreateAsync(newVideogameSale);

        return CreatedAtAction(nameof(Get), new { id = newVideogameSale.Id }, newVideogameSale);
    }

    [HttpPut("{id:length(24)}")]
    public async Task<IActionResult> Update(string id, VideogameSale updatedVideogameSale)
    {
        var videogameSale = await _videogameSaleService.GetAsync(id);

        if (videogameSale is null)
        {
            return NotFound();
        }

        updatedVideogameSale.Id = videogameSale.Id;

        await _videogameSaleService.UpdateAsync(id, updatedVideogameSale);

        return NoContent();
    }

    [HttpDelete("{id:length(24)}")]
    public async Task<IActionResult> Delete(string id)
    {
        var videogameSale = await _videogameSaleService.GetAsync(id);

        if (videogameSale is null)
        {
            return NotFound();
        }

        await _videogameSaleService.RemoveAsync(id);

        return NoContent();
    }
}