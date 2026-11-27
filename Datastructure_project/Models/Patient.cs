namespace Datastructure_project.Models;

public class Patient
{
    public string NationalId { get; set; } = "";
    public string Name { get; set; } = "";
    public int Age { get; set; }
    public string Phone { get; set; } = "";

    public string DisplayName
    {
        get { return Name + " - " + NationalId; }
    }
}
