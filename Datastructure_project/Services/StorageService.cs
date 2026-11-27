using System.Globalization;
using System.IO;
using Datastructure_project.Models;

namespace Datastructure_project.Services;

// الحفظ في ملفات نصية عادية. كل سطر = سجل واحد، والحقول بينها علامة |
// مثال سطر في patients.txt:  29801011234567|أحمد علي|25|01012345678
public class StorageService
{
    // الملفات بتتحفظ في AppData عشان متتمسحش لما تعمل Build
    private string folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ClinicSystem");

    // شكل التاريخ في الملف
    private string dateFormat = "yyyy-MM-dd HH:mm:ss";

    // ---------------------------------------------------------------
    //                           القراءة
    // ---------------------------------------------------------------

    public ClinicData Load()
    {
        ClinicData data = new ClinicData();

        LoadPatients(data);
        LoadAppointments(data);
        LoadVisits(data);
        LoadQueue(data);
        LoadCurrentPatient(data);

        return data;
    }

    private void LoadPatients(ClinicData data)
    {
        List<string[]> rows = ReadRows("patients.txt", 4);

        for (int i = 0; i < rows.Count; i++)
        {
            try
            {
                string[] row = rows[i];

                Patient patient = new Patient();
                patient.NationalId = Restore(row[0]);
                patient.Name = Restore(row[1]);
                patient.Age = int.Parse(row[2]);
                patient.Phone = Restore(row[3]);
                data.Patients.Add(patient);
            }
            catch
            {
                BackupFile("patients.txt");
            }
        }
    }

    private void LoadAppointments(ClinicData data)
    {
        List<string[]> rows = ReadRows("appointments.txt", 7);

        for (int i = 0; i < rows.Count; i++)
        {
            try
            {
                string[] row = rows[i];

                Appointment appointment = new Appointment();
                appointment.Id = row[0];
                appointment.NationalId = Restore(row[1]);
                appointment.Patient = Restore(row[2]);
                appointment.Doctor = Restore(row[3]);
                appointment.Date = ReadDate(row[4]);
                appointment.Time = row[5];
                appointment.Priority = (Priority)int.Parse(row[6]);
                data.Appointments.Add(appointment);
            }
            catch
            {
                BackupFile("appointments.txt");
            }
        }
    }

    private void LoadVisits(ClinicData data)
    {
        List<string[]> rows = ReadRows("visits.txt", 4);

        for (int i = 0; i < rows.Count; i++)
        {
            try
            {
                string[] row = rows[i];

                Visit visit = new Visit();
                visit.NationalId = Restore(row[0]);
                visit.Date = ReadDate(row[1]);
                visit.Diagnosis = Restore(row[2]);
                visit.Treatment = Restore(row[3]);
                data.Visits.Add(visit);
            }
            catch
            {
                BackupFile("visits.txt");
            }
        }
    }

    private void LoadQueue(ClinicData data)
    {
        List<string[]> rows = ReadRows("queue.txt", 4);

        for (int i = 0; i < rows.Count; i++)
        {
            try
            {
                data.WaitingQueue.Add(ReadQueueEntry(rows[i]));
            }
            catch
            {
                BackupFile("queue.txt");
            }
        }
    }

    // المريض اللي عند الدكتور (سطر واحد أو ملف فاضي)
    private void LoadCurrentPatient(ClinicData data)
    {
        List<string[]> rows = ReadRows("current.txt", 4);

        if (rows.Count > 0)
        {
            try
            {
                data.CurrentPatient = ReadQueueEntry(rows[0]);
            }
            catch
            {
                BackupFile("current.txt");
            }
        }
    }

    private QueueEntry ReadQueueEntry(string[] row)
    {
        QueueEntry entry = new QueueEntry();
        entry.NationalId = Restore(row[0]);
        entry.PatientName = Restore(row[1]);
        entry.Priority = (Priority)int.Parse(row[2]);
        entry.ArrivalTime = ReadDate(row[3]);
        return entry;
    }

    // بتقرا ملف وتقسم كل سطر على |  (والسطر اللي عدد حقوله غلط بيتتجاهل)
    private List<string[]> ReadRows(string fileName, int columnCount)
    {
        List<string[]> rows = new List<string[]>();
        string filePath = Path.Combine(folder, fileName);

        if (!File.Exists(filePath))
        {
            return rows;
        }

        string[] lines = File.ReadAllLines(filePath);

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Trim() == "")
            {
                continue;
            }

            string[] parts = lines[i].Split('|');

            if (parts.Length == columnCount)
            {
                rows.Add(parts);
            }
            else
            {
                BackupFile(fileName);
            }
        }

        return rows;
    }

    // لو لقينا سطر بايظ، بنحتفظ بنسخة من الملف قبل ما البرنامج يكتب فوقه
    private void BackupFile(string fileName)
    {
        string filePath = Path.Combine(folder, fileName);

        if (File.Exists(filePath))
        {
            File.Copy(filePath, filePath + ".broken", true);
        }
    }

    // ---------------------------------------------------------------
    //                            الكتابة
    // ---------------------------------------------------------------

    public void Save(ClinicData data)
    {
        Directory.CreateDirectory(folder);

        List<string> lines = new List<string>();

        for (int i = 0; i < data.Patients.Count; i++)
        {
            Patient p = data.Patients[i];
            lines.Add(Clean(p.NationalId) + "|" + Clean(p.Name) + "|" + p.Age + "|" + Clean(p.Phone));
        }
        SaveLines("patients.txt", lines);

        lines = new List<string>();
        for (int i = 0; i < data.Appointments.Count; i++)
        {
            Appointment a = data.Appointments[i];
            lines.Add(a.Id + "|" + Clean(a.NationalId) + "|" + Clean(a.Patient) + "|" + Clean(a.Doctor) + "|"
                      + WriteDate(a.Date) + "|" + a.Time + "|" + (int)a.Priority);
        }
        SaveLines("appointments.txt", lines);

        lines = new List<string>();
        for (int i = 0; i < data.Visits.Count; i++)
        {
            Visit v = data.Visits[i];
            lines.Add(Clean(v.NationalId) + "|" + WriteDate(v.Date) + "|" + Clean(v.Diagnosis) + "|" + Clean(v.Treatment));
        }
        SaveLines("visits.txt", lines);

        lines = new List<string>();
        for (int i = 0; i < data.WaitingQueue.Count; i++)
        {
            lines.Add(QueueEntryToLine(data.WaitingQueue[i]));
        }
        SaveLines("queue.txt", lines);

        lines = new List<string>();
        if (data.CurrentPatient != null)
        {
            lines.Add(QueueEntryToLine(data.CurrentPatient));
        }
        SaveLines("current.txt", lines);
    }

    private string QueueEntryToLine(QueueEntry entry)
    {
        return Clean(entry.NationalId) + "|" + Clean(entry.PatientName) + "|" + (int)entry.Priority + "|" + WriteDate(entry.ArrivalTime);
    }

    // بنكتب في ملف مؤقت الأول، وبعدين ننسخه مكان الأصلي (عشان الملف الأصلي ميبوظش لو حصل خطأ)
    private void SaveLines(string fileName, List<string> lines)
    {
        string filePath = Path.Combine(folder, fileName);
        string tempPath = filePath + ".tmp";

        File.WriteAllLines(tempPath, lines);
        File.Copy(tempPath, filePath, true);
        File.Delete(tempPath);
    }

    // ---------------------------------------------------------------
    //                        دوال مساعدة
    // ---------------------------------------------------------------

    private string WriteDate(DateTime date)
    {
        return date.ToString(dateFormat, CultureInfo.InvariantCulture);
    }

    private DateTime ReadDate(string text)
    {
        return DateTime.ParseExact(text, dateFormat, CultureInfo.InvariantCulture);
    }

    // الكلام الحر (زي التشخيص) ممكن يحتوي | أو سطر جديد وده هيبوظ الملف،
    // فبنبدلهم برموز قبل الحفظ ونرجعهم بعد القراءة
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

    // المريض اللي عند الدكتور دلوقتي (بيتحفظ عشان ميضيعش لو قفلت البرنامج)
    public QueueEntry? CurrentPatient { get; set; }
}
