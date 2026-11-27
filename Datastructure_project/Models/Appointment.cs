namespace Datastructure_project.Models;

public class Appointment
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string NationalId { get; set; } = "";
    public string Patient { get; set; } = "";
    public string Doctor { get; set; } = "";
    public DateTime Date { get; set; }
    public string Time { get; set; } = "";
    public Priority Priority { get; set; }

    public string PriorityName
    {
        get { return Priority.ToString(); }
    }
}
