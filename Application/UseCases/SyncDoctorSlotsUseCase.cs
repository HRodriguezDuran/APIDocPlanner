using DoctorSlotsSync.Api.Application.Interfaces;
using DoctorSlotsSync.Api.Domain.Entities;
using DoctorSlotsSync.Api.Dtos;
using DoctorSlotsSync.Api.DTOs;
using DoctorSlotsSync.Api.Persistence.Repositories;

namespace DoctorSlotsSync.Api.Application.UseCases;

public class SyncDoctorSlotsUseCase
{
    private readonly IDoctorRepository _doctorRepo;
    private readonly ISlotRepository _slotRepo;
    private readonly IDoctorApiClient _api;
    private readonly JsonDoctorReader _jsonReader;
    public SyncDoctorSlotsUseCase(
        IDoctorRepository doctorRepo,
        ISlotRepository slotRepo,
        IDoctorApiClient api,
        JsonDoctorReader jsonReader)
    {
        _doctorRepo = doctorRepo;
        _slotRepo = slotRepo;
        _api = api;
        _jsonReader = jsonReader;
    }

    public async Task Execute()
    {
        var doctors = await _api.GetDoctors();

        foreach (var dto in doctors)
        {
            var doctor = await _doctorRepo.GetByIdAsync(dto.Id)
                         ?? new Doctor(dto.Id, dto.Name);

            doctor.UpdateName(dto.Name);

            try
            {
                var slots = await _api.GetSlots(dto.Id);

                foreach (var s in slots)
                {
                    var existing = await _slotRepo
                        .GetByDoctorAndStart(dto.Id, s.Start);

                    if (existing == null)
                    {
                        await _slotRepo.AddAsync(
                            new Slot(dto.Id, s.Start, s.End)
                        );
                    }
                    else if (existing.IsStale())
                    {
                        existing.UpdateEnd(s.End);
                    }
                }
            }
            catch
            {
                doctor.MarkError();
            }

            await _doctorRepo.UpdateAsync(doctor);
        }
    }

    //public async Task<List<DoctorResponseDto>> GetDoctors()
    //{
    //    var doctors = await _doctorRepo.GetAllWithSlots();

    //    return doctors.Select(d => new DoctorResponseDto
    //    {
    //        Id = d.Id,
    //        Name = d.Name,
    //        HasError = d.HasError,
    //        Slots = d.Slots.Select(s => new SlotDto
    //        {
    //            Start = s.Start,
    //            End = s.End
    //        }).ToList()
    //    }).ToList();
    //}

    public async Task<List<DoctorResponseDto>> GetDoctors()
    {
        var doctors = await _jsonReader.GetDoctors();

        return doctors.Select(d => new DoctorResponseDto
        {
            Id = d.Id,
            Name = d.Name,
            HasError = false,
            Slots = new List<SlotDto>()
        }).ToList();
    }

}