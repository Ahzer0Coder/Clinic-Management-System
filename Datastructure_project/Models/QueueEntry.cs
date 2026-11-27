namespace Datastructure_project.Models;

public class QueueEntry
{
    public string NationalId { get; set; } = "";
    public string PatientName { get; set; } = "";
    public Priority Priority { get; set; }
    public DateTime ArrivalTime { get; set; } = DateTime.Now;

    public string ArrivalText
    {
        get { return ArrivalTime.ToString("HH:mm"); }
    }
}
