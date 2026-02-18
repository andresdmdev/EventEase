using EventEase.Models;

namespace EventEase.Services;

public class EventService
{
    private readonly List<Event> _events;
    private readonly Dictionary<int, Event> _eventsById;
    private static readonly string[] Categories = { "Technology", "Music", "Business", "Art", "Food", "Sports", "Health", "Education" };
    private static readonly string[] Locations = { "San Francisco", "New York", "Chicago", "Los Angeles", "Austin", "Miami", "Seattle", "Boston" };

    public EventService()
    {
        _events = GenerateInitialEvents();
        _events.AddRange(GenerateAdditionalEvents(500));
        _eventsById = _events.ToDictionary(e => e.Id);
    }

    private List<Event> GenerateInitialEvents()
    {
        return new List<Event>
        {
            new Event
            {
                Id = 1,
                Name = "Tech Conference 2026",
                Date = new DateTime(2026, 3, 15, 9, 0, 0),
                Location = "San Francisco Convention Center",
                Description = "Join us for the biggest tech conference of the year. Featuring keynotes from industry leaders, hands-on workshops, and networking opportunities with over 5000 attendees.",
                ImageUrl = "https://picsum.photos/seed/tech/400/250",
                Price = 299.99m,
                Capacity = 5000,
                RegisteredCount = 3250,
                Category = "Technology"
            },
            new Event
            {
                Id = 2,
                Name = "Summer Music Festival",
                Date = new DateTime(2026, 7, 20, 14, 0, 0),
                Location = "Central Park, New York",
                Description = "Experience three days of live music featuring top artists from around the world. Food vendors, art installations, and family-friendly activities included.",
                ImageUrl = "https://picsum.photos/seed/music/400/250",
                Price = 149.99m,
                Capacity = 15000,
                RegisteredCount = 12000,
                Category = "Music"
            },
            new Event
            {
                Id = 3,
                Name = "Business Leadership Summit",
                Date = new DateTime(2026, 5, 10, 8, 30, 0),
                Location = "Hilton Hotel, Chicago",
                Description = "A premier event for executives and business leaders. Topics include strategic planning, team management, and innovation in the digital age.",
                ImageUrl = "https://picsum.photos/seed/business/400/250",
                Price = 599.99m,
                Capacity = 800,
                RegisteredCount = 650,
                Category = "Business"
            },
            new Event
            {
                Id = 4,
                Name = "Art & Design Expo",
                Date = new DateTime(2026, 4, 5, 10, 0, 0),
                Location = "Los Angeles Convention Center",
                Description = "Explore the latest in contemporary art and design. Meet artists, attend workshops, and discover unique pieces from over 200 galleries.",
                ImageUrl = "https://picsum.photos/seed/art/400/250",
                Price = 75.00m,
                Capacity = 3000,
                RegisteredCount = 1800,
                Category = "Art"
            },
            new Event
            {
                Id = 5,
                Name = "Startup Pitch Night",
                Date = new DateTime(2026, 2, 28, 18, 0, 0),
                Location = "Innovation Hub, Austin",
                Description = "Watch emerging startups pitch their ideas to top investors. Network with entrepreneurs and investors in the startup ecosystem.",
                ImageUrl = "https://picsum.photos/seed/startup/400/250",
                Price = 25.00m,
                Capacity = 500,
                RegisteredCount = 420,
                Category = "Business"
            },
            new Event
            {
                Id = 6,
                Name = "Culinary Masters Workshop",
                Date = new DateTime(2026, 6, 12, 11, 0, 0),
                Location = "Culinary Institute, Miami",
                Description = "Learn from Michelin-starred chefs in this hands-on cooking workshop. Master new techniques and create exquisite dishes.",
                ImageUrl = "https://picsum.photos/seed/food/400/250",
                Price = 450.00m,
                Capacity = 50,
                RegisteredCount = 48,
                Category = "Food"
            }
        };
    }

    private List<Event> GenerateAdditionalEvents(int count)
    {
        var additionalEvents = new List<Event>();
        var random = new Random(42);
        
        for (int i = 7; i <= count + 6; i++)
        {
            var category = Categories[random.Next(Categories.Length)];
            var location = Locations[random.Next(Locations.Length)];
            var capacity = random.Next(100, 5000);
            var registered = random.Next(0, capacity);
            
            additionalEvents.Add(new Event
            {
                Id = i,
                Name = $"{category} Summit {2025 + (i % 3)}",
                Date = DateTime.Now.AddDays(random.Next(1, 365)),
                Location = $"{location} Convention Center",
                Description = $"Join us for an amazing {category.ToLower()} event. Network with professionals and learn from industry leaders.",
                ImageUrl = $"https://picsum.photos/seed/{category.ToLower()}{i}/400/250",
                Price = random.Next(25, 500) + 0.99m,
                Capacity = capacity,
                RegisteredCount = registered,
                Category = category
            });
        }
        
        return additionalEvents;
    }

    public Task<List<Event>> GetAllEventsAsync()
    {
        return Task.FromResult(_events);
    }

    public Task<int> GetEventsCountAsync()
    {
        return Task.FromResult(_events.Count);
    }

    public Task<List<Event>> GetEventsAsync(int startIndex, int count)
    {
        var events = _events.Skip(startIndex).Take(count).ToList();
        return Task.FromResult(events);
    }

    public Task<Event?> GetEventByIdAsync(int id)
    {
        _eventsById.TryGetValue(id, out var eventItem);
        return Task.FromResult(eventItem);
    }

    public Task<bool> RegisterForEventAsync(int eventId, string attendeeName, string email)
    {
        if (_eventsById.TryGetValue(eventId, out var eventItem) && eventItem.RegisteredCount < eventItem.Capacity)
        {
            eventItem.RegisteredCount++;
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }
}
