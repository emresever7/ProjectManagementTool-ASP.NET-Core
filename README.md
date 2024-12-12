# ProjectManagementTool - Kanban Board Management System

A robust ASP.NET Core 9.0 web application built with Razor Pages for collaborative task and project management using a Kanban board approach.

## Overview

Project Management Tool is a comprehensive workspace and project management solution that allows teams to organize their work through intuitive Kanban boards. Users can create workspaces, define boards with customizable lists, and manage cards to track project progress.

## Features

### Core Functionality
- **Workspaces**: Create and manage multiple isolated workspaces for different projects or teams
- **Boards**: Organize boards within workspaces to structure different project phases or components
- **Lists**: Customize lists (e.g., Todo, In Progress, Done) within each board
- **Cards**: Create detailed cards to represent individual tasks with descriptions and assignments
- **User Management**: Assign users to workspaces and boards with role-based access control

### User Capabilities
- **Authentication & Authorization**: User registration, login, and password management
- **Role-Based Access Control**: Admin, workspace users, and board-level permissions
- **User Assignment**: Assign multiple users to workspaces and cards
- **Account Management**: View and manage user profiles and permissions

## Technology Stack

- **Framework**: ASP.NET Core 9.0
- **UI**: Razor Pages
- **ORM**: Entity Framework Core 9.0
- **Database**: SQL Server
- **Authentication**: ASP.NET Core Identity
- **Language**: C# with nullable reference types and implicit usings

## Project Structure

```
CapstoneProjectV6/
├── Entity/                    # Domain models
│   ├── ApplicationUser.cs     # User entity
│   ├── ApplicationRole.cs     # Role entity
│   ├── Workspace.cs           # Workspace entity
│   ├── Board.cs               # Board entity
│   ├── List.cs                # List entity
│   ├── Card.cs                # Card entity
│   ├── WorkspaceUser.cs       # Workspace membership
│   ├── BoardUser.cs           # Board membership
│   └── CardUser.cs            # Card assignment
├── Controllers/               # ASP.NET Core controllers
│   ├── HomeController.cs
│   ├── AccountController.cs
│   ├── AdminController.cs
│   ├── WorkspaceController.cs
│   ├── BoardController.cs
│   ├── ListController.cs
│   └── CardController.cs
├── Views/                     # Razor Pages views
├── Data/                      # Database context
│   └── ApplicationDbContext.cs
├── Models/                    # View models
│   ├── LoginViewModel.cs
│   ├── RegisterViewModel.cs
│   ├── AdminUserViewModel.cs
│   ├── RoleEditViewModel.cs
│   └── AccountIndexViewModel.cs
├── Migrations/                # EF Core migrations
└── Program.cs                 # Application startup configuration
```

## Database Schema

### Key Entities

**ApplicationUser**
- Represents application users
- Extends ASP.NET Core Identity's IdentityUser

**Workspace**
- Top-level container for organizing work
- Contains multiple boards
- Has associated users through WorkspaceUser

**Board**
- Represents a project or workflow stage
- Belongs to a workspace
- Contains multiple lists
- Has associated users through BoardUser

**List**
- Represents a column on a board (e.g., Todo, In Progress, Done)
- Contains multiple cards

**Card**
- Represents an individual task
- Belongs to a list
- Can be assigned to multiple users through CardUser

**Relationships**
- Workspace → Board (1:Many)
- Board → List (1:Many)
- List → Card (1:Many)
- WorkspaceUser (Many-to-Many: Application User ↔ Workspace)
- BoardUser (Many-to-Many: ApplicationUser ↔ Board)
- CardUser (Many-to-Many: ApplicationUser ↔ Card)

## API/Features Overview

### Account Management
- User registration and login
- Password change functionality
- User profile management

### Admin Panel
- User and role management
- System administration features

### Workspace Management
- Create, read, update, and delete workspaces
- Manage workspace members and permissions
- View workspace details and associated boards

### Board Management
- Create and organize boards within workspaces
- Manage board members
- Delete and edit boards
- View board details with all lists and cards

### List Management
- Create lists within boards
- Edit and delete lists
- Organize cards within lists

### Card Management
- Create detailed cards/tasks
- Assign cards to team members
- Move cards between lists
- View, edit, and delete cards
- Track card details and descriptions

## Usage Examples

### Creating a Workspace
1. Log in to your account
2. Navigate to the Workspaces section
3. Click "Create New Workspace"
4. Enter workspace details and members
5. Click "Create"

### Managing a Board
1. Select a workspace
2. Choose or create a board
3. Organize lists (Todo, In Progress, Done, etc.)
4. Create and manage cards within lists

### Assigning Tasks
1. Open a board
2. Create a new card in the appropriate list
3. Add card details and description
4. Assign to team members
5. Move cards between lists as work progresses

## Configuration

Edit `appsettings.json` to configure:
- Database connection string
- Application URLs
- Authentication settings
- Email/notification settings (if applicable)

## Development

### Building the Project
```bash
dotnet build
```

### Database Migrations
```bash
# Create a new migration
dotnet ef migrations add MigrationName

# Apply migrations
dotnet ef database update

# Remove last migration
dotnet ef migrations remove
```

## Troubleshooting

### Database Connection Issues
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Ensure user has appropriate permissions
<>
### Migration Errors
- Delete `Migrations` folder and `appsettings.json` secrets
- Run `dotnet ef migrations add InitialCreate`
- Run `dotnet ef database update`

### Authentication Issues
- Clear browser cookies
- Verify Identity configuration in `Program.cs`
- Check user roles and permissions

## Security Considerations

- Uses ASP.NET Core Identity for authentication
- Role-based authorization for resource access
- SQL Server with prepared statements via EF Core
- Validates user input through view models
- CSRF protection enabled

## Future Enhancements

Potential features for future versions:
- Real-time collaboration with SignalR
- File attachments to cards
- Activity history and audit logging
- Automated notifications and reminders
- Advanced filtering and search
- Export/import functionality
- Agile sprint planning tools
- Analytics and reporting dashboards

## Changelog

### Version 6.0
- Initial release with core Kanban board functionality
- User management and authentication
- Role-based access control
- Workspace, board, list, and card management

---

**Last Updated**: January 2025
**Framework**: ASP.NET Core 9.0
**Database**: SQL Server with Entity Framework Core 9.0
