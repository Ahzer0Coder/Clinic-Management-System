using Datastructure_project.Services;
using System.Windows;
using Datastructure_project.DataStructures;



namespace Datastructure_project;

public partial class App : Application
{

        public static PatientService Patients { get; } = new PatientService();
    
}
