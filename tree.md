.
├── Ankany
│   ├── Ankany.csproj
│   ├── AnkanyDatabase.db
│   ├── appsettings.Development.json
│   ├── appsettings.json
│   ├── bin
│   │   └── Debug
│   ├── Components
│   │   ├── App.razor
│   │   ├── _Imports.razor
│   │   ├── Layout
│   │   ├── Pages
│   │   └── Routes.razor
│   ├── Controllers
│   │   └── AuthController.cs
│   ├── obj
│   │   ├── Ankany.csproj.nuget.dgspec.json
│   │   ├── Ankany.csproj.nuget.g.props
│   │   ├── Ankany.csproj.nuget.g.targets
│   │   ├── Debug
│   │   ├── project.assets.json
│   │   └── project.nuget.cache
│   ├── Program.cs
│   ├── Properties
│   │   └── launchSettings.json
│   └── wwwroot
│       ├── app.css
│       ├── favicon.png
│       └── lib
├── Ankany.Application
│   ├── Ankany.Application.csproj
│   ├── Class1.cs
│   ├── Common
│   │   ├── AuthResult.cs
│   │   ├── JwtSettings.cs
│   │   └── Roles.cs
│   ├── Entities
│   │   ├── ApplicationRole.cs
│   │   ├── ApplicationUser.cs
│   │   ├── Equipement.cs
│   │   ├── IndisponibiliteSalle.cs
│   │   ├── Notification.cs
│   │   ├── Reservation.cs
│   │   ├── Salle.cs
│   │   └── SalleEquipement.cs
│   ├── obj
│   │   ├── Ankany.Application.csproj.nuget.dgspec.json
│   │   ├── Ankany.Application.csproj.nuget.g.props
│   │   ├── Ankany.Application.csproj.nuget.g.targets
│   │   ├── project.assets.json
│   │   └── project.nuget.cache
│   └── Services
│       └── Interfaces
├── Ankany.Client
│   ├── Ankany.Client.csproj
│   ├── bin
│   │   └── Debug
│   ├── _Imports.razor
│   ├── obj
│   │   ├── Ankany.Client.csproj.nuget.dgspec.json
│   │   ├── Ankany.Client.csproj.nuget.g.props
│   │   ├── Ankany.Client.csproj.nuget.g.targets
│   │   ├── Debug
│   │   ├── project.assets.json
│   │   └── project.nuget.cache
│   ├── Pages
│   │   ├── Counter.razor
│   │   └── Login.razor
│   ├── Program.cs
│   └── wwwroot
│       ├── appsettings.Development.json
│       └── appsettings.json
├── Ankany.Infrastructure
│   ├── Ankany.Infrastructure.csproj
│   ├── Class1.cs
│   ├── Email
│   │   ├── EmailSettings.cs
│   │   └── SmtpSender.cs
│   ├── Identity
│   │   ├── CurrentUserService.cs
│   │   ├── IdentityService.cs
│   │   └── JwtTokenGenerator.cs
│   ├── Migrations
│   │   ├── 20260728204554_AddRoleSeeder.cs
│   │   ├── 20260728204554_AddRoleSeeder.Designer.cs
│   │   └── ApplicationDbContextModelSnapshot.cs
│   ├── obj
│   │   ├── Ankany.Infrastructure.csproj.nuget.dgspec.json
│   │   ├── Ankany.Infrastructure.csproj.nuget.g.props
│   │   ├── Ankany.Infrastructure.csproj.nuget.g.targets
│   │   ├── project.assets.json
│   │   └── project.nuget.cache
│   └── Persistence
│       ├── ApplicationDbContext.cs
│       ├── Configurations
│       ├── IdentitySeeder.cs
│       └── Seed
├── Ankany.Shared
│   ├── Ankany.Shared.csproj
│   ├── Class1.cs
│   ├── Models
│   │   ├── Dtos
│   │   ├── Equipement.cs
│   │   ├── IndisponibiliteSalle.cs
│   │   ├── Notification.cs
│   │   ├── Reservation.cs
│   │   ├── Salle.cs
│   │   ├── SalleEquipement.cs
│   │   └── Utilisateur.cs
│   └── obj
│       ├── Ankany.Shared.csproj.nuget.dgspec.json
│       ├── Ankany.Shared.csproj.nuget.g.props
│       ├── Ankany.Shared.csproj.nuget.g.targets
│       ├── project.assets.json
│       └── project.nuget.cache
├── Ankany.sln
├── note.txt
└── tree.md

37 directories, 81 files
