using ClinicApp.Models;

namespace ClinicApp.Managers;

public class AppointmentFilter
{
    private Func<Appointment, bool>? _predicate;

    public AppointmentFilter Add(Func<Appointment, bool> predicate)
    {
        if (_predicate == null)
        {
            _predicate = predicate;
            return this;
        }

        // Локальна копія: лямбда має захопити ПОПЕРЕДНІЙ предикат,
        // а не поле _predicate, яке за мить стане цією самою лямбдою
        // (інакше вона викликала б сама себе: нескінченна рекурсія).
        Func<Appointment, bool> previous = _predicate;

        _predicate = a => previous(a) && predicate(a);

        return this;
    }

    public AppointmentFilter And(Func<Appointment, bool> predicate)
    {
        return Add(predicate);
    }

    public AppointmentFilter Or(Func<Appointment, bool> predicate)
    {
        if (_predicate == null)
        {
            _predicate = predicate;
            return this;
        }

        Func<Appointment, bool> previous = _predicate;

        _predicate = a => previous(a) || predicate(a);

        return this;
    }

    public AppointmentFilter Negate()
    {
        if (_predicate == null)
        {
            return this;
        }

        Func<Appointment, bool> previous = _predicate;

        _predicate = a => !previous(a);

        return this;
    }

    public IEnumerable<Appointment> Apply(IEnumerable<Appointment> source)
    {
        Func<Appointment, bool>? predicate = _predicate;

        if (predicate == null)
        {
            return source;
        }

        return source.Where(predicate);
    }

    public void Reset()
    {
        _predicate = null;
    }
}