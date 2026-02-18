using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class RegistrationModel
{
    [Required(ErrorMessage = "Name is required")]
    [MinLength(2, ErrorMessage = "Name must be at least 2 characters")]
    [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    [RegularExpression(@"^[a-zA-Z\s\-']+$", ErrorMessage = "Name can only contain letters, spaces, hyphens, and apostrophes")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    [MaxLength(254, ErrorMessage = "Email cannot exceed 254 characters")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Please enter a valid phone number")]
    [RegularExpression(@"^[\d\s\-\+\(\)]*$", ErrorMessage = "Please enter a valid phone number")]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(200, ErrorMessage = "Company name cannot exceed 200 characters")]
    public string Company { get; set; } = string.Empty;
}

public class Attendee
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public DateTime RegistrationDate { get; set; }
    public int EventId { get; set; }
    public bool IsConfirmed { get; set; }
}

public class UserSession
{
    public string SessionId { get; set; } = string.Empty;
    public string? CurrentUserEmail { get; set; }
    public string? CurrentUserName { get; set; }
    public List<int> RegisteredEventIds { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime LastActivity { get; set; }
}
