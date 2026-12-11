using System.Windows;
using Datastructure_project.Models;
using Datastructure_project.Services;

namespace Datastructure_project;

public partial class App : Application
{
<<<<<<< HEAD
    public static Services.ClinicData Data = new Services.ClinicData();
=======
    public static ClinicData Data = new ClinicData();
>>>>>>> master              
    public static PatientService Patients = new PatientService(Data.Patients);
    public static AppointmentService Appointments = new AppointmentService(Data.Appointments);
    public static WaitingRoomService WaitingRoom = new WaitingRoomService(Data.WaitingQueue);
}
