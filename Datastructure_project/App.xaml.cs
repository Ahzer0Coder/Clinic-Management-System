using System.Windows;
using Datastructure_project.Models;
using Datastructure_project.Services;

namespace Datastructure_project;

public partial class App : Application
{
    public static ClinicData Data { get; private set; } = new();
    public static StorageService Storage { get; } = new();
    public static PatientService Patients { get; private set; } = new PatientService(new List<Patient>());
    public static AppointmentService Appointments { get; private set; } = new AppointmentService(new List<Appointment>());
    public static WaitingRoomService WaitingRoom { get; private set; } = new WaitingRoomService(new List<QueueEntry>());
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
