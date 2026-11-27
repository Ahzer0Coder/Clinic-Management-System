using Datastructure_project.Models;

namespace Datastructure_project.Services;

public class PatientService
{
    private List<Patient> patients;

    public PatientService(List<Patient> savedPatients)
    {
        patients = savedPatients;
    }

    public bool AddPatient(Patient patient)
    {
        if (patient.NationalId == "" || patient.Name == "" || patient.Age <= 0)
        {
            return false;
        }

        for (int i = 0; i < patients.Count; i++)
        {
            if (patients[i].NationalId == patient.NationalId)
            {
                return false;
            }
        }

        patients.Add(patient);
        return true;
    }

    public Patient? FindPatient(string nationalId)
    {
        for (int i = 0; i < patients.Count; i++)
        {
            if (patients[i].NationalId == nationalId)
            {
                return patients[i];
            }
        }

        return null;
    }

    public bool DeletePatient(string nationalId)
    {
        Patient? patient = FindPatient(nationalId);

        if (patient == null)
        {
            return false;
        }

        patients.Remove(patient);
        return true;
    }

    public List<Patient> GetPatients()
    {
        return patients;
    }
}
