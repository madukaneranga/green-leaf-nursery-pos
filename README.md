# Green Leaf Nursery POS

A Windows desktop point-of-sale app for nurseries and garden centers. Built with **WinUI 3** and backed by **Supabase** for authentication, inventory, sales, and reporting.

## Features

- **Checkout** — Search products, manage a cart, apply tax, accept cash or card, print receipts
- **Customers** — Store customer contact details and link sales to customers
- **Reports** — View daily sales summaries and transaction history
- **Products** *(admin)* — Add, edit, and deactivate product catalog entries
- **Inventory** *(admin)* — Track stock levels and low-stock alerts
- **Role-based access** — Admin and staff roles with Supabase Row Level Security

## Tech stack

| Layer | Technology |
|-------|------------|
| UI | WinUI 3 (.NET 8) |
| MVVM | CommunityToolkit.Mvvm |
| Backend | Supabase (Auth, Postgres, RLS) |
| Installer | Inno Setup 6 |

## Prerequisites

- [**.NET 8 SDK**](https://dotnet.microsoft.com/download/dotnet/8.0)
- Windows 10 (1809+) or Windows 11
- A [Supabase](https://supabase.com) project

For building the Windows installer, also install [Inno Setup 6](https://jrsoftware.org/isinfo.php). See [BUILD-SETUP.md](BUILD-SETUP.md) for full installer instructions.

## Supabase setup

1. Create a Supabase project.
2. Open the **SQL Editor** and run the schema in [`supabase/schema.sql`](supabase/schema.sql).
3. In **Authentication**, create user accounts for your staff.
4. Insert matching rows in the `profiles` table for each user (`admin` or `staff` role).

## Configuration

Copy or edit `appsettings.json` in the project root:

```json
{
  "Supabase": {
    "Url": "https://your-project.supabase.co",
    "AnonKey": "your-anon-key"
  }
}
```

Find the URL and anon key under **Project Settings → API** in the Supabase dashboard.

## Run from source

```powershell
cd f:\GITHUB\POS1
dotnet build
dotnet run
```

Sign in with a Supabase user that has a corresponding `profiles` row.

## Build installer

To produce a distributable setup `.exe`:

```powershell
.\build-setup.ps1
```

Output: `dist\NurseryPOS-Setup-<version>-x64.exe`

See [BUILD-SETUP.md](BUILD-SETUP.md) for version bumps, troubleshooting, and manual build steps.

## Project structure

```
POS1/
├── Views/           # WinUI pages (Login, POS, Products, etc.)
├── ViewModels/      # MVVM view models
├── Services/        # Supabase, session, receipt printing
├── Models/          # Data models
├── supabase/        # Database schema
├── installer/       # Inno Setup script
├── build-setup.ps1  # Build app + installer
└── appsettings.json # Supabase connection settings
```

## License

Private / unlicensed — add a license file if you plan to open-source or distribute this project.
