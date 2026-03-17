using DoctorSlotsSync.Api.Application.Interfaces;
using DoctorSlotsSync.Api.Domain.Entities;
using DoctorSlotsSync.Api.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace DoctorSlotsSync.Api.Persistence.Repositories;

public class DoctorRepository : IDoctorRepository
{
    private readonly AppDbContext _context;

    public DoctorRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Doctor?> GetByIdAsync(int id)
    {
        return await _context.Doctors.FindAsync(id);
    }

    public async Task AddAsync(Doctor doctor)
    {
        await _context.Doctors.AddAsync(doctor);
    }

    public Task UpdateAsync(Doctor doctor)
    {
        // EF ya trackea cambios automáticamente
        return Task.CompletedTask;
    }
    public async Task<List<Doctor>> GetAllWithSlots()
    {
        return await _context.Doctors
            .Include(d => d.Slots)
            .ToListAsync();
    }
}