# RunUp: Race Registration

A web application for street races in Poland. Runners find a race, view the route on a map, sign up and check their results. Organisers manage races, entries and finish times in a separate panel. The interface is in Polish.

**Stack:** C#, ASP.NET Core MVC (.NET 10), Entity Framework Core, SQLite, ASP.NET Core Identity, Leaflet, Bootstrap

![Organiser dashboard with sign-ups, revenue and how full each distance is](docs/admin.jpg)

![A 5 km race route on a street map of Gdańsk, with the start, finish and each kilometre marked](docs/route-map.jpg)

## Features

**Runners**

- Search races, filter by city and sort
- See each route on an OpenStreetMap map
- Sign up for a distance, with participant limits and a minimum age of 16
- View results with places by gender and age category
- Follow personal records and past races in a profile

**Organisers**

- Dashboard with sign-ups by month, revenue, top clubs and how full each distance is
- Create and edit races and distances, and draw routes on the map
- Assign start numbers and enter finish times

## Screenshots

| Race calendar with live availability | Managing a race as an organiser |
| --- | --- |
| ![Race calendar](docs/races.jpg) | ![Race management page](docs/manage-race.jpg) |
| **Results: your own place is highlighted** | **Runner profile with personal records** |
| ![Race ranking](docs/ranking.jpg) | ![Runner profile](docs/profile.jpg) |

![Home page](docs/home.jpg)

## Under the hood

- Controllers depend on service interfaces; all database queries live in `RunUp/Services/`
- Two roles, `Admin` and `User`, enforced with `[Authorize]`
- Custom validation attributes (`FutureDate`, `MinimumAge`) that work on the server and in the browser
- Custom tag helpers: a status badge and an accessible progress bar
- LINQ queries with grouping, projections and aggregates for rankings and statistics

## Data model

```mermaid
erDiagram
    Race ||--o{ Distance : has
    Distance ||--o{ Registration : has
    User ||--o{ Registration : makes
```

Deleting a race also deletes its distances, but a distance that has entries cannot be deleted.

## Run it

Requires the .NET 10 SDK.

```bash
cd RunUp
dotnet run
```

The first start creates the database and fills it with sample data: 22 races in 13 cities and about 19,000 entries. This can take a moment.

Demo accounts, for local use only:

| Role | Email | Password |
| --- | --- | --- |
| Admin | `admin@test.pl` | `Admin123!` |
| User | `user@test.pl` | `User123!` |

## About

University project. Races, people and results are fictional. Photos come from Wikimedia Commons; authors and licences are listed in the page footer.

The `Tutorial/` folder holds Microsoft's MvcMovie tutorial, completed as the first part of the assignment.
