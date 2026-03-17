using DoctorSlotsSync.Api.Application.Interfaces;
using DoctorSlotsSync.Api.Application.UseCases;
using DoctorSlotsSync.Api.Infrastructure.ExternalServices;
using DoctorSlotsSync.Api.Persistence.DbContext;
using DoctorSlotsSync.Api.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>( options =>
    options.UseInMemoryDatabase("DoctorsDb"));

// 🔥 SOLO Fake (JSON)
builder.Services.AddScoped<IDoctorApiClient, FakeDoctorApiClient>();

builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<ISlotRepository, SlotRepository>();
builder.Services.AddScoped<SyncDoctorSlotsUseCase>();
builder.Services.AddScoped<JsonDoctorReader>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();