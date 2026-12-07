using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Radiokanaler.Api.Data;

namespace Radiokanaler.Api.Controllers;

[ApiController]
[Route("api/radiomodels")]
public class RadioModelsController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<RadioModelDto>>> GetAll()
    {
        var radioModels = await dbContext.RadioModels
            .OrderBy(radioModel => radioModel.Id)
            .Select(radioModel => new RadioModelDto(
                radioModel.Id,
                radioModel.Name,
                radioModel.MinFrequencyMHz,
                radioModel.MaxFrequencyMHz,
                radioModel.MaxChannels,
                radioModel.MaxNameLength))
            .ToListAsync();

        return Ok(radioModels);
    }

}

public record RadioModelDto(
    int Id,
    string Name,
    decimal MinFrequencyMHz,
    decimal MaxFrequencyMHz,
    int MaxChannels,
    int MaxNameLength);
