using Datastructure_project.Models;
using Datastructure_project.Services;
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
        // بنعمل نسخة جديدة من القائمة عشان الجدول يتحدث صح بعد الحجز والتعديل
        List<Appointment> allAppointments = App.Appointments.GetAppointments();
        ApptGrid.ItemsSource = new List<Appointment>(allAppointments);
        AppointmentCountText.Text = allAppointments.Count.ToString();
    }

    // لما تختار موعد من الجدول بيتكتب في الخانات عشان تعدله بسهولة
    private void ApptGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Appointment? appointment = ApptGrid.SelectedItem as Appointment;

        if (appointment == null)
        {
            return;
        }

        PatientIdBox.Text = appointment.NationalId;
        DateBox.SelectedDate = appointment.Date;
        TimeBox.Text = appointment.Time;

        if (appointment.Priority == Priority.محجوز)
        {
            PriorityBox.SelectedIndex = 1;
        }
        else if (appointment.Priority == Priority.طارئ)
        {
            PriorityBox.SelectedIndex = 2;
        }
        else
        {
            PriorityBox.SelectedIndex = 0;
        }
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
        if (!TimeSpan.TryParse(TimeBox.Text.Trim(), out time) || time.Days != 0 || time.TotalHours < 0 || time.TotalHours >= 24)
        {
            MessageBox.Show("اكتب الوقت مثل 11:30.");
            return null;
        }

        Appointment appointment = new Appointment();
        appointment.Id = id;
        appointment.NationalId = patient.NationalId;
        appointment.Patient = patient.Name;
        appointment.Doctor = "";
        appointment.Date = DateBox.SelectedDate.Value;

        // بنكتب الوقت دايمًا بنفس الشكل (09:30) عشان المقارنة بين الأوقات تبقى صح
        appointment.Time = time.ToString(@"hh\:mm");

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

        FileService.SaveData(App.Data);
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

        FileService.SaveData(App.Data);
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
        FileService.SaveData(App.Data);
        ShowAppointments();
    }
}
