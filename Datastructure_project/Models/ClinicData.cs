namespace Datastructure_project.Models;

public class ClinicData
{
    public List<Patient> Patients { get; set; } = new List<Patient>();
    public List<Appointment> Appointments { get; set; } = new List<Appointment>();
    public List<Visit> Visits { get; set; } = new List<Visit>();
    public List<QueueEntry> WaitingQueue { get; set; } = new List<QueueEntry>();
    public QueueEntry? CurrentPatient { get; set; }
}
