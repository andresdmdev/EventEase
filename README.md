# EventEase - Blazor Event Management Application

A modern Blazor WebAssembly application for managing events, registrations, and tracking attendance.

## Features

### Event Card Component
- Displays event information: name, date, location, price, category
- Two-way data binding for user interactions
- Input validation for all event fields
- Lazy loading images for performance
- Navigation to event details

### Registration System
- User registration form with validation
- Email format validation
- Name length validation (2-100 characters)
- Prevents duplicate registrations
- Confirmation display after successful registration

### Attendance Tracker
- Dashboard with event statistics
- Real-time registration tracking
- Visual progress bars showing capacity fill rate
- Status indicators (Available, Filling Fast, Sold Out)
- User's registered events display

### Routing & Navigation
- Parameterized routes (`/event/{EventId}`)
- Custom 404 error page
- Error boundary for graceful error handling
- Focus management on navigation

## Technology Stack

- **Framework**: Blazor WebAssembly (.NET 9)
- **UI**: Bootstrap 5
- **State Management**: SessionService (in-memory)
- **Architecture**: Component-based

## Project Structure

```
EventEase/
├── Components/
│   └── EventCard.razor       # Reusable event display component
├── Models/
│   ├── Event.cs              # Event model
│   └── Models.cs             # UserSession, Attendee, RegistrationModel
├── Pages/
│   ├── Home.razor            # Home page with event listing
│   ├── EventDetails.razor    # Event details page
│   ├── Register.razor        # Registration form
│   └── Attendance.razor      # Attendance tracker dashboard
├── Services/
│   ├── EventService.cs       # Event data management
│   └── SessionService.cs     # User session management
└── App.razor                 # Main app with routing
```

---

# Copilot Development Summary

## How Copilot Assisted in Each Development Step

### 1. Project Setup
- Generated the initial Blazor WebAssembly project structure
- Configured Program.cs with required services
- Set up Bootstrap integration in wwwroot

### 2. Data Models
- Created `Event.cs` with properties: Id, Name, Date, Location, Price, Capacity, RegisteredCount, Category, ImageUrl
- Created `UserSession.cs` for session tracking with SessionId, RegisteredEventIds, CurrentUserName, CurrentUserEmail
- Created `Attendee.cs` for tracking individual registrations
- Created `RegistrationModel.cs` for form binding

### 3. EventCard Component
- Generated reusable component with @bind for two-way data binding
- Implemented `IsValidEvent()` validation method
- Added lazy loading for images
- Created navigation logic with parameter validation

### 4. Routing Implementation
- Configured App.razor with Router component
- Added ErrorBoundary for error handling
- Created parameterized routes (`@page "/event/{EventId:int}"`)
- Implemented custom 404 NotFound page
- Added FocusOnNavigate for better UX

### 5. Registration Form
- Built EditForm with DataAnnotationsValidator
- Generated validation logic for name (required, 2-100 chars)
- Created email validation using MailAddress
- Implemented state management (loading, success, error states)
- Added duplicate registration prevention

### 6. Session Management
- Developed SessionService with user session tracking
- Implemented methods: GetCurrentSession(), IsUserRegisteredForEvent(), RegisterUserForEvent()
- Added attendee tracking with GetEventAttendees()
- Created GetTotalRegistrations() for statistics

### 7. Attendance Tracker
- Created dashboard with statistics cards
- Built responsive data table with fill rate calculations
- Added progress bars with dynamic coloring
- Implemented status badges (Available, Filling Fast, Sold Out)
- Added user's registered events section

### 8. Performance Optimization
- Added input validation to prevent invalid data
- Implemented null checks throughout components
- Used lazy loading for images
- Added loading states for async operations
- Optimized table rendering

---

## Getting Started

```bash
# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

Navigate to `http://localhost:5000` to view the application.
