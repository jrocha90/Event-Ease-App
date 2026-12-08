using EventManager.Models;

namespace EventManager.Services
{
    public class EventService
    {
        private readonly List<Event> _events = 
        [
            new Event 
            {
                Id = 1,
                Name = "Grupo JAP Conference 2027",
                Date = new DateTime (2027, 3, 5, 9, 0, 0),
                Location = "Troia",
                Description = "Gropo JAP annual gathering for last year results duscussion.",
                Category = "Automotive Retail",
                ImageUrl = "",
                AvailableSeats = 300
            },

            new Event
            {
                Id = 2,
                Name = "Porto Tech Conference 2027",
                Date = new DateTime (2027, 2, 12, 6, 30, 0),
                Location = "Porto",
                Description = "Technology conference covering AI, Cloud and Web Development.",
                Category = "Technology",
                ImageUrl = "",
                AvailableSeats = 1500  
            }
        ];

        public List<Event> GetEvents()
        {
            return _events
                .Select(evt => Clone(evt))
                .ToList();
        }

        public Event? GetEventById(int id)
        {
            var evt = _events.FirstOrDefault(x => x.Id == id);
            return evt is null ? null : Clone(evt);
        }

        public bool ReserveSeats(int eventId, int ticketCount)
        {
            var evt = _events.FirstOrDefault(x => x.Id == eventId);
            if (evt is null || ticketCount < 1 || ticketCount > evt.AvailableSeats)
            {
                return false;
            }

            evt.AvailableSeats -= ticketCount;
            return true;
        }

        public void SetFavourite(int eventId, bool isFavourite)
        {
            var evt = _events.FirstOrDefault(x => x.Id == eventId);
            if (evt is not null)
            {
                evt.IsFavourite = isFavourite;
            }
        }

        private static Event Clone(Event evt)
        {
            return new Event
            {
                Id = evt.Id,
                Name = evt.Name,
                Date = evt.Date,
                Location = evt.Location,
                Description = evt.Description,
                Category = evt.Category,
                ImageUrl = evt.ImageUrl,
                AvailableSeats = evt.AvailableSeats,
                IsFavourite = evt.IsFavourite
            };
        }
    }
}