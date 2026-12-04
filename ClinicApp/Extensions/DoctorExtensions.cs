using ClinicApp.Enums;
using ClinicApp.Models;

namespace ClinicApp.Extensions;

public static class DoctorExtensions
{
    public static IEnumerable<Doctor> BySpeciality(
        this IEnumerable<Doctor> source,
        Speciality speciality)
    {
        return source.Where(d => d.Speciality == speciality);
    }

    public static IEnumerable<Doctor> Available(
        this IEnumerable<Doctor> source)
    {
        return source.Where(d => d.IsAvailableNow);
    }

    public static IEnumerable<Doctor> WithAppointments(
        this IEnumerable<Doctor> source,
        IEnumerable<Appointment> appointments)
    {
        Appointment[] all = appointments.ToArray();

        return source.Where(d => all.Any(a => a.DoctorId == d.Id));
    }
}