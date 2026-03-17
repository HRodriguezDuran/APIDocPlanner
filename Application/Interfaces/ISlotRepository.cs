using DoctorSlotsSync.Api.Domain.Entities;

public interface ISlotRepository
{
    Task<Slot?> GetByDoctorAndStart(int doctorId, DateTime start);

    Task AddAsync(Slot slot);
}