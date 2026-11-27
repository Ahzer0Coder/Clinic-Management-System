using System.IO;
using System.Text.Json;
using Datastructure_project.Models;

namespace Datastructure_project.Services;

public class StorageService
{
    private readonly string _path = Path.Combine(AppContext.BaseDirectory, "Data", "clinic.json");
    public ClinicData Load()
    {
        try { if (File.Exists(_path)) return JsonSerializer.Deserialize<ClinicData>(File.ReadAllText(_path)) ?? new(); } catch { }
        return new();
    }
    public void Save(ClinicData data)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        File.WriteAllText(_path, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
    }
}
public class ClinicData
{
    public List<Patient> Patients { get; set; } = new();
    public List<Appointment> Appointments { get; set; } = new();
    public List<Visit> Visits { get; set; } = new();
    public List<QueueEntry> WaitingQueue { get; set; } = new();
}
