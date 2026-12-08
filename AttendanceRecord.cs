public class AttendanceRecord
{
    public int EventId {get; set;}
    public Guid UserId {get; set;}
    public DateTime RegistrationDate {get; set;}
    public bool Attended {get; set;}
}