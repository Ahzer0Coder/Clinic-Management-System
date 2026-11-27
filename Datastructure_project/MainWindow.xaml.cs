using Datastructure_project.Views; 
using System.Windows;
using System.Windows.Controls;

namespace Datastructure_project;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Show("Patients");
    }

    private void Nav_Checked(object sender, RoutedEventArgs e)
    {
        RadioButton button = (RadioButton)sender;
        string pageName = button.Tag.ToString() ?? "Patients";

        if (Host == null)
            return;

        Show(pageName);
    }

    private void Show(string pageName)
    {
        UserControl view;

        if (pageName == "Appointments")
        {
            view = new AppointmentsView();
        }
        else if (pageName == "Reception")
        {
            view = new ReceptionView();
        }
        else if (pageName == "Doctor")
        {
            view = new DoctorView();
        }
        else if (pageName == "Reports")
        {
            view = new ReportsView();
        }
        else
        {
            view = new PatientsView();
        }

        Host.Content = view;
    }
}
