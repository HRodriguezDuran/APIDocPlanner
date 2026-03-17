namespace DoctorSlotsSync.Api.Domain.Entities;

public class Slot
{
    public Doctor Doctor { get; set; }
    public int Id { get; private set; }
    public int DoctorId { get; private set; }
    public DateTime Start { get; private set; }
    public DateTime End { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Slot() { }

    public Slot(int doctorId, DateTime start, DateTime end)
    {
        DoctorId = doctorId;
        Start = start;
        End = end;
        CreatedAt = DateTime.UtcNow;
    }

    public bool IsStale()
        => CreatedAt < DateTime.UtcNow.AddMinutes(-5);

    public void UpdateEnd(DateTime end)
        => End = end;
}
