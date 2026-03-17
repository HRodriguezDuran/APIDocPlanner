using DoctorSlotsSync.Api.DTOs;
using System.Text.Json;

public class JsonDoctorReader
{
    private readonly string _filePath;

    public JsonDoctorReader()
    {
        _filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "Infrastructure",
            "Data",
            "doctors.json"
        );
    }

    public async Task<List<DoctorJsonDto>> GetDoctors()
    {
        if (!File.Exists(_filePath))
            return new List<DoctorJsonDto>();

        var json = await File.ReadAllTextAsync(_filePath);

        return JsonSerializer.Deserialize<List<DoctorJsonDto>>(json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<DoctorJsonDto>();
    }
}