using Datastructure_project.Models;
using Datastructure_project.Services;
using Datastructure_project.Views;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;

namespace Datastructure_project
{   

    public partial class MainWindow : Window
    {
        private readonly Dictionary<string, UserControl> _views = new();

        public MainWindow()
        {
            InitializeComponent();
            Show("Reception");
        }
     

        private void Nav_Checked(object sender, RoutedEventArgs e)
        {
            if (Host == null) return;
            Show((string)((RadioButton)sender).Tag);
        }

        private void Show(string key)
        {
            if (!_views.TryGetValue(key, out var view))
            {
                view = key switch
                {
                    "Patients" => new PatientsView(),
                    "Appointments" => new AppointmentsView(),
                    "Doctor" => new DoctorView(),
                    "Reports" => new ReportsView(),
                    _ => new ReceptionView()
                };
                _views[key] = view;
            }
            Host.Content = view;
        }
    }
}
