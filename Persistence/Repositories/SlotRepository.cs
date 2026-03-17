using DoctorSlotsSync.Api.Application.Interfaces;
using DoctorSlotsSync.Api.Domain.Entities;
using DoctorSlotsSync.Api.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace DoctorSlotsSync.Api.Persistence.Repositories;

public class SlotRepository : ISlotRepository
{
    private readonly AppDbContext _context;

    public SlotRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Slot?> GetByDoctorAndStart(int doctorId, DateTime start)
    {
        return await _context.Slots
            .FirstOrDefaultAsync(s =>
                s.DoctorId == doctorId &&
                s.Start == start);
    }

    public async Task AddAsync(Slot slot)
    {
        await _context.Slots.AddAsync(slot);
    }
}