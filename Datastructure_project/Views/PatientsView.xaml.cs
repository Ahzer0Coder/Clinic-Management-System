using Datastructure_project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Datastructure_project.Views
{
    /// <summary>
    /// Interaction logic for UserControl1.xaml
    /// </summary>
    public partial class PatientsView : UserControl
    {
        public PatientsView()
        {
            InitializeComponent();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var patient = new Patient
            {
                NationalId = NationalIdBox.Text.Trim(),
                Name = NameBox.Text.Trim(),
                Age = int.Parse(AgeBox.Text),
                Phone = PhoneBox.Text.Trim()
            };

            App.Patients.AddPatient(patient);

            PatientsGrid.ItemsSource = null;
            PatientsGrid.ItemsSource = App.Patients.GetAllPatients();
        }
    }
}
