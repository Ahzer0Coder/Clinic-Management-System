namespace Datastructure_project.Models;

public class Visit
{
    public string NationalId { get; set; } = "";
    public DateTime Date { get; set; } = DateTime.Now;
    public string Diagnosis { get; set; } = "";
    public string Treatment { get; set; } = "";
}
