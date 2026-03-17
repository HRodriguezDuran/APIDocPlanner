using DoctorSlotsSync.Api.Domain.Entities;

namespace DoctorSlotsSync.Api.Application.Interfaces;

public interface IDoctorRepository
{
    Task<Doctor?> GetByIdAsync(int id);

    Task AddAsync(Doctor doctor);

    Task UpdateAsync(Doctor doctor);

    Task<List<Doctor>> GetAllWithSlots();
}