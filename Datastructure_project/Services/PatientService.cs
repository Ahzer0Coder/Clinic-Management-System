using System.Collections.Generic;
using Datastructure_project.DataStructures;
using Datastructure_project.Models;

namespace Datastructure_project.Services
{
    public class PatientService
    {
        private readonly HashTable _patients = new HashTable();

        public bool AddPatient(Patient patient)
        {
            if (string.IsNullOrWhiteSpace(patient.NationalId))
                return false;

            return _patients.Add(patient.NationalId, patient);
        }

        public Patient FindPatient(string nationalId)
        {
            return _patients.Find(nationalId);
        }

        public bool RemovePatient(string nationalId)
        {
            return _patients.Remove(nationalId);
        }

        public List<Patient> GetAllPatients()
        {
            return _patients.GetAll();
        }
    }
}