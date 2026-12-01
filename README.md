# Event Ticketing System

A VB.NET WinForms desktop application for selling and checking in event tickets.
It was started as two screens (a login form and a dashboard skeleton) and is now
a working local application backed by SQLite.

## Features

- **Login** against users stored in the database, with clear and exit actions.
- **Dashboard** with live totals: events, tickets sold, checked in and revenue.
- **Manage Events** — every event with date, venue, capacity, seats sold and price.
- **Customers** — registered users and their role.
- **Ticket Bookings** — issued tickets with status and issue time.
- **Payments** — money collected per event, refunded tickets excluded.
- **Verify Tickets** — type a ticket code at the gate; a valid ticket is admitted
  once, and used, refunded or unknown codes are rejected with a reason.
- **Reports** — per-event capacity, sold, checked in, fill percentage and revenue.
- **Settings** — application version, database location and the signed-in user.
- **Logout** returns to the login screen.

## Requirements

- Windows 10/11
- Visual Studio 2022 with the **.NET desktop development** workload, or the .NET SDK
- The project targets `net10.0-windows`; change `TargetFramework` in
  `EventTicketingSystem.vbproj` if you use an older SDK

## Run

Open `EventTicketingSystem.slnx` in Visual Studio and press **F5**, or from a
terminal:

```bash
dotnet run
```

On first run the application creates `ticketing.db` next to the executable and
seeds one demo event.

## Demo accounts

| Username | Password | Role |
|---|---|---|
| `organizer` | `admin123` | ORGANIZER |
| `scanner` | `scan123` | SCANNER |

Demo event: **Demo Tech Meetup**, Kali Community Hall, 31 Dec 2027 19:00,
50 seats, 25.00 per ticket.

## Project structure

| File | Purpose |
|---|---|
| `Form1.vb` / `Form1.Designer.vb` | Login form (`frmlogin`): sign in, clear, exit |
| `frmDashboard.vb` | Dashboard designer and sidebar layout |
| `frmDashboardCode.vb` | Dashboard behaviour: sections, queries, ticket verification |
| `Form2.resx` | Legacy dashboard image resource kept from the original project |
| `DataStore.vb` | SQLite schema, seed data, login, queries and check-in |
| `variables.txt` | Every variable and field: type and reason, grouped |
| `EventTicketingSystem.vbproj` | Project file, including the SQLite package |

## Database

SQLite is accessed with `Microsoft.Data.Sqlite`. Tables:

- `users` — id, username, password, full_name, role, created_at
- `events` — id, name, venue, event_date, capacity, price_cents, status, created_at
- `orders` — id, event_id, buyer_name, buyer_email, quantity, amount_cents, status, created_at
- `tickets` — id, order_id, event_id, code, buyer_name, seat_no, status, gate, issued_at, checked_in_at

Money is stored as an integer number of cents and formatted only for display, so
totals stay exact.

## Notes and limitations

- Passwords are stored in clear text for the classroom demo; hashing belongs to a
  later phase.
- The database file is local to the machine running the application.
- The application has been built (tested with the .NET SDK targeting
  `net6.0-windows` for cross-platform verification); the GUI itself runs on
  Windows and has not been exercised here.
