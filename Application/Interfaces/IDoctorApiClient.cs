using DoctorSlotsSync.Api.Dtos;

public interface IDoctorApiClient
{
    Task<IEnumerable<DoctorDto>> GetDoctors();
    Task<IEnumerable<SlotDto>> GetSlots(int doctorId);
}