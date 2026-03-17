namespace DoctorSlotsSync.Api.Domain.Entities;

public class Doctor
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public bool HasError { get; private set; }

    private Doctor() { }

    public Doctor(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public void UpdateName(string name)
    {
        Name = Normalize(name);
        HasError = false;
    }

    public void MarkError() => HasError = true;

    private string Normalize(string fullName)
    {
        return System.Globalization.CultureInfo
            .CurrentCulture.TextInfo
            .ToTitleCase(fullName.ToLower());
    }

    public List<Slot> Slots { get; private set; } = new();
}