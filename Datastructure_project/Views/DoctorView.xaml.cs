using Datastructure_project.Models;
using System.Windows;
using System.Windows.Controls;

namespace Datastructure_project.Views;

public partial class DoctorView : UserControl
{
    private QueueEntry? currentPatient;

    public DoctorView()
    {
        InitializeComponent();
        ShowQueueInformation();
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
            QueueInfoText.Text = "عدد المرضى في الانتظار: " + queue.Count +
                                 " - التالي: " + nextPatient.PatientName +
                                 " (" + nextPatient.Priority + ")";
        }
    }

    private void CallNext_Click(object sender, RoutedEventArgs e)
    {
        if (currentPatient != null)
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

        currentPatient = nextPatient;
        CurrentPatientText.Text = nextPatient.PatientName;
        CurrentPatientDetails.Text = "الرقم القومي: " + nextPatient.NationalId +
                                     " - الأولوية: " + nextPatient.Priority;
        ShowPatientVisits(nextPatient);
        App.Save();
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
        if (currentPatient == null)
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
        visit.NationalId = currentPatient.NationalId;
        visit.Date = DateTime.Now;
        visit.Diagnosis = DiagnosisBox.Text.Trim();
        visit.Treatment = TreatmentBox.Text.Trim();

        App.Data.Visits.Add(visit);
        App.Save();
        DiagnosisBox.Clear();
        TreatmentBox.Clear();
        currentPatient = null;
        CurrentPatientText.Text = "لا يوجد مريض مستدعى";
        CurrentPatientDetails.Text = "استدعِ المريض التالي من الطابور الذكي.";
        HistoryTitle.Text = "سجل زيارات المريض";
        HistoryGrid.ItemsSource = new List<Visit>();
        ShowQueueInformation();
        MessageBox.Show("تم حفظ الزيارة.");
    }
}
