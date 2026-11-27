using Datastructure_project.Models;
using System.Windows;
using System.Windows.Controls;

namespace Datastructure_project.Views;

public partial class PatientsView : UserControl
{
    public PatientsView()
    {
        InitializeComponent();
        ShowPatients();
    }

    private void ShowPatients()
    {
        List<Patient> allPatients = App.Patients.GetPatients();
        List<Patient> shownPatients = new List<Patient>();
        string searchText = SearchBox.Text.Trim();

        for (int i = 0; i < allPatients.Count; i++)
        {
            Patient patient = allPatients[i];

            if (searchText == "" || patient.Name.Contains(searchText) || patient.NationalId.Contains(searchText))
            {
                shownPatients.Add(patient);
            }
        }

        PatientsGrid.ItemsSource = shownPatients;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        int age;

        if (!int.TryParse(AgeBox.Text, out age))
        {
            MessageBox.Show("اكتب السن بشكل صحيح.");
            return;
        }

        Patient patient = new Patient();
        patient.NationalId = NationalIdBox.Text.Trim();
        patient.Name = NameBox.Text.Trim();
        patient.Age = age;
        patient.Phone = PhoneBox.Text.Trim();

        if (App.Patients.AddPatient(patient))
        {
            App.Save();
            ClearBoxes();
        }
        else
        {
            MessageBox.Show("تأكد من البيانات. الرقم القومي لا يمكن تكراره.");
        }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        Patient? patient = PatientsGrid.SelectedItem as Patient;

        if (patient == null)
        {
            patient = App.Patients.FindPatient(NationalIdBox.Text.Trim());
        }

        if (patient == null)
        {
            MessageBox.Show("اختر مريضًا من الجدول أو اكتب رقمه القومي.");
            return;
        }

        App.Patients.DeletePatient(patient.NationalId);
        App.Save();
        ClearBoxes();
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        ShowPatients();
    }

    private void Search_Click(object sender, RoutedEventArgs e)
    {
        ShowPatients();
    }

    private void New_Click(object sender, RoutedEventArgs e)
    {
        ClearBoxes();
    }

    private void ClearBoxes()
    {
        NationalIdBox.Clear();
        NameBox.Clear();
        AgeBox.Clear();
        PhoneBox.Clear();
        ShowPatients();
    }
}
