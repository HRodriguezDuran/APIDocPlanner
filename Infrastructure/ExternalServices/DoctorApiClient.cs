using System.Text.Json;
using DoctorSlotsSync.Api.Dtos;

public class DoctorApiClient : IDoctorApiClient
{
    private readonly HttpClient _http;

    public DoctorApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<IEnumerable<DoctorDto>> GetDoctors()
    {
        var json = await _http.GetStringAsync("/api/doctors");
        return JsonSerializer.Deserialize<List<DoctorDto>>(json)!;
    }

    public async Task<IEnumerable<SlotDto>> GetSlots(int doctorId)
    {
        var json = await _http.GetStringAsync($"/api/doctors/{doctorId}/slots");
        return JsonSerializer.Deserialize<List<SlotDto>>(json)!;
    }
}