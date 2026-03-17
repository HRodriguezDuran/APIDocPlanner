using DoctorSlotsSync.Api.Application.UseCases;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api")]
public class SyncController : ControllerBase
{
    private readonly SyncDoctorSlotsUseCase _useCase;

    public SyncController(SyncDoctorSlotsUseCase useCase)
    {
        _useCase = useCase;
    }


    [HttpPost("sync")]
    public async Task<IActionResult> Sync()
    {
        await _useCase.Execute();
        return Ok("Sync completed");
    }

    [HttpGet("doctors")]
    public async Task<IActionResult> GetDoctors()
    {
        var result = await _useCase.GetDoctors();
        return Ok(result);
    }
}
