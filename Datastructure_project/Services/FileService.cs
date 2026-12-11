using System.Globalization;
using System.IO;
using Datastructure_project.Models;

namespace Datastructure_project.Services;

public class FileService
{
    private static string dataFolder = GetDataFolder();
    private static string GetDataFolder()
    {
        DirectoryInfo? folder = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);

        while (folder != null)
        {
            if (File.Exists(Path.Combine(folder.FullName, "Datastructure_project.csproj")))
            {
                return Path.Combine(folder.FullName, "DATA");
            }

            folder = folder.Parent;
        }

        return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DATA");
    }

    public static void SaveData(ClinicData data)
    {
        Directory.CreateDirectory(dataFolder);

        List<string> patientLines = new List<string>();
        for (int i = 0; i < data.Patients.Count; i++)
        {
            Patient p = data.Patients[i];
            patientLines.Add(Clean(p.NationalId) + "|" + Clean(p.Name) + "|" + p.Age + "|" + Clean(p.Phone));
        }

        List<string> appointmentLines = new List<string>();
        for (int i = 0; i < data.Appointments.Count; i++)
        {
            Appointment a = data.Appointments[i];
            appointmentLines.Add(a.Id + "|" + Clean(a.NationalId) + "|" + Clean(a.Patient) + "|" + Clean(a.Doctor) + "|" +
                                 DateToText(a.Date) + "|" + a.Time + "|" + (int)a.Priority);
        }

        List<string> visitLines = new List<string>();
        for (int i = 0; i < data.Visits.Count; i++)
        {
            Visit v = data.Visits[i];
            visitLines.Add(Clean(v.NationalId) + "|" + DateToText(v.Date) + "|" + Clean(v.Diagnosis) + "|" + Clean(v.Treatment));
        }

        List<string> queueLines = new List<string>();
        for (int i = 0; i < data.WaitingQueue.Count; i++)
        {
            queueLines.Add(QueueEntryToLine(data.WaitingQueue[i]));
        }

        List<string> currentLines = new List<string>();
        if (data.CurrentPatient != null)
        {
            currentLines.Add(QueueEntryToLine(data.CurrentPatient));
        }

        File.WriteAllLines(Path.Combine(dataFolder, "patients.txt"), patientLines);
        File.WriteAllLines(Path.Combine(dataFolder, "appointments.txt"), appointmentLines);
        File.WriteAllLines(Path.Combine(dataFolder, "visits.txt"), visitLines);
        File.WriteAllLines(Path.Combine(dataFolder, "queue.txt"), queueLines);
        File.WriteAllLines(Path.Combine(dataFolder, "current.txt"), currentLines);
    }

    public static ClinicData LoadData()
    {
        ClinicData data = new ClinicData();

        string[] patientLines = ReadLines("patients.txt");
        for (int i = 0; i < patientLines.Length; i++)
        {
            string[] parts = patientLines[i].Split('|');

            Patient p = new Patient();
            p.NationalId = parts[0];
            p.Name = parts[1];
            p.Age = int.Parse(parts[2]);
            p.Phone = parts[3];
            data.Patients.Add(p);
        }

        string[] appointmentLines = ReadLines("appointments.txt");
        for (int i = 0; i < appointmentLines.Length; i++)
        {
            string[] parts = appointmentLines[i].Split('|');

            Appointment a = new Appointment();
            a.Id = parts[0];
            a.NationalId = parts[1];
            a.Patient = parts[2];
            a.Doctor = parts[3];
            a.Date = TextToDate(parts[4]);
            a.Time = parts[5];
            a.Priority = (Priority)int.Parse(parts[6]);
            data.Appointments.Add(a);
        }

        string[] visitLines = ReadLines("visits.txt");
        for (int i = 0; i < visitLines.Length; i++)
        {
            string[] parts = visitLines[i].Split('|');

            Visit v = new Visit();
            v.NationalId = parts[0];
            v.Date = TextToDate(parts[1]);
            v.Diagnosis = parts[2];
            v.Treatment = parts[3];
            data.Visits.Add(v);
        }

        string[] queueLines = ReadLines("queue.txt");
        for (int i = 0; i < queueLines.Length; i++)
        {
            data.WaitingQueue.Add(LineToQueueEntry(queueLines[i]));
        }

        string[] currentLines = ReadLines("current.txt");
        if (currentLines.Length > 0)
        {
            data.CurrentPatient = LineToQueueEntry(currentLines[0]);
        }

        return data;
    }

    private static string[] ReadLines(string fileName)
    {
        string path = Path.Combine(dataFolder, fileName);

        if (!File.Exists(path))
        {
            return new string[0];
        }

        return File.ReadAllLines(path);
    }

    private static string QueueEntryToLine(QueueEntry entry)
    {
        return Clean(entry.NationalId) + "|" + Clean(entry.PatientName) + "|" +
               (int)entry.Priority + "|" + DateToText(entry.ArrivalTime);
    }

    private static QueueEntry LineToQueueEntry(string line)
    {
        string[] parts = line.Split('|');

        QueueEntry entry = new QueueEntry();
        entry.NationalId = parts[0];
        entry.PatientName = parts[1];
        entry.Priority = (Priority)int.Parse(parts[2]);
        entry.ArrivalTime = TextToDate(parts[3]);
        return entry;
    }

    private static string Clean(string text)
    {
        return text.Replace("|", "/").Replace("\r", " ").Replace("\n", " ");
    }
    private static string DateToText(DateTime date)
    {
        return date.ToString("o", CultureInfo.InvariantCulture);
    }

    private static DateTime TextToDate(string text)
    {
        return DateTime.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
    }
}
