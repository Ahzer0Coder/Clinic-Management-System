using System.Windows;
using Datastructure_project.Models;
using Datastructure_project.Services;

namespace Datastructure_project;

public partial class App : Application
{
    public static ClinicData Data = new ClinicData();
    public static StorageService Storage = new StorageService();
    public static PatientService Patients = new PatientService(new List<Patient>());
    public static AppointmentService Appointments = new AppointmentService(new List<Appointment>());
    public static WaitingRoomService WaitingRoom = new WaitingRoomService(new List<QueueEntry>());

    public static void Save()
    {
        Storage.Save(Data);
    }

    public App()
    {
        Data = Storage.Load();
        Patients = new PatientService(Data.Patients);
        Appointments = new AppointmentService(Data.Appointments);
        WaitingRoom = new WaitingRoomService(Data.WaitingQueue);
    }
}
