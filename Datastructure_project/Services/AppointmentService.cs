using Datastructure_project.Models;

namespace Datastructure_project.Services;

public class AppointmentService
{
    private List<Appointment> appointments;

    public AppointmentService(List<Appointment> savedAppointments)
    {
        appointments = savedAppointments;
    }

    public List<Appointment> GetAppointments()
    {
        return appointments;
    }

    public bool AddAppointment(Appointment appointment)
    {
        if (IsDoctorBusy(appointment, ""))
        {
            return false;
        }

        appointments.Add(appointment);
        return true;
    }

    public bool UpdateAppointment(Appointment changedAppointment)
    {
        for (int i = 0; i < appointments.Count; i++)
        {
            if (appointments[i].Id == changedAppointment.Id)
            {
                if (IsDoctorBusy(changedAppointment, changedAppointment.Id))
                {
                    return false;
                }

                appointments[i].NationalId = changedAppointment.NationalId;
                appointments[i].Patient = changedAppointment.Patient;
                appointments[i].Doctor = changedAppointment.Doctor;
                appointments[i].Date = changedAppointment.Date;
                appointments[i].Time = changedAppointment.Time;
                appointments[i].Priority = changedAppointment.Priority;
                return true;
            }
        }

        return false;
    }

    public bool DeleteAppointment(string id)
    {
        for (int i = 0; i < appointments.Count; i++)
        {
            if (appointments[i].Id == id)
            {
                appointments.RemoveAt(i);
                return true;
            }
        }

        return false;
    }

    public Appointment? GetTodayAppointment(string nationalId)
    {
        Appointment? result = null;

        for (int i = 0; i < appointments.Count; i++)
        {
            Appointment appointment = appointments[i];

            if (appointment.NationalId == nationalId && appointment.Date.Date == DateTime.Today)
            {
                if (result == null || appointment.Time.CompareTo(result.Time) < 0)
                {
                    result = appointment;
                }
            }
        }

        return result;
    }

    private bool IsDoctorBusy(Appointment newAppointment, string ignoredId)
    {
        for (int i = 0; i < appointments.Count; i++)
        {
            Appointment oldAppointment = appointments[i];

            if (oldAppointment.Id != ignoredId &&
                oldAppointment.Doctor == newAppointment.Doctor &&
                oldAppointment.Date.Date == newAppointment.Date.Date &&
                oldAppointment.Time == newAppointment.Time)
            {
                return true;
            }
        }

        return false;
    }
}
