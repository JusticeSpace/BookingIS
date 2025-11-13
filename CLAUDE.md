# CLAUDE.md - AI Assistant Guide for BookingIS (CoworkingIS)

> **Purpose:** This document provides comprehensive guidance for AI assistants working with the BookingIS/CoworkingIS codebase.
> **Last Updated:** 2025-11-13
> **Project Version:** 1.0.0

---

## Table of Contents

1. [Project Overview](#project-overview)
2. [Technology Stack](#technology-stack)
3. [Architecture & Design Patterns](#architecture--design-patterns)
4. [Directory Structure](#directory-structure)
5. [Database Schema](#database-schema)
6. [Key Conventions](#key-conventions)
7. [Development Workflows](#development-workflows)
8. [Common Tasks](#common-tasks)
9. [Security & Authentication](#security--authentication)
10. [UI/UX Guidelines](#uiux-guidelines)
11. [Important File Locations](#important-file-locations)
12. [Troubleshooting](#troubleshooting)

---

## Project Overview

### What is BookingIS?

**BookingIS** (also known as **CoworkingIS**) is a desktop Windows application for managing coworking spaces. It handles bookings, client management, space management, reporting, and analytics.

**Key Facts:**
- **Application Type:** WPF Desktop Application
- **Language:** C# (.NET Framework 4.8)
- **Database:** Microsoft SQL Server (CoworkingDB)
- **UI Framework:** WPF with Material Design
- **Architecture:** MVVM (Model-View-ViewModel)
- **Primary Language:** Russian (UI and comments)
- **Total LOC:** ~6,900 lines of C#

### Core Features

1. **Booking Management** - Create, edit, cancel, and track space bookings
2. **Client Management** - Individual and corporate client profiles
3. **Space Management** - Configure rooms with amenities and pricing
4. **Dashboard Analytics** - Charts and statistics (revenue, bookings, space usage)
5. **Reports** - Export to Excel and PDF
6. **User Management** - Role-based access control (Admin, Manager, Operator)
7. **Profile Management** - User profile editing and password changes

---

## Technology Stack

### Core Technologies

| Technology | Version | Purpose |
|------------|---------|---------|
| .NET Framework | 4.8 | Runtime platform |
| C# | 8.0 | Programming language |
| WPF | Built-in | UI framework |
| Entity Framework | 6.5.1 | ORM (Database-First with EDMX) |
| SQL Server | Any | Database |

### Key NuGet Packages

#### UI & Design
- **MaterialDesignThemes** 5.3.0 - Material Design components
- **MaterialDesignColors** 5.3.0 - Color palettes
- **Microsoft.Xaml.Behaviors** 1.1.77 - XAML behaviors

#### Data Visualization
- **LiveCharts** 0.9.7 - Interactive charts
- **LiveCharts.Wpf** 0.9.7 - WPF chart components

#### Document Generation
- **QuestPDF** 2025.7.3 - PDF generation
- **ClosedXML** 0.105.0 - Excel generation
- **DocumentFormat.OpenXml** 3.1.1 - Office support

#### Security
- **BCrypt.Net-Next** 4.0.3 - Password hashing

#### Fonts
- **SixLabors.Fonts** 1.0.0 - Font rendering
- **Roboto & Noto Sans** - Embedded TTF fonts

---

## Architecture & Design Patterns

### MVVM Pattern

This application strictly follows the **MVVM (Model-View-ViewModel)** pattern:

```
┌─────────────┐         ┌──────────────┐         ┌───────────────┐
│    View     │────────▶│  ViewModel   │────────▶│     Model     │
│   (.xaml)   │◀────────│     (.cs)    │◀────────│  (Entities)   │
└─────────────┘         └──────────────┘         └───────────────┘
     (XAML)          (INotifyPropertyChanged)   (Entity Framework)
```

**Key Principles:**
- **Views** are pure XAML with minimal code-behind
- **ViewModels** contain all business logic and implement `INotifyPropertyChanged`
- **Models** are Entity Framework entities from the database
- **Data Binding** connects Views to ViewModels via XAML

### Additional Patterns

#### 1. Singleton Pattern
- **`CurrentUser.Instance`** - Thread-safe user session management
- Double-checked locking implementation
- Provides role-based permissions and visibility helpers

#### 2. Command Pattern
- **`RelayCommand`** - ICommand implementation
- Supports both parameterless and parameterized commands
- Used for all button actions and UI interactions

#### 3. Service Layer
- **`AuthService`** - Authentication logic
- **`PasswordService`** - Password hashing/validation
- **`CurrentUser`** - User session state

#### 4. Repository Pattern
- ⚠️ **Not implemented** - ViewModels directly use `CoworkingDBEntities` DbContext
- **Improvement opportunity:** Add repository layer for better testability

---

## Directory Structure

```
BookingIS/
├── Commands/                      # ICommand implementations
│   └── RelayCommand.cs           # Generic command handler
│
├── Converters/                    # XAML value converters
│   ├── ClientTypeConverter.cs
│   ├── DecimalToSpacedStringConverter.cs
│   ├── InitialsConverter.cs
│   ├── InverseBooleanToVisibilityConverter.cs
│   ├── SingleInitialsConverter.cs
│   └── StringToBoolConverter.cs
│
├── Helpers/                       # Utility classes
│   ├── ExcelExporter.cs          # Excel report generation
│   ├── PdfExporter.cs            # PDF report generation
│   └── ReportsExporter.cs        # General export utilities
│
├── Properties/                    # Assembly metadata
│   ├── AssemblyInfo.cs
│   ├── Resources.resx
│   └── Settings.settings
│
├── Resources/                     # Embedded resources
│   ├── Noto/                     # Noto Sans font family (TTF)
│   └── Roboto/                   # Roboto font family (TTF)
│
├── Services/                      # Business logic services
│   ├── AuthService.cs            # Login/logout logic
│   ├── CurrentUser.cs            # User session singleton
│   └── PasswordService.cs        # Password operations
│
├── ViewModels/                    # MVVM ViewModels
│   ├── BookingDto.cs             # DTO for bookings
│   ├── BookingsViewModel.cs
│   ├── ClientsViewModel.cs
│   ├── DashboardStatsDto.cs      # DTO for dashboard stats
│   ├── DashboardViewModel.cs
│   ├── LoginViewModel.cs
│   ├── MainViewModel.cs
│   ├── ProfileViewModel.cs
│   ├── RelayCommand.cs           # Duplicate of Commands/RelayCommand
│   ├── ReportsViewModel.cs
│   ├── SettingsViewModel.cs
│   └── SpacesViewModel.cs
│
├── Views/                         # XAML Views
│   ├── BookingsView.xaml/cs      # Booking management
│   ├── ClientsView.xaml/cs       # Client management
│   ├── DashboardView.xaml/cs     # Analytics dashboard
│   ├── LoginWindow.xaml/cs       # Login screen
│   ├── MainWindow.xaml/cs        # Main application shell
│   ├── ProfileView.xaml/cs       # User profile
│   ├── ReportsView.xaml/cs       # Report generation
│   ├── SettingsView.xaml/cs      # Employee/user admin
│   └── SpacesView.xaml/cs        # Space management
│
├── Model Files (Entity Framework)
│   ├── Model.edmx                # EF data model (visual designer)
│   ├── Model.Context.cs          # DbContext (CoworkingDBEntities)
│   ├── Model.Context.tt          # T4 template for context
│   ├── Model.Designer.cs         # Designer-generated code
│   ├── Model.tt                  # T4 template for entities
│   ├── Booking.cs                # Entity: Bookings table
│   ├── BookingStatus.cs          # Entity: BookingStatuses table
│   ├── Client.cs                 # Entity: Clients table
│   ├── Employee.cs               # Entity: Employees table
│   ├── MembershipType.cs         # Entity: MembershipTypes table
│   ├── Space.cs                  # Entity: Spaces table
│   ├── SpaceType.cs              # Entity: SpaceTypes table
│   ├── User.cs                   # Entity: Users table
│   ├── UserRole.cs               # Entity: UserRoles table
│   ├── vw_BookingsFullInfo.cs    # View: Denormalized bookings
│   ├── vw_SpaceStatistics.cs     # View: Space usage stats
│   ├── vw_UsersInfo.cs           # View: User with employee/role
│   ├── sp_helpdiagramdefinition_Result.cs  # Stored proc result
│   ├── sp_helpdiagrams_Result.cs           # Stored proc result
│   └── sysdiagram.cs             # System diagrams
│
├── App.xaml/cs                    # Application entry point & global resources
├── App.config                     # Configuration (connection strings)
├── CoworkingIS.csproj            # MSBuild project file
├── CoworkingIS.sln               # Visual Studio solution
├── packages.config               # NuGet dependencies
└── README.md                      # Project readme
```

---

## Database Schema

### Connection String

**Location:** `/home/user/BookingIS/App.config`

```xml
<connectionStrings>
  <add name="CoworkingDBEntities"
       connectionString="metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;
                         provider=System.Data.SqlClient;
                         provider connection string=&quot;
                         data source=DESKTOP-VNNK9U7\SQLEXPRESS;
                         initial catalog=CoworkingDB;
                         integrated security=True;
                         MultipleActiveResultSets=True;
                         App=EntityFramework&quot;"
       providerName="System.Data.EntityClient" />
</connectionStrings>
```

### Core Tables

#### 1. Bookings
**File:** `Booking.cs`
**Purpose:** Store space reservations

| Column | Type | Description |
|--------|------|-------------|
| BookingID | int (PK, Identity) | Primary key |
| BookingCode | string (unique) | Human-readable booking code |
| ClientID | int (FK) | Reference to Clients |
| SpaceID | int (FK) | Reference to Spaces |
| StartDateTime | datetime | Booking start |
| EndDateTime | datetime | Booking end |
| StatusID | int (FK) | Reference to BookingStatuses |
| TotalPrice | decimal | Calculated total price |
| IsPaid | bool | Payment status |
| PaymentDate | datetime? | When payment was received |
| Purpose | string | Booking purpose/description |
| GuestCount | int? | Number of guests |
| SpecialRequests | string | Additional requirements |
| CancelledDate | datetime? | Cancellation timestamp |
| CancelReason | string | Reason for cancellation |
| CreatedDate | datetime | Record creation timestamp |
| CreatedByUserID | int (FK) | User who created |
| ModifiedDate | datetime? | Last modification timestamp |
| ModifiedByUserID | int? (FK) | User who last modified |

**Navigation Properties:**
- `BookingStatus` (many-to-one)
- `Client` (many-to-one)
- `Space` (many-to-one)
- `User` (created by)
- `User1` (modified by)

#### 2. Clients
**File:** `Client.cs`
**Purpose:** Customer information (individuals and companies)

| Column | Type | Description |
|--------|------|-------------|
| ClientID | int (PK, Identity) | Primary key |
| ClientType | string | "Individual" or "Company" |
| FirstName | string | First name (for individuals) |
| LastName | string | Last name (for individuals) |
| MiddleName | string? | Middle name (patronymic) |
| CompanyName | string? | Company name (for companies) |
| INN | string? | Tax identification number |
| Email | string | Email address |
| Phone | string | Phone number |
| MembershipTypeID | int? (FK) | Membership tier |
| MembershipStartDate | datetime? | Membership start |
| MembershipEndDate | datetime? | Membership expiry |
| IsActive | bool | Active status |
| RegistrationDate | datetime | Registration date |
| Notes | string? | Additional notes |

**Navigation Properties:**
- `Bookings` (one-to-many)
- `MembershipType` (many-to-one)

#### 3. Spaces
**File:** `Space.cs`
**Purpose:** Coworking spaces/rooms configuration

| Column | Type | Description |
|--------|------|-------------|
| SpaceID | int (PK, Identity) | Primary key |
| SpaceCode | string | Space identifier code |
| SpaceName | string | Display name |
| TypeID | int (FK) | Reference to SpaceTypes |
| Capacity | int | Maximum occupancy |
| Area | decimal? | Area in square meters |
| Floor | int? | Floor number |
| HasProjector | bool | Has projector |
| HasWhiteboard | bool | Has whiteboard |
| HasTV | bool | Has TV |
| HasWiFi | bool | Has WiFi |
| HourlyRate | decimal | Price per hour |
| Description | string? | Space description |
| ImagePath | string? | Path to space image |
| IsActive | bool | Active status |
| CreatedDate | datetime | Creation timestamp |
| ModifiedDate | datetime? | Last modification timestamp |

**Navigation Properties:**
- `Bookings` (one-to-many)
- `SpaceType` (many-to-one)

#### 4. Users & Employees
**Files:** `User.cs`, `Employee.cs`
**Purpose:** User accounts and employee information

**Users:**
| Column | Type | Description |
|--------|------|-------------|
| UserID | int (PK, Identity) | Primary key |
| Username | string (unique) | Login username |
| PasswordHash | string | BCrypt hashed password |
| EmployeeID | int (FK) | Reference to Employees |
| RoleID | int (FK) | Reference to UserRoles |
| IsActive | bool | Account active status |
| LastLoginDate | datetime? | Last successful login |
| CreatedDate | datetime | Account creation date |

**Employees:**
| Column | Type | Description |
|--------|------|-------------|
| EmployeeID | int (PK, Identity) | Primary key |
| FirstName | string | First name |
| LastName | string | Last name |
| MiddleName | string? | Middle name (patronymic) |
| Position | string | Job position |
| Email | string | Email address |
| Phone | string | Phone number |
| HireDate | datetime | Employment start date |
| IsActive | bool | Employment status |

#### 5. Reference Tables

**BookingStatuses** - Booking lifecycle states
- Common values: "Подтверждено", "Ожидает подтверждения", "Отменено", "Завершено"

**SpaceTypes** - Space categories
- Examples: "Переговорная", "Офис", "Конференц-зал", "Рабочее место"

**MembershipTypes** - Client membership tiers
- Includes: TypeName, DiscountPercent, Description

**UserRoles** - User permission levels
- **1 = Administrator** - Full system access
- **2 = Manager** - Business data management
- **3 = Operator** - Basic operations only

### Database Views

**vw_BookingsFullInfo** (`vw_BookingsFullInfo.cs`)
- Denormalized view of bookings with client, space, and status information
- Used for reporting and dashboard analytics

**vw_SpaceStatistics** (`vw_SpaceStatistics.cs`)
- Aggregated space usage statistics
- Booking counts, revenue, utilization metrics

**vw_UsersInfo** (`vw_UsersInfo.cs`)
- Combined user, employee, and role information
- Used for user management displays

### Stored Procedures

**Note:** These procedures exist in the database but may not be called from the application:
- `sp_CreateBooking` - Create booking with validation
- `sp_CancelBooking` - Cancel booking with reason
- `sp_MarkBookingAsPaid` - Mark booking as paid
- `fn_CheckSpaceAvailability` - Function to check space availability
- `fn_CalculateBookingPrice` - Function to calculate booking price with discounts

### Entity Framework Context

**Class:** `CoworkingDBEntities : DbContext`
**File:** `Model.Context.cs`

```csharp
// Usage example:
using (var db = new CoworkingDBEntities())
{
    var bookings = db.Bookings
        .Include(b => b.Client)
        .Include(b => b.Space)
        .Include(b => b.BookingStatus)
        .Where(b => b.IsActive)
        .ToList();
}
```

**Key DbSets:**
- `Bookings` - Booking entities
- `BookingStatuses` - Status reference data
- `Clients` - Client entities
- `Employees` - Employee entities
- `MembershipTypes` - Membership reference data
- `Spaces` - Space entities
- `SpaceTypes` - Space type reference data
- `Users` - User entities
- `UserRoles` - Role reference data

---

## Key Conventions

### Naming Conventions

#### Files & Classes
- **Views:** `{Feature}View.xaml` (e.g., `DashboardView.xaml`)
- **ViewModels:** `{Feature}ViewModel.cs` (e.g., `DashboardViewModel.cs`)
- **Services:** `{Purpose}Service.cs` (e.g., `AuthService.cs`)
- **Entities:** Singular nouns (`Booking`, `Client`, `Space`)
- **Collections:** Plural properties (`Bookings`, `Clients`, `Spaces`)

#### Code Style
```csharp
// ════════════════════════════════════════════════════════════
// SECTION HEADERS - Use decorative borders for major sections
// ════════════════════════════════════════════════════════════

/// <summary>
/// XML documentation comments for public APIs (English)
/// </summary>
public class Example { }

// Inline comments in Russian for implementation details
// Комментарий на русском языке для пояснения логики
```

### Language Usage

**Russian Language:**
- UI text is in Russian (Cyrillic)
- Comments are primarily in Russian
- Database column names are in English
- Variable names are in English

**Error Messages:**
- Often include emoji for visual feedback
- Examples: ❌ (error), ✅ (success), 🚫 (forbidden), 💥 (critical)

### XAML Conventions

#### Resource Keys
```xaml
<!-- Color brushes -->
<SolidColorBrush x:Key="PrimaryBrush" Color="#1E293B"/>
<SolidColorBrush x:Key="NeonCyanBrush" Color="#22D3EE"/>

<!-- Gradients -->
<LinearGradientBrush x:Key="HeaderGradient" .../>

<!-- Styles -->
<Style x:Key="HeaderTextStyle" TargetType="TextBlock" .../>
```

#### Data Binding
```xaml
<!-- Property binding -->
<TextBlock Text="{Binding PropertyName}"/>

<!-- Command binding -->
<Button Command="{Binding SaveCommand}"/>

<!-- Visibility binding -->
<Button Visibility="{Binding Source={x:Static local:CurrentUser.Instance},
                             Path=AdminVisibility}"/>

<!-- Value converter -->
<TextBlock Text="{Binding FullName, Converter={StaticResource InitialsConverter}}"/>
```

### ViewModel Conventions

#### INotifyPropertyChanged Pattern
```csharp
private string _propertyName;
public string PropertyName
{
    get => _propertyName;
    set
    {
        if (_propertyName != value)
        {
            _propertyName = value;
            OnPropertyChanged(nameof(PropertyName));
        }
    }
}

protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
{
    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
```

#### Command Pattern
```csharp
public ICommand SaveCommand { get; }

public MyViewModel()
{
    SaveCommand = new RelayCommand(Save, CanSave);
}

private void Save(object parameter)
{
    // Save logic
}

private bool CanSave(object parameter)
{
    // Return true if save is allowed
    return !string.IsNullOrEmpty(PropertyName);
}
```

### Database Conventions

#### Audit Fields
All major entities include audit fields:
```csharp
public DateTime CreatedDate { get; set; }
public int CreatedByUserID { get; set; }
public DateTime? ModifiedDate { get; set; }
public int? ModifiedByUserID { get; set; }
```

**Important:** When creating/updating entities, always set these fields:
```csharp
var booking = new Booking
{
    // ... other properties
    CreatedDate = DateTime.Now,
    CreatedByUserID = CurrentUser.Instance.User.UserID
};

// On update:
booking.ModifiedDate = DateTime.Now;
booking.ModifiedByUserID = CurrentUser.Instance.User.UserID;
```

---

## Development Workflows

### Application Startup Flow

1. **Application Starts** → `App.xaml.cs` `OnStartup()`
2. **Show Login Window** → `Views/LoginWindow.xaml`
3. **User Authenticates** → `AuthService.LoginAsync()`
4. **Set Current User** → `CurrentUser.Instance.User = authenticatedUser`
5. **Show Main Window** → `Views/MainWindow.xaml`
6. **Load Dashboard** → Default view on startup

### Navigation Flow

**Main Window Structure:**
```
MainWindow.xaml
├── Sidebar Menu (RadioButtons)
│   ├── Dashboard
│   ├── Bookings
│   ├── Clients
│   ├── Spaces
│   ├── Reports
│   ├── Settings (Admin/Manager only)
│   └── Profile
│
└── Content Area (ContentControl)
    └── Dynamically loaded UserControl views
```

**Navigation Mechanism:**
- Sidebar uses RadioButton elements
- `MainViewModel.SelectedView` property changes
- `ContentControl.Content` binds to `SelectedView`
- Each view is a separate UserControl instance

### Adding a New View

**Step 1:** Create the View
```xml
<!-- Views/MyNewView.xaml -->
<UserControl x:Class="CoworkingIS.Views.MyNewView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:materialDesign="http://materialdesigninxaml.net/winfx/xaml/themes">
    <Grid>
        <!-- Your UI here -->
    </Grid>
</UserControl>
```

**Step 2:** Create the ViewModel
```csharp
// ViewModels/MyNewViewModel.cs
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CoworkingIS.ViewModels
{
    public class MyNewViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
```

**Step 3:** Wire up in code-behind
```csharp
// Views/MyNewView.xaml.cs
using CoworkingIS.ViewModels;

namespace CoworkingIS.Views
{
    public partial class MyNewView : UserControl
    {
        public MyNewView()
        {
            InitializeComponent();
            DataContext = new MyNewViewModel();
        }
    }
}
```

**Step 4:** Add to MainWindow navigation
```csharp
// ViewModels/MainViewModel.cs
private void ShowMyNewView()
{
    SelectedView = new MyNewView();
}

// Add command
public ICommand ShowMyNewViewCommand { get; }

// In constructor
ShowMyNewViewCommand = new RelayCommand(_ => ShowMyNewView());
```

**Step 5:** Add menu item to MainWindow.xaml
```xaml
<RadioButton Command="{Binding ShowMyNewViewCommand}"
             Style="{StaticResource MenuButtonStyle}">
    <StackPanel Orientation="Horizontal">
        <materialDesign:PackIcon Kind="YourIcon" />
        <TextBlock Text="Моё новое окно" />
    </StackPanel>
</RadioButton>
```

### Working with Database

#### Creating Records
```csharp
using (var db = new CoworkingDBEntities())
{
    var newClient = new Client
    {
        ClientType = "Individual",
        FirstName = "Иван",
        LastName = "Иванов",
        Email = "ivan@example.com",
        Phone = "+7 900 123-45-67",
        IsActive = true,
        RegistrationDate = DateTime.Now
    };

    db.Clients.Add(newClient);
    await db.SaveChangesAsync();
}
```

#### Reading Records
```csharp
using (var db = new CoworkingDBEntities())
{
    var clients = await db.Clients
        .Where(c => c.IsActive)
        .OrderBy(c => c.LastName)
        .ToListAsync();
}
```

#### Updating Records
```csharp
using (var db = new CoworkingDBEntities())
{
    var client = await db.Clients.FindAsync(clientId);
    if (client != null)
    {
        client.Email = "newemail@example.com";
        client.ModifiedDate = DateTime.Now;
        client.ModifiedByUserID = CurrentUser.Instance.User.UserID;

        await db.SaveChangesAsync();
    }
}
```

#### Deleting Records (Soft Delete)
```csharp
using (var db = new CoworkingDBEntities())
{
    var client = await db.Clients.FindAsync(clientId);
    if (client != null)
    {
        client.IsActive = false;
        client.ModifiedDate = DateTime.Now;
        client.ModifiedByUserID = CurrentUser.Instance.User.UserID;

        await db.SaveChangesAsync();
    }
}
```

**Note:** This application uses **soft deletes** (setting `IsActive = false`) rather than hard deletes.

---

## Common Tasks

### How to Add a New Feature

1. **Plan the Database Changes** (if needed)
   - Add/modify tables in SQL Server
   - Update Model.edmx from database
   - Regenerate entities using T4 templates

2. **Create the ViewModel**
   - Add to `ViewModels/` directory
   - Implement `INotifyPropertyChanged`
   - Add commands using `RelayCommand`
   - Add business logic and data access

3. **Create the View**
   - Add XAML to `Views/` directory
   - Use Material Design components
   - Bind to ViewModel properties
   - Set DataContext in code-behind

4. **Integrate with Navigation**
   - Add command to `MainViewModel`
   - Add menu item to `MainWindow.xaml`
   - Add role-based visibility if needed

5. **Test the Feature**
   - Run the application
   - Test with different user roles
   - Verify database operations
   - Check error handling

### How to Add Role-Based Permissions

**Option 1: Using CurrentUser Properties**
```xaml
<Button Visibility="{Binding Source={x:Static services:CurrentUser.Instance},
                             Path=AdminVisibility}"/>
```

**Option 2: Using Permission Checks**
```csharp
if (CurrentUser.Instance.IsAdministrator)
{
    // Admin-only logic
}

if (CurrentUser.Instance.CanManageBusinessData)
{
    // Manager and Admin logic
}
```

**Available Permission Properties:**
- `IsAdministrator` - RoleID == 1
- `IsManager` - RoleID == 2
- `IsOperator` - RoleID == 3
- `CanManageSystem` - Admin only
- `CanManageBusinessData` - Admin or Manager
- `CanEdit`, `CanDelete`, `CanCreate` - All authenticated users

**Available Visibility Properties:**
- `AdminVisibility` - Visible for Admins
- `ManagerVisibility` - Visible for Managers
- `EditVisibility` - Visible if CanEdit
- `DeleteVisibility` - Visible if CanDelete

### How to Generate Reports

**Excel Export:**
```csharp
using CoworkingIS.Helpers;

var exporter = new ExcelExporter();
var data = db.Bookings.Include(b => b.Client).ToList();

exporter.ExportBookingsToExcel(data, "bookings.xlsx");
```

**PDF Export:**
```csharp
using CoworkingIS.Helpers;

var pdfExporter = new PdfExporter();
var data = db.Bookings.Include(b => b.Client).ToList();

pdfExporter.ExportBookingsToPdf(data, "bookings.pdf");
```

**See:** `ReportsViewModel.cs` for complete examples.

### How to Add Validation

**ViewModel Validation:**
```csharp
private string _email;
public string Email
{
    get => _email;
    set
    {
        if (_email != value)
        {
            _email = value;
            OnPropertyChanged();
            ValidateEmail();
        }
    }
}

private void ValidateEmail()
{
    if (string.IsNullOrWhiteSpace(Email))
    {
        MessageBox.Show("❌ Email обязателен", "Ошибка");
        return;
    }

    if (!Email.Contains("@"))
    {
        MessageBox.Show("❌ Неверный формат email", "Ошибка");
        return;
    }
}
```

**XAML Validation:**
```xaml
<TextBox materialDesign:HintAssist.Hint="Email"
         Text="{Binding Email, UpdateSourceTrigger=PropertyChanged,
                ValidatesOnDataErrors=True}"/>
```

---

## Security & Authentication

### Authentication Flow

**Login Process:**
```csharp
// In LoginViewModel.cs
private async void Login()
{
    var result = await AuthService.LoginAsync(Username, Password);

    if (result.Success)
    {
        // Set current user
        CurrentUser.Instance.User = result.User;

        // Show main window
        var mainWindow = new MainWindow();
        mainWindow.Show();

        // Close login window
        Application.Current.Windows[0].Close();
    }
    else
    {
        MessageBox.Show($"❌ {result.ErrorMessage}", "Ошибка входа");
    }
}
```

**AuthService Implementation:**
```csharp
// Services/AuthService.cs
public static async Task<LoginResult> LoginAsync(string username, string password)
{
    using (var db = new CoworkingDBEntities())
    {
        var user = await db.Users
            .Include(u => u.Employee)
            .Include(u => u.UserRole)
            .FirstOrDefaultAsync(u => u.Username == username);

        if (user == null || !user.IsActive)
            return new LoginResult { Success = false, ErrorMessage = "Пользователь не найден" };

        if (!PasswordService.VerifyPassword(password, user.PasswordHash))
            return new LoginResult { Success = false, ErrorMessage = "Неверный пароль" };

        // Update last login
        user.LastLoginDate = DateTime.Now;
        await db.SaveChangesAsync();

        return new LoginResult { Success = true, User = user };
    }
}
```

### Password Security

**Hash Password (BCrypt):**
```csharp
using CoworkingIS.Services;

string hashedPassword = PasswordService.HashPassword("mypassword");
// Result: $2a$11$... (BCrypt hash)
```

**Verify Password:**
```csharp
bool isValid = PasswordService.VerifyPassword("mypassword", hashedPassword);
```

**Password Validation:**
```csharp
string errorMessage;
bool isValid = PasswordService.ValidatePassword("mypassword", out errorMessage);

if (!isValid)
{
    MessageBox.Show($"❌ {errorMessage}", "Ошибка");
}
```

**Generate Random Password:**
```csharp
string randomPassword = PasswordService.GenerateRandomPassword(12, includeSpecial: true);
```

**Check Password Strength:**
```csharp
int strength = PasswordService.GetPasswordStrength("mypassword");
// Returns 0 (weak) to 4 (very strong)
```

### Legacy Password Support

The `PasswordService` supports three password formats:

1. **BCrypt** (preferred) - Hashes starting with `$2a$`, `$2b$`, or `$2y$`
2. **MD5** (legacy) - 32-character hexadecimal hashes
3. **Plain text** (fallback) - Direct string comparison

**Note:** New passwords should always use BCrypt. MD5 and plain text are supported only for backward compatibility.

### Session Management

**Current User Singleton:**
```csharp
// Get current user
var currentUser = CurrentUser.Instance.User;

// Check authentication
if (CurrentUser.Instance.IsAuthenticated)
{
    // User is logged in
}

// Access user properties
string fullName = CurrentUser.Instance.FullName;
string email = CurrentUser.Instance.Email;
string initials = CurrentUser.Instance.Initials;

// Check permissions
if (CurrentUser.Instance.IsAdministrator)
{
    // Admin actions
}
```

**Logout:**
```csharp
// In MainViewModel.cs
private void Logout()
{
    CurrentUser.Instance.User = null;

    var loginWindow = new LoginWindow();
    loginWindow.Show();

    Application.Current.MainWindow.Close();
}
```

---

## UI/UX Guidelines

### Material Design Theme

**Custom "Midnight" Theme:**
- Dark slate backgrounds (#1E293B, #0F172A)
- Neon cyan accents (#22D3EE)
- Purple highlights (#A78BFA)
- Extensive gradient usage
- Glassmorphism-inspired cards

### Color Palette

**Primary Colors:**
```xaml
PrimaryBrush: #1E293B (Dark slate)
PrimaryDarkBrush: #0F172A (Darker slate)
NeonCyanBrush: #22D3EE (Bright cyan)
NeonCyanDarkBrush: #06B6D4 (Darker cyan)
AccentBrush: #A78BFA (Light purple)
AccentDarkBrush: #8B5CF6 (Purple)
```

**Neutral Colors:**
```xaml
BackgroundBrush: #F8FAFC (Light gray)
SurfaceBrush: #FFFFFF (White)
TextPrimaryBrush: #1E293B (Dark text)
TextSecondaryBrush: #64748B (Gray text)
BorderBrush: #E2E8F0 (Light border)
```

**Status Colors:**
```xaml
SuccessBrush: #10B981 (Green)
ErrorBrush: #EF4444 (Red)
WarningBrush: #F59E0B (Orange)
InfoBrush: #3B82F6 (Blue)
```

### Common Gradients

**Header Gradient:**
```xaml
<LinearGradientBrush x:Key="HeaderGradient" StartPoint="0,0" EndPoint="1,1">
    <GradientStop Color="#1E293B" Offset="0"/>
    <GradientStop Color="#0F172A" Offset="1"/>
</LinearGradientBrush>
```

**Accent Gradient:**
```xaml
<LinearGradientBrush x:Key="AccentGradient" StartPoint="0,0" EndPoint="1,0">
    <GradientStop Color="#22D3EE" Offset="0"/>
    <GradientStop Color="#A78BFA" Offset="1"/>
</LinearGradientBrush>
```

### Typography

**Font Families:**
- **Primary:** Roboto (embedded TTF)
- **Alternative:** Noto Sans (embedded TTF)
- **Fallback:** Segoe UI (system font)

**Font Sizes:**
- **Heading 1:** 32px, Bold
- **Heading 2:** 24px, SemiBold
- **Heading 3:** 18px, Medium
- **Body:** 14px, Regular
- **Caption:** 12px, Regular

### Common UI Patterns

#### Card Layout
```xaml
<Border Background="{StaticResource SurfaceBrush}"
        BorderBrush="{StaticResource BorderBrush}"
        BorderThickness="1"
        CornerRadius="8"
        Padding="20"
        Margin="10">
    <materialDesign:Card.Effect>
        <DropShadowEffect ShadowDepth="2" BlurRadius="8" Opacity="0.1"/>
    </materialDesign:Card.Effect>

    <!-- Card content -->
</Border>
```

#### Data Grid
```xaml
<DataGrid ItemsSource="{Binding Items}"
          AutoGenerateColumns="False"
          CanUserAddRows="False"
          IsReadOnly="True"
          materialDesign:DataGridAssist.CellPadding="8"
          materialDesign:DataGridAssist.ColumnHeaderPadding="8">
    <DataGrid.Columns>
        <DataGridTextColumn Header="Название" Binding="{Binding Name}"/>
        <!-- More columns -->
    </DataGrid.Columns>
</DataGrid>
```

#### Button Styles
```xaml
<!-- Primary button -->
<Button Content="Сохранить"
        Style="{StaticResource MaterialDesignRaisedButton}"
        Background="{StaticResource NeonCyanBrush}"
        Command="{Binding SaveCommand}"/>

<!-- Secondary button -->
<Button Content="Отмена"
        Style="{StaticResource MaterialDesignOutlinedButton}"
        Command="{Binding CancelCommand}"/>

<!-- Icon button -->
<Button Style="{StaticResource MaterialDesignIconButton}"
        Command="{Binding EditCommand}">
    <materialDesign:PackIcon Kind="Pencil"/>
</Button>
```

#### Input Fields
```xaml
<TextBox materialDesign:HintAssist.Hint="Имя"
         materialDesign:HintAssist.IsFloating="True"
         Text="{Binding FirstName, UpdateSourceTrigger=PropertyChanged}"
         Margin="0,10"/>

<ComboBox materialDesign:HintAssist.Hint="Тип"
          materialDesign:HintAssist.IsFloating="True"
          ItemsSource="{Binding Types}"
          SelectedItem="{Binding SelectedType}"
          DisplayMemberPath="Name"
          Margin="0,10"/>

<DatePicker materialDesign:HintAssist.Hint="Дата"
            materialDesign:HintAssist.IsFloating="True"
            SelectedDate="{Binding Date}"
            Margin="0,10"/>
```

### Charts & Visualizations

**LiveCharts Integration:**
```xaml
<lvc:CartesianChart Series="{Binding SeriesCollection}"
                    LegendLocation="Bottom">
    <lvc:CartesianChart.AxisX>
        <lvc:Axis Title="Период" Labels="{Binding Labels}"/>
    </lvc:CartesianChart.AxisX>
    <lvc:CartesianChart.AxisY>
        <lvc:Axis Title="Сумма" LabelFormatter="{Binding Formatter}"/>
    </lvc:CartesianChart.AxisY>
</lvc:CartesianChart>
```

**In ViewModel:**
```csharp
using LiveCharts;
using LiveCharts.Wpf;

public SeriesCollection SeriesCollection { get; set; }
public string[] Labels { get; set; }
public Func<double, string> Formatter { get; set; }

private void LoadChartData()
{
    SeriesCollection = new SeriesCollection
    {
        new LineSeries
        {
            Title = "Выручка",
            Values = new ChartValues<decimal> { 100, 200, 300, 400 }
        }
    };

    Labels = new[] { "Янв", "Фев", "Мар", "Апр" };
    Formatter = value => value.ToString("C");
}
```

---

## Important File Locations

### Configuration Files
- **App.config** - Database connection strings, EF configuration
- **packages.config** - NuGet package dependencies
- **CoworkingIS.csproj** - MSBuild project configuration

### Entry Points
- **App.xaml.cs** - Application startup logic
- **Views/LoginWindow.xaml** - First window shown
- **Views/MainWindow.xaml** - Main application shell

### Core Services
- **Services/AuthService.cs** - Authentication logic
- **Services/CurrentUser.cs** - User session singleton
- **Services/PasswordService.cs** - Password hashing/validation

### Database
- **Model.edmx** - Entity Framework visual designer
- **Model.Context.cs** - DbContext class (CoworkingDBEntities)
- **{Entity}.cs** - Entity classes (Booking, Client, Space, etc.)

### Utilities
- **Commands/RelayCommand.cs** - ICommand implementation
- **Converters/*.cs** - XAML value converters
- **Helpers/ExcelExporter.cs** - Excel report generation
- **Helpers/PdfExporter.cs** - PDF report generation

### Resources
- **App.xaml** - Global XAML resources (colors, styles, templates)
- **Resources/Roboto/** - Roboto font family (TTF files)
- **Resources/Noto/** - Noto Sans font family (TTF files)

---

## Troubleshooting

### Common Issues

#### 1. "Entity Framework provider not found"

**Solution:** Ensure the connection string in App.config uses `EntityClient` provider:
```xml
<add name="CoworkingDBEntities"
     connectionString="metadata=res://*/Model.csdl|..."
     providerName="System.Data.EntityClient" />
```

#### 2. "Database connection failed"

**Possible causes:**
- SQL Server instance not running
- Incorrect server name in connection string
- Database doesn't exist
- Windows authentication issues

**Solution:**
1. Verify SQL Server is running
2. Check server name: `data source=DESKTOP-VNNK9U7\SQLEXPRESS`
3. Create database if needed
4. Ensure Windows user has access

#### 3. "Cannot update EDMX from database"

**Solution:**
1. Right-click `Model.edmx`
2. Select "Update Model from Database"
3. Select tables/views/procedures to add
4. Click Finish
5. Save all files
6. Rebuild solution

#### 4. "MaterialDesign resources not found"

**Solution:** Ensure App.xaml includes MaterialDesign resources:
```xaml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <materialDesign:BundledTheme BaseTheme="Light"
                                         PrimaryColor="Blue"
                                         SecondaryColor="Cyan"/>
            <ResourceDictionary Source="pack://application:,,,/MaterialDesignThemes.Wpf;component/Themes/MaterialDesignTheme.Defaults.xaml"/>
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

#### 5. "LiveCharts not rendering"

**Solution:**
1. Ensure namespace is declared: `xmlns:lvc="clr-namespace:LiveCharts.Wpf;assembly=LiveCharts.Wpf"`
2. Initialize SeriesCollection in ViewModel constructor
3. Call `OnPropertyChanged(nameof(SeriesCollection))` after loading data

#### 6. "User permissions not working"

**Check:**
1. User is authenticated: `CurrentUser.Instance.IsAuthenticated`
2. User has a role assigned: `CurrentUser.Instance.User.RoleID`
3. Role exists in UserRoles table
4. Use correct permission properties (e.g., `IsAdministrator`)

#### 7. "Password verification always fails"

**Possible causes:**
- Password is BCrypt but being compared as MD5
- Password is MD5 but being compared as BCrypt

**Solution:** Use `PasswordService.VerifyPassword()` which automatically detects format:
```csharp
bool isValid = PasswordService.VerifyPassword(inputPassword, storedHash);
```

### Debugging Tips

#### Enable SQL Logging
```csharp
// In DbContext constructor or App.xaml.cs
db.Database.Log = sql => Debug.WriteLine(sql);
```

#### Check Current User State
```csharp
Debug.WriteLine($"User: {CurrentUser.Instance.User?.Username}");
Debug.WriteLine($"Role: {CurrentUser.Instance.User?.UserRole?.RoleName}");
Debug.WriteLine($"Is Admin: {CurrentUser.Instance.IsAdministrator}");
```

#### Verify Database Connection
```csharp
using (var db = new CoworkingDBEntities())
{
    bool canConnect = db.Database.Exists();
    Debug.WriteLine($"Database exists: {canConnect}");
}
```

---

## Best Practices for AI Assistants

### When Working with This Codebase

1. **Always use Russian for UI text** - All user-facing strings should be in Russian (Cyrillic)

2. **Follow MVVM strictly** - Keep business logic in ViewModels, not Views

3. **Use async/await** - All database operations should be asynchronous:
   ```csharp
   await db.SaveChangesAsync();
   var items = await db.Items.ToListAsync();
   ```

4. **Implement audit fields** - Always set CreatedDate, CreatedByUserID, etc.

5. **Use soft deletes** - Set `IsActive = false` instead of deleting records

6. **Check permissions** - Use `CurrentUser.Instance` properties for role-based logic

7. **Validate input** - Always validate user input before saving to database

8. **Handle errors gracefully** - Use try-catch and show user-friendly error messages with emoji

9. **Use Material Design** - Stick to the established Material Design patterns

10. **Test with different roles** - Verify features work correctly for Admin, Manager, and Operator

### Code Quality Checklist

Before committing changes:
- [ ] Code follows existing naming conventions
- [ ] Russian text for all UI elements
- [ ] INotifyPropertyChanged implemented for all ViewModel properties
- [ ] Commands use RelayCommand pattern
- [ ] Database operations are async
- [ ] Audit fields are populated
- [ ] Input validation is in place
- [ ] Error handling with user-friendly messages
- [ ] Role-based permissions are enforced
- [ ] Material Design theme is consistent
- [ ] No hardcoded strings (use resource files for localization if needed)

---

## Additional Resources

### External Documentation

- **WPF Documentation:** https://learn.microsoft.com/en-us/dotnet/desktop/wpf/
- **Entity Framework 6:** https://learn.microsoft.com/en-us/ef/ef6/
- **Material Design In XAML:** https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit
- **LiveCharts:** https://lvcharts.net/
- **BCrypt.Net:** https://github.com/BcryptNet/bcrypt.net
- **ClosedXML:** https://github.com/ClosedXML/ClosedXML
- **QuestPDF:** https://www.questpdf.com/

### Project-Specific Resources

- **Database:** SQL Server on `DESKTOP-VNNK9U7\SQLEXPRESS` (CoworkingDB)
- **Build Tool:** MSBuild (Visual Studio 2015+)
- **Target Framework:** .NET Framework 4.8
- **Language Version:** C# 8.0

---

## Changelog

### 2025-11-13 - Initial Documentation
- Created comprehensive CLAUDE.md
- Documented all major systems and patterns
- Added troubleshooting guide
- Included code examples for common tasks

---

**End of CLAUDE.md**

For questions or updates to this documentation, please review recent code changes and update accordingly.
