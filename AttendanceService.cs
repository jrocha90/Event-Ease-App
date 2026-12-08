public class AttendanceService
{
    private readonly List<AttendanceRecord> records = new List<AttendanceRecord>();
    public event Action? OnChange;
    public IReadOnlyList<AttendanceRecord> Records => records;

    public void RegisterAttendance(int eventId, Guid userId)
    {
        bool alreadyRegistered = records.Any(r => r.EventId == eventId && r.UserId == userId);

        if (alreadyRegistered)
        {
            return;
        }

        records.Add(new AttendanceRecord
        {
           EventId = eventId,
           UserId = userId,
           RegistrationDate = DateTime.Now,
           Attended = false 
        });
        NotifyStateChanged();
    }

    public void MarkAttendance(int eventId, Guid userId)
    {
        var record = records.FirstOrDefault(x => x.EventId == eventId && x.UserId == userId);

        if(record is not null)
        {
            record.Attended = true;
            NotifyStateChanged();
        }
    }

    public int GetAttendanceCount(int eventId)
    {
        return records.Count(r => r.EventId == eventId);
    }

    public bool IsRegistered(int eventId, Guid userId)
    {
        return records.Any(r => r.EventId == eventId && r.UserId == userId);
    }

    private void NotifyStateChanged()
    {
        OnChange?.Invoke();
    }

    public int GetTotalRegistrations()
    {
        return records.Count;
    }

    public int GetAttendedCount()
    {
        return records.Count(x => x.Attended);
    }

    public double AttendanceRate()
    {
        if(!records.Any())
            return 0;
        
        return (double)GetAttendedCount()
                / GetTotalRegistrations()
                * 100;
    }
}