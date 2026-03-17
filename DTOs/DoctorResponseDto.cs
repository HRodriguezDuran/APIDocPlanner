using DoctorSlotsSync.Api.Dtos;

namespace DoctorSlotsSync.Api.DTOs;

public class DoctorResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool HasError { get; set; }
    public List<SlotDto> Slots { get; set; } = new();
}
