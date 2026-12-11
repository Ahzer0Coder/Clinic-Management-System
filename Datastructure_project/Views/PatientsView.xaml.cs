using Datastructure_project.Models;
using Datastructure_project.Services;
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

    // بترجع true لو النص كله أرقام
    private bool OnlyDigits(string text)
    {
        for (int i = 0; i < text.Length; i++)
        {
            if (!char.IsDigit(text[i]))
            {
                return false;
            }
        }

        return true;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        string nationalId = NationalIdBox.Text.Trim();
        string phone = PhoneBox.Text.Trim();
        int age;

        // الرقم القومي المصري 14 رقم (غيّر الرقم 14 لو محتاج)
        if (nationalId.Length != 14 || !OnlyDigits(nationalId))
        {
            MessageBox.Show("الرقم القومي لازم يكون 14 رقم.");
            return;
        }

        if (NameBox.Text.Trim() == "")
        {
            MessageBox.Show("اكتب اسم المريض.");
            return;
        }

        if (!int.TryParse(AgeBox.Text, out age) || age < 1 || age > 120)
        {
            MessageBox.Show("اكتب السن بشكل صحيح (من 1 إلى 120).");
            return;
        }

        if (phone != "" && !OnlyDigits(phone))
        {
            MessageBox.Show("رقم الهاتف لازم يكون أرقام فقط.");
            return;
        }

        Patient patient = new Patient();
        patient.NationalId = nationalId;
        patient.Name = NameBox.Text.Trim();
        patient.Age = age;
        patient.Phone = phone;

        if (App.Patients.AddPatient(patient))
        {
            FileService.SaveData(App.Data);
            ClearBoxes();
        }
        else
        {
            MessageBox.Show("الرقم القومي مسجل قبل كده.");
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

        string id = patient.NationalId;

        if (App.Data.CurrentPatient != null && App.Data.CurrentPatient.NationalId == id)
        {
            MessageBox.Show("المريض عند الطبيب الآن. أنهِ الكشف أولًا.");
            return;
        }

        MessageBoxResult answer = MessageBox.Show(
            "هيتم حذف المريض ومواعيده وسجل زياراته. هل أنت متأكد؟",
            "تأكيد الحذف",
            MessageBoxButton.YesNo);

        if (answer != MessageBoxResult.Yes)
        {
            return;
        }

        App.Patients.DeletePatient(id);

        // نمسح بيانات المريض من باقي القوائم (من الآخر للأول عشان الحذف ميبوظش الترتيب)
        for (int i = App.Data.Appointments.Count - 1; i >= 0; i--)
        {
            if (App.Data.Appointments[i].NationalId == id)
            {
                App.Data.Appointments.RemoveAt(i);
            }
        }

        for (int i = App.Data.Visits.Count - 1; i >= 0; i--)
        {
            if (App.Data.Visits[i].NationalId == id)
            {
                App.Data.Visits.RemoveAt(i);
            }
        }

        App.WaitingRoom.RemovePatientFromQueue(id);
        FileService.SaveData(App.Data);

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
