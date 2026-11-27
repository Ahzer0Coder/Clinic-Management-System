using Datastructure_project.Models;
using System.Windows;
using System.Windows.Controls;

namespace Datastructure_project.Views;

public partial class DoctorView : UserControl
{
    public DoctorView()
    {
        InitializeComponent();
        ShowQueueInformation();
        ShowCurrentPatient();
    }

    private void ShowQueueInformation()
    {
        List<QueueEntry> queue = App.WaitingRoom.GetQueueInOrder();

        if (queue.Count == 0)
        {
            QueueInfoText.Text = "لا يوجد مرضى في الانتظار.";
        }
        else
        {
            QueueEntry nextPatient = queue[0];
            QueueInfoText.Text = "عدد المرضى في الانتظار: " + queue.Count + " - التالي: " + nextPatient.PatientName + " (" + nextPatient.Priority + ")";
        }
    }

    // بتعرض المريض الحالي (المحفوظ في App.Data) أو الرسالة الفاضية لو مفيش
    private void ShowCurrentPatient()
    {
        QueueEntry? patient = App.Data.CurrentPatient;

        if (patient == null)
        {
            CurrentPatientText.Text = "لا يوجد مريض مستدعى";
            CurrentPatientDetails.Text = "استدعِ المريض التالي من الطابور الذكي.";
            HistoryTitle.Text = "سجل زيارات المريض";
            HistoryGrid.ItemsSource = new List<Visit>();
            return;
        }

        CurrentPatientText.Text = patient.PatientName;
        CurrentPatientDetails.Text = "الرقم القومي: " + patient.NationalId +
                                     " - الأولوية: " + patient.Priority;
        ShowPatientVisits(patient);
    }

    private void CallNext_Click(object sender, RoutedEventArgs e)
    {
        if (App.Data.CurrentPatient != null)
        {
            MessageBox.Show("احفظ كشف المريض الحالي أولًا.");
            return;
        }

        QueueEntry? nextPatient = App.WaitingRoom.CallNextPatient();

        if (nextPatient == null)
        {
            MessageBox.Show("لا يوجد مريض في الطابور.");
            return;
        }

        App.Data.CurrentPatient = nextPatient;
        App.Save();
        ShowCurrentPatient();
        ShowQueueInformation();
    }

    private void ShowPatientVisits(QueueEntry patient)
    {
        List<Visit> patientVisits = new List<Visit>();

        for (int i = 0; i < App.Data.Visits.Count; i++)
        {
            Visit visit = App.Data.Visits[i];

            if (visit.NationalId == patient.NationalId)
            {
                patientVisits.Add(visit);
            }
        }

        HistoryTitle.Text = "سجل زيارات: " + patient.PatientName;
        HistoryGrid.ItemsSource = patientVisits;
    }

    private void SaveVisit_Click(object sender, RoutedEventArgs e)
    {
        QueueEntry? patient = App.Data.CurrentPatient;

        if (patient == null)
        {
            MessageBox.Show("استدعِ المريض التالي من الطابور أولًا.");
            return;
        }

        if (DiagnosisBox.Text.Trim() == "")
        {
            MessageBox.Show("اكتب التشخيص قبل الحفظ.");
            return;
        }

        Visit visit = new Visit();
        visit.NationalId = patient.NationalId;
        visit.Date = DateTime.Now;
        visit.Diagnosis = DiagnosisBox.Text.Trim();
        visit.Treatment = TreatmentBox.Text.Trim();

        App.Data.Visits.Add(visit);
        App.Data.CurrentPatient = null;
        App.Save();

        DiagnosisBox.Clear();
        TreatmentBox.Clear();
        ShowCurrentPatient();
        ShowQueueInformation();
        MessageBox.Show("تم حفظ الزيارة.");
    }
}
