namespace EventManager.Models
{
    public class Event
    {
        public int Id {get; set;}
        public string Name {get; set;} = string.Empty;
        public DateTime Date {get; set;}
        public string Location {get; set;} = string.Empty;
        public string Description {get; set;} = string.Empty;
        public string Category {get; set;} = string.Empty;
        public string ImageUrl {get; set;} = string.Empty;
        public int AvailableSeats {get; set;}
        public bool IsFavourite {get; set;}
    }
}