using DoctorSlotsSync.Api.Application.Interfaces;
using DoctorSlotsSync.Api.Dtos;
using System.Text.Json;

namespace DoctorSlotsSync.Api.Infrastructure.ExternalServices;

public class FakeDoctorApiClient : IDoctorApiClient
{
    private readonly string _filePath;

    public FakeDoctorApiClient()
    {
        _filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "Infrastructure",
            "Data",
            "doctors.json"
        );
    }

    public async Task<IEnumerable<DoctorDto>> GetDoctors()
    {
        if (!File.Exists(_filePath))
            throw new FileNotFoundException($"File not found: {_filePath}");

        var json = await File.ReadAllTextAsync(_filePath);

        var doctors = JsonSerializer.Deserialize<List<DoctorDto>>(json);

        return doctors ?? new List<DoctorDto>();
    }

    public Task<IEnumerable<SlotDto>> GetSlots(int doctorId)
    {
        var now = DateTime.UtcNow;

        var slots = new List<SlotDto>
        {
            new SlotDto
            {
                Start = now.AddHours(1),
                End = now.AddHours(2)
            },
            new SlotDto
            {
                Start = now.AddHours(3),
                End = now.AddHours(4)
            }
        };

        return Task.FromResult<IEnumerable<SlotDto>>(slots);
    }
}