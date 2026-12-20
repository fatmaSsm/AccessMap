# AccessMap || 🗺️

AccessMap is an accessibility-focused campus navigation application developed for Muğla Sıtkı Koçman University (MSKÜ). It helps users plan routes between campus locations based on their mobility needs and report obstacles that may affect pedestrian access.

The project was developed as part of an Object-Oriented Programming course using C# and Windows Forms.

## Features

- Interactive campus map with 28 predefined locations
- Route calculation on a campus pedestrian road network using Dijkstra's algorithm
- Four route preferences:
  - **Shortest Route:** uses available walking paths, including stairs
  - **Accessible Route (Shortest):** avoids known stairs and unpaved paths
  - **Accessible Route (Away from Roads):** prioritizes pedestrian paths over vehicle roads
  - **Accessible Route (Mapped Paths):** prioritizes paths recorded in OpenStreetMap over manually added paths
- Distance, estimated travel time, and route suitability information
- User registration, login, profile management, and password changes
- Map-based obstacle reporting with optional photos
- Administrator review, approval, rejection, and resolution of obstacle reports
- Temporary and permanent obstacle management, integrated into route calculation
- Notifications and route history
- Local JSON-based data persistence

## Technologies

| Technology | Purpose |
| --- | --- |
| C# / .NET 8 | Application logic and development |
| Windows Forms | Desktop user interface |
| Class Library | Separation of business logic from UI |
| Dijkstra's algorithm | Route calculation |
| Microsoft WebView2 | Integration of the interactive web map |
| Leaflet | Map visualization |
| OpenStreetMap | Campus road network data |
| System.Text.Json | Local data storage |
| PBKDF2 (SHA-256) | Salted password hashing |

## Project Structure

```text
AccessMap.sln
AccessMap/
├── Arayuz/          # Shared UI components and helpers
├── Harita/          # HTML map, JavaScript and Leaflet assets
├── Properties/     # Application resources
└── Frm*.cs         # Windows Forms screens

AccessMap.Core/
├── Guvenlik/       # Password hashing
├── Harita/         # Campus locations and road network
├── Models/         # Domain models
├── RotaYontemleri/ # Route strategies
├── Servisler/      # User, obstacle and notification services
└── Veri/           # Embedded campus road network data
```

The Windows Forms project references the independent `AccessMap.Core` class library. The core contains the routing algorithm, domain models, validation, and services, while the UI handles presentation and user interaction.

## Object-Oriented Programming

| Principle | Implementation |
| --- | --- |
| Encapsulation | Validated properties in `Kullanici` and controlled updates in `Rota` |
| Constructors | Initialization and validation of domain objects |
| Inheritance | `Yonetici` derives from `Kullanici`; forms share `TemelForm` |
| Abstraction | `RotaSecimYontemi` defines common routing behavior |
| Interfaces | `IRotaYontemi` defines the contract for route methods |
| Polymorphism | Different route objects are accessed through the same interface |
| Virtual methods and overriding | Route filtering, cost calculation, and user permission behavior |

## Getting Started

### Requirements

- Windows 10 or Windows 11
- Visual Studio 2022 with the **.NET desktop development** workload, or the .NET 8 SDK
- Microsoft Edge WebView2 Runtime
- Internet connection for map tiles (route calculation uses the embedded road network)

### Run with Visual Studio

1. Clone or download this repository.
2. Open `AccessMap.sln` in Visual Studio.
3. Restore NuGet packages.
4. Set `AccessMap` as the startup project.
5. Press **F5** to run the application.

### Run from the command line

From the solution directory on Windows:

```powershell
dotnet restore AccessMap.sln
dotnet build AccessMap.sln
dotnet run --project AccessMap/AccessMap.csproj
```

Create a standard account from the registration screen. A local demonstration administrator is created automatically on first launch:

- Email: `yonetici@accessmap.local`
- Password: `Yonetici2026`

These are demo-only credentials; change the password before broader use. The application stores data locally in `%LocalAppData%\AccessMap\accessmap_veri.json`, not in a shared server database.

## Current Limitations

This is an educational desktop prototype, not a verified accessibility or real-time navigation service. Some building entrance coordinates are approximate, and slope, ramp, wheelchair-accessibility and path-surface information may be missing. Route labels and suitability estimates reflect the available road network data only and do not guarantee that a route is fully accessible. Manually added paths may also have positional inaccuracies.

Obstacle reports and account data are local to the installation. A centralized database, on-site accessibility verification, and a mobile version are possible future improvements.

## Map Data and Credits

Campus road network data is derived from [OpenStreetMap](https://www.openstreetmap.org/copyright) and includes manually added or corrected path segments. OpenStreetMap data is attributed to © OpenStreetMap contributors under the ODbL, as identified in the embedded dataset. The map uses [Leaflet](https://leafletjs.com/) (its license is included with the bundled assets) and CARTO map tiles.

---

## 📬 Contact

Fatma Susam

[![GitHub](https://img.shields.io/badge/GitHub-fatmaSsm-181717?style=for-the-badge&logo=github)](https://github.com/fatmaSsm)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-Connect-0A66C2?style=for-the-badge&logo=linkedin)](https://www.linkedin.com/in/fatma-susam/)

---
