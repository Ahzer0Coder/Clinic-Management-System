using Datastructure_project.Models;
using Datastructure_project.Services;
using System.Windows;
using System.Windows.Controls;

namespace Datastructure_project.Views;

public partial class ReceptionView : UserControl
{
    public ReceptionView()
    {
        InitializeComponent();
        RefreshReception();
    }

    private void RefreshReception()
    {
        List<Patient> patients = App.Patients.GetPatients();
        PatientBox.ItemsSource = patients;

        List<QueueEntry> queue = App.WaitingRoom.GetQueueInOrder();
        QueueGrid.ItemsSource = queue;
        WaitingCard.Value = queue.Count.ToString();

        int emergencyCount = 0;
        for (int i = 0; i < queue.Count; i++)
        {
            if (queue[i].Priority == Priority.طارئ)
            {
                emergencyCount++;
            }
        }

        EmergencyCard.Value = emergencyCount.ToString();
        ShowAppointmentPriority();
    }

    private void Patient_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ShowAppointmentPriority();
    }

    private void ShowAppointmentPriority()
    {
        Patient? patient = PatientBox.SelectedItem as Patient;

        if (patient == null)
        {
            PriorityText.Text = "اختر مريضًا لعرض أولوية موعده.";
            return;
        }

        Appointment? appointment = App.Appointments.GetTodayAppointment(patient.NationalId);

        if (appointment == null)
        {
            PriorityText.Text = "لا يوجد موعد للمريض اليوم.";
        }
        else
        {
            PriorityText.Text = "أولوية الموعد: " + appointment.Priority + " - الساعة: " + appointment.Time;
        }
    }

    private void CheckIn_Click(object sender, RoutedEventArgs e)
    {
        Patient? patient = PatientBox.SelectedItem as Patient;

        if (patient == null)
        {
            MessageBox.Show("اختر مريضًا أولًا.");
            return;
        }

        if (App.Data.CurrentPatient != null && App.Data.CurrentPatient.NationalId == patient.NationalId)
        {
            MessageBox.Show("المريض عند الطبيب الآن.");
            return;
        }

        Appointment? appointment = App.Appointments.GetTodayAppointment(patient.NationalId);

        if (appointment == null)
        {
            MessageBox.Show("لا يوجد للمريض موعد اليوم.");
            return;
        }

        if (!App.WaitingRoom.AddPatientToQueue(patient, appointment.Priority))
        {
            MessageBox.Show("المريض موجود بالفعل في قائمة الانتظار.");
            return;
        }

        FileService.SaveData(App.Data);
        RefreshReception();
    }

    private void RemoveSelected_Click(object sender, RoutedEventArgs e)
    {
        QueueEntry? entry = QueueGrid.SelectedItem as QueueEntry;

        if (entry == null)
        {
            MessageBox.Show("اختر مريضًا من قائمة الانتظار.");
            return;
        }

        App.WaitingRoom.RemovePatientFromQueue(entry.NationalId);
        FileService.SaveData(App.Data);
        RefreshReception();
    }
}
