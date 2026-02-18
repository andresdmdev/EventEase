using EventEase.Models;

namespace EventEase.Services;

public class SessionService
{
    private UserSession? currentSession;
    private readonly List<Attendee> attendees = new();
    private int nextAttendeeId = 1;

    public UserSession GetCurrentSession()
    {
        if (currentSession == null)
        {
            currentSession = new UserSession
            {
                SessionId = Guid.NewGuid().ToString(),
                CreatedAt = DateTime.Now,
                LastActivity = DateTime.Now
            };
        }
        
        currentSession.LastActivity = DateTime.Now;
        return currentSession;
    }

    public bool IsUserRegisteredForEvent(int eventId)
    {
        var session = GetCurrentSession();
        return session.RegisteredEventIds.Contains(eventId);
    }

    public void RegisterUserForEvent(int eventId, string name, string email)
    {
        var session = GetCurrentSession();
        
        if (!session.RegisteredEventIds.Contains(eventId))
        {
            session.RegisteredEventIds.Add(eventId);
            session.CurrentUserName = name;
            session.CurrentUserEmail = email;
        }

        var attendee = new Attendee
        {
            Id = nextAttendeeId++,
            Name = name,
            Email = email,
            EventId = eventId,
            RegistrationDate = DateTime.Now,
            IsConfirmed = true
        };
        
        attendees.Add(attendee);
    }

    public List<Attendee> GetEventAttendees(int eventId)
    {
        return attendees.Where(a => a.EventId == eventId).ToList();
    }

    public List<Attendee> GetAllAttendees()
    {
        return attendees.ToList();
    }

    public int GetTotalRegistrations()
    {
        return attendees.Count;
    }

    public int GetEventRegistrationCount(int eventId)
    {
        return attendees.Count(a => a.EventId == eventId);
    }

    public void ClearSession()
    {
        currentSession = null;
    }
}
