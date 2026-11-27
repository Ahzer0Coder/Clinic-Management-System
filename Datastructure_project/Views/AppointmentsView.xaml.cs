using Datastructure_project.Models;
using System.Windows;
using System.Windows.Controls;

namespace Datastructure_project.Views;

public partial class AppointmentsView : UserControl
{
    public AppointmentsView()
    {
        InitializeComponent();
        DateBox.SelectedDate = DateTime.Today;
        ShowAppointments();
    }

    private void ShowAppointments()
    {
        ApptGrid.ItemsSource = App.Appointments.GetAppointments();
        AppointmentCountText.Text = App.Appointments.GetAppointments().Count.ToString();
    }

    private Appointment? ReadAppointment(string id)
    {
        Patient? patient = App.Patients.FindPatient(PatientIdBox.Text.Trim());

        if (patient == null)
        {
            MessageBox.Show("المريض غير مسجل.");
            return null;
        }

        if (DateBox.SelectedDate == null || DateBox.SelectedDate.Value.Date < DateTime.Today)
        {
            MessageBox.Show("اختر تاريخًا صحيحًا.");
            return null;
        }

        TimeSpan time;
        if (!TimeSpan.TryParse(TimeBox.Text, out time))
        {
            MessageBox.Show("اكتب الوقت مثل 11:30.");
            return null;
        }

        ComboBoxItem? doctorItem = DoctorBox.SelectedItem as ComboBoxItem;
        if (doctorItem == null)
        {
            MessageBox.Show("اختر طبيبًا.");
            return null;
        }

        Appointment appointment = new Appointment();
        appointment.Id = id;
        appointment.NationalId = patient.NationalId;
        appointment.Patient = patient.Name;
        appointment.Doctor = doctorItem.Content.ToString() ?? "";
        appointment.Date = DateBox.SelectedDate.Value;
        appointment.Time = TimeBox.Text.Trim();

        if (PriorityBox.SelectedIndex == 1)
        {
            appointment.Priority = Priority.محجوز;
        }
        else if (PriorityBox.SelectedIndex == 2)
        {
            appointment.Priority = Priority.طارئ;
        }
        else
        {
            appointment.Priority = Priority.عادي;
        }

        return appointment;
    }

    private void Book_Click(object sender, RoutedEventArgs e)
    {
        Appointment? appointment = ReadAppointment(Guid.NewGuid().ToString());

        if (appointment == null)
        {
            return;
        }

        if (!App.Appointments.AddAppointment(appointment))
        {
            MessageBox.Show("الطبيب لديه موعد آخر في الوقت نفسه.");
            return;
        }

        App.Save();
        ShowAppointments();
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        Appointment? selectedAppointment = ApptGrid.SelectedItem as Appointment;

        if (selectedAppointment == null)
        {
            MessageBox.Show("اختر موعدًا من الجدول أولًا.");
            return;
        }

        Appointment? changedAppointment = ReadAppointment(selectedAppointment.Id);

        if (changedAppointment == null)
        {
            return;
        }

        if (!App.Appointments.UpdateAppointment(changedAppointment))
        {
            MessageBox.Show("الطبيب لديه موعد آخر في الوقت نفسه.");
            return;
        }

        App.Save();
        ShowAppointments();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Appointment? appointment = ApptGrid.SelectedItem as Appointment;

        if (appointment == null)
        {
            MessageBox.Show("اختر موعدًا من الجدول.");
            return;
        }

        App.Appointments.DeleteAppointment(appointment.Id);
        App.Save();
        ShowAppointments();
    }
}
