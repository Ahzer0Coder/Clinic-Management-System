using Datastructure_project.Models;
using Microsoft.Win32;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Datastructure_project.Views;

public partial class ReportsView : UserControl
{
    public ReportsView()
    {
        InitializeComponent();
        ShowReport();
    }

    private void Refresh_Click(object sender, RoutedEventArgs e)
    {
        ShowReport();
    }

    private void ShowReport()
    {
        int emergencyAppointments = 0;
        int futureAppointments = 0;

        for (int i = 0; i < App.Data.Appointments.Count; i++)
        {
            Appointment appointment = App.Data.Appointments[i];

            if (appointment.Priority == Priority.طارئ)
            {
                emergencyAppointments++;
            }

            if (appointment.Date.Date >= DateTime.Today)
            {
                futureAppointments++;
            }
        }

        PatientCard.Value = App.Data.Patients.Count.ToString();
        EmergencyCard.Value = emergencyAppointments.ToString();
        VisitCard.Value = App.Data.Visits.Count.ToString();
        AppointmentCard.Value = futureAppointments.ToString();

        ShowPriorityTable();
        ShowVisitChart();
    }

    private void ShowPriorityTable()
    {
        List<PriorityReport> reportRows = new List<PriorityReport>();
        Priority[] priorities = { Priority.طارئ, Priority.محجوز, Priority.عادي };
        int total = App.Data.Appointments.Count;

        for (int i = 0; i < priorities.Length; i++)
        {
            int count = 0;

            for (int j = 0; j < App.Data.Appointments.Count; j++)
            {
                if (App.Data.Appointments[j].Priority == priorities[i])
                {
                    count++;
                }
            }

            PriorityReport row = new PriorityReport();
            row.Priority = priorities[i];
            row.Count = count;

            if (total > 0)
            {
                row.Percent = (count * 100 / total).ToString() + "%";
            }

            reportRows.Add(row);
        }

        StatsGrid.ItemsSource = reportRows;
    }

    private void ShowVisitChart()
    {
        ChartHost.Children.Clear();
        int[] dailyCounts = new int[7];
        int largestCount = 1;

        for (int dayIndex = 0; dayIndex < 7; dayIndex++)
        {
            DateTime day = DateTime.Today.AddDays(dayIndex - 6);

            for (int visitIndex = 0; visitIndex < App.Data.Visits.Count; visitIndex++)
            {
                if (App.Data.Visits[visitIndex].Date.Date == day.Date)
                {
                    dailyCounts[dayIndex]++;
                }
            }

            if (dailyCounts[dayIndex] > largestCount)
            {
                largestCount = dailyCounts[dayIndex];
            }
        }

        for (int dayIndex = 0; dayIndex < 7; dayIndex++)
        {
            DateTime day = DateTime.Today.AddDays(dayIndex - 6);
            StackPanel column = new StackPanel();
            column.VerticalAlignment = VerticalAlignment.Bottom;
            column.Margin = new Thickness(5);

            TextBlock countText = new TextBlock();
            countText.Text = dailyCounts[dayIndex].ToString();
            countText.HorizontalAlignment = HorizontalAlignment.Center;

            Border bar = new Border();
            bar.Height = Math.Max(4, 100.0 * dailyCounts[dayIndex] / largestCount);
            bar.Background = Brushes.Teal;
            bar.CornerRadius = new CornerRadius(5);
            bar.Margin = new Thickness(4);

            TextBlock dateText = new TextBlock();
            dateText.Text = day.ToString("dd/MM");
            dateText.HorizontalAlignment = HorizontalAlignment.Center;

            column.Children.Add(countText);
            column.Children.Add(bar);
            column.Children.Add(dateText);
            ChartHost.Children.Add(column);
        }
    }

    private void Export_Click(object sender, RoutedEventArgs e)
    {
        SaveFileDialog dialog = new SaveFileDialog();
        dialog.Filter = "CSV file (*.csv)|*.csv";
        dialog.FileName = "clinic-report.csv";

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        int emergencyAppointments = 0;

        for (int i = 0; i < App.Data.Appointments.Count; i++)
        {
            if (App.Data.Appointments[i].Priority == Priority.طارئ)
            {
                emergencyAppointments++;
            }
        }

        List<string> lines = new List<string>();
        lines.Add("Type,Count");
        lines.Add("Patients," + App.Data.Patients.Count);
        lines.Add("Appointments," + App.Data.Appointments.Count);
        lines.Add("Visits," + App.Data.Visits.Count);
        lines.Add("EmergencyAppointments," + emergencyAppointments);

        File.WriteAllLines(dialog.FileName, lines, new UTF8Encoding(true));
        MessageBox.Show("تم حفظ التقرير.");
    }
}
