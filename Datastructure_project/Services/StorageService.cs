using System.Globalization;
using System.IO;
using Datastructure_project.Models;

namespace Datastructure_project.Services;

// الحفظ في ملفات نصية عادية. كل سطر = سجل واحد، والحقول بينها علامة |
// مثال سطر في patients.txt:  29801011234567|أحمد علي|25|01012345678
public class StorageService
{
    private string folder = "";

    private string dateFormat = "yyyy-MM-dd HH:mm:ss";

    public StorageService()
    {
        folder = FindDataFolder();
    }

    private string FindDataFolder()
    {
        DirectoryInfo? current = new DirectoryInfo(AppContext.BaseDirectory);

        while (current != null)
        {
            if (File.Exists(Path.Combine(current.FullName, "Datastructure_project.csproj")))
            {
                return Path.Combine(current.FullName, "DATA");
            }

            current = current.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, "DATA");
    }
    public ClinicData Load()
    {
        ClinicData data = new ClinicData();

        foreach (string line in ReadLines("patients.txt"))
        {
            string[] f = line.Split('|');
            if (f.Length != 4) continue;

            Patient patient = new Patient();
            patient.NationalId = Restore(f[0]);
            patient.Name = Restore(f[1]);
            patient.Age = int.Parse(f[2]);
            patient.Phone = Restore(f[3]);
            data.Patients.Add(patient);
        }

        foreach (string line in ReadLines("appointments.txt"))
        {
            string[] f = line.Split('|');
            if (f.Length != 7) continue;

            Appointment appointment = new Appointment();
            appointment.Id = f[0];
            appointment.NationalId = Restore(f[1]);
            appointment.Patient = Restore(f[2]);
            appointment.Doctor = Restore(f[3]);
            appointment.Date = ReadDate(f[4]);
            appointment.Time = f[5];
            appointment.Priority = (Priority)int.Parse(f[6]);
            data.Appointments.Add(appointment);
        }

        foreach (string line in ReadLines("visits.txt"))
        {
            string[] f = line.Split('|');
            if (f.Length != 4) continue;

            Visit visit = new Visit();
            visit.NationalId = Restore(f[0]);
            visit.Date = ReadDate(f[1]);
            visit.Diagnosis = Restore(f[2]);
            visit.Treatment = Restore(f[3]);
            data.Visits.Add(visit);
        }

        foreach (string line in ReadLines("queue.txt"))
        {
            string[] f = line.Split('|');
            if (f.Length != 4) continue;

            data.WaitingQueue.Add(ReadQueueEntry(f));
        }

        foreach (string line in ReadLines("current.txt"))
        {
            string[] f = line.Split('|');
            if (f.Length != 4) continue;

            data.CurrentPatient = ReadQueueEntry(f);
        }

        return data;
    }

    private QueueEntry ReadQueueEntry(string[] f)
    {
        QueueEntry entry = new QueueEntry();
        entry.NationalId = Restore(f[0]);
        entry.PatientName = Restore(f[1]);
        entry.Priority = (Priority)int.Parse(f[2]);
        entry.ArrivalTime = ReadDate(f[3]);
        return entry;
    }

    private string[] ReadLines(string fileName)
    {
        string path = Path.Combine(folder, fileName);

        if (!File.Exists(path))
        {
            return new string[0];
        }

        return File.ReadAllLines(path);
    }

    public void Save(ClinicData data)
    {
        Directory.CreateDirectory(folder);

        List<string> lines = new List<string>();

        foreach (Patient p in data.Patients)
        {
            lines.Add(Clean(p.NationalId) + "|" + Clean(p.Name) + "|" + p.Age + "|" + Clean(p.Phone));
        }
        WriteLines("patients.txt", lines);

        lines = new List<string>();
        foreach (Appointment a in data.Appointments)
        {
            lines.Add(a.Id + "|" + Clean(a.NationalId) + "|" + Clean(a.Patient) + "|" + Clean(a.Doctor) + "|"
                      + WriteDate(a.Date) + "|" + a.Time + "|" + (int)a.Priority);
        }
        WriteLines("appointments.txt", lines);

        lines = new List<string>();
        foreach (Visit v in data.Visits)
        {
            lines.Add(Clean(v.NationalId) + "|" + WriteDate(v.Date) + "|" + Clean(v.Diagnosis) + "|" + Clean(v.Treatment));
        }
        WriteLines("visits.txt", lines);

        lines = new List<string>();
        foreach (QueueEntry entry in data.WaitingQueue)
        {
            lines.Add(QueueEntryToLine(entry));
        }
        WriteLines("queue.txt", lines);

        lines = new List<string>();
        if (data.CurrentPatient != null)
        {
            lines.Add(QueueEntryToLine(data.CurrentPatient));
        }
        WriteLines("current.txt", lines);
    }

    private string QueueEntryToLine(QueueEntry entry)
    {
        return Clean(entry.NationalId) + "|" + Clean(entry.PatientName) + "|" + (int)entry.Priority + "|" + WriteDate(entry.ArrivalTime);
    }

    private void WriteLines(string fileName, List<string> lines)
    {
        File.WriteAllLines(Path.Combine(folder, fileName), lines);
    }

    private string WriteDate(DateTime date)
    {
        return date.ToString(dateFormat, CultureInfo.InvariantCulture);
    }

    private DateTime ReadDate(string text)
    {
        return DateTime.ParseExact(text, dateFormat, CultureInfo.InvariantCulture);
    }

    private string Clean(string text)
    {
        text = text.Replace("\r\n", "[nl]");
        text = text.Replace("\n", "[nl]");
        text = text.Replace("|", "[bar]");
        return text;
    }

    private string Restore(string text)
    {
        text = text.Replace("[nl]", "\n");
        text = text.Replace("[bar]", "|");
        return text;
    }
}

public class ClinicData
{
    public List<Patient> Patients { get; set; } = new List<Patient>();
    public List<Appointment> Appointments { get; set; } = new List<Appointment>();
    public List<Visit> Visits { get; set; } = new List<Visit>();
    public List<QueueEntry> WaitingQueue { get; set; } = new List<QueueEntry>();
    public QueueEntry? CurrentPatient { get; set; }
}
