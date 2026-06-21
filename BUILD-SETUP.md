# Build Setup Installer

Steps to create the Windows setup file for **Green Leaf Nursery POS**.

## One-time setup

### 1. Install .NET 8 SDK

Verify it is installed:

```powershell
dotnet --version
```

### 2. Install Inno Setup 6

Required to build the setup `.exe`:

```powershell
winget install JRSoftware.InnoSetup
```

Or download from [Inno Setup](https://jrsoftware.org/isinfo.php).

## Create the installer

### 3. Open PowerShell in the project folder

```powershell
cd f:\GITHUB\POS1
```

### 4. Optional: update app version

Edit `NurseryPOS.csproj` and change:

```xml
<Version>1.0.0</Version>
```

The setup filename includes this version.

### 5. Optional: configure Supabase before building

Edit `appsettings.json` if you want default Supabase settings included in the installer.

### 6. Run the build script

```powershell
.\build-setup.ps1
```

This script:

1. Builds the app with `dotnet build -c Release`
2. Builds the installer with Inno Setup

Do not use `dotnet publish` for the installer. Publish trimming breaks this WinUI app and makes it crash on startup.

### 7. Get the setup file

When the script finishes, the installer is here:

```
dist\NurseryPOS-Setup-<version>-x64.exe
```

Example:

```
f:\GITHUB\POS1\dist\NurseryPOS-Setup-1.0.0.0-x64.exe
```

Share that file with users. They run it to install the app.

## Manual method

Use this if the script cannot find Inno Setup.

**Build:**

```powershell
cd f:\GITHUB\POS1
dotnet build -c Release
```

**Build setup:**

```powershell
& "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe" "f:\GITHUB\POS1\installer\NurseryPOS.iss"
```

If Inno Setup is installed in Program Files, use:

```powershell
& "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe" "f:\GITHUB\POS1\installer\NurseryPOS.iss"
```

## What the installer does

- Installs to `%LocalAppData%\Programs\Green Leaf Nursery POS`
- Creates Start menu and desktop shortcuts with the app icon
- Adds an uninstall entry in Windows Settings
- Keeps an existing `appsettings.json` on upgrade

## Uninstall

1. Open **Settings → Apps → Installed apps**
2. Find **Green Leaf Nursery POS**
3. Click **Uninstall**

Or uninstall from the Start menu shortcut.

## Troubleshooting

If the app does not open after installing an older setup:

1. Uninstall the old version from Windows Settings
2. Run `.\build-setup.ps1` again to create a fresh setup
3. Install the new `dist\NurseryPOS-Setup-*.exe`

## Project files

| File | Purpose |
|------|---------|
| `build-setup.ps1` | Build app + create setup in one command |
| `installer\NurseryPOS.iss` | Inno Setup script |
| `dist\` | Output folder for the setup `.exe` |

## Quick checklist

1. Install .NET 8 SDK
2. Install Inno Setup 6
3. `cd f:\GITHUB\POS1`
4. `.\build-setup.ps1`
5. Copy `dist\NurseryPOS-Setup-*.exe` to users
