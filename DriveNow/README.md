# DriveNow — Car Rental Management System

DriveNow is a web-based Car Rental Management System built with **Blazor Web App (.NET 10)**, **C#**, and **Bootstrap** for my Full Stack Development 1 final project. It lets staff log in, check fleet stats on the dashboard, manage cars and bookings, and browse rental branch locations.

---

## Project Overview

The app connects to three REST API endpoints (cars, bookings, and locations) through dedicated
C# service classes using HttpClient. 
It uses reusable Blazor components, form validation with Data Annotations and 
EditForm, protected routes, and responsive Bootstrap styling.

---

## What It Can Do

* Login & Session Handling:** Staff can sign in and out via AuthService. Protected pages
* redirect to /login if you are not logged in.
* Dashboard: Shows summary cards (DashboardCard) for Total Cars, Available Cars, Active Bookings, and Total Locations, plus quick links to each section.
* Cars Management: View all vehicles, search by text, filter by availability, add new cars, edit existing cars, and delete cars (with ConfirmDeleteModal and 409 Conflict handling if a car has active bookings).
* Bookings Management: View bookings, create new bookings with date/customer validation and cost preview, prevent overlapping bookings (409 Conflict), and cancel/delete bookings.
* Locations (Read-Only): View all branches from the read-only Locations API, search by branch/city/county, and open a details modal with branch info and an embedded Google Map.

---

## APIs Used

| Service         | Endpoint                           | Methods Used           | Notes |
|:----------------|:-----------------------------------|:-----------------------| :--- |
| CarService      | https://egolance.com/api/cars      | GET, POST, PUT, DELETE | Full CRUD for cars |
| BookingService  | https://egolance.com/api/bookings  | GET, POST, DELETE      | Create, view, and delete bookings |
| LocationService | https://egolance.com/api/locations | GET                    | Read-only (no add/edit/delete) |

---

## Reusable Components

* DashboardCard.razor — KPI cards on the Dashboard
* SearchBox.razor — Search bar with two-way binding and a Clear button
* ConfirmDeleteModal.razor — Confirmation dialog before deleting cars or bookings
* AppAlert.razor — Dismissible alert banner for errors, conflicts, and success messages
* NavMenu.razor — Sidebar navigation with active link styling


## How to Run It

### Requirements
* .NET 10 SDK**
* JetBrains Rider**, Visual Studio, or VS Code
* Internet access to reach https://egolance.com/api/...

### Steps

1. Clone the repository:
   ```bash
   git clone [https://github.com/Babu0607/DriveNow.git](https://github.com/Babu0607/DriveNow)
   cd DriveNow

![login page.png](../../../Desktop/login%20page.png)
![dashboard page.png](../../../Desktop/dashboard%20page.png)
![car all list page.png](../../../Desktop/car%20all%20list%20page.png)
![searching car.png](../../../Desktop/searching%20car.png)
![creating new car.png](../../../Desktop/creating%20new%20car.png)
![creating done cars page.png](../../../Desktop/creating%20done%20cars%20page.png)
![add new car.png](../../../Desktop/add%20new%20car.png)
![rental all bookings.png](../../../Desktop/rental%20all%20bookings.png)
![create  new booking.png](../../../Desktop/create%20%20new%20booking.png)
![searching rental locations.png](../../../Desktop/searching%20rental%20locations.png)
![rental booking search.png](../../../Desktop/rental%20booking%20search.png)
![Location.png](../../../Desktop/Location.png)
![all location.png](../../../Desktop/all%20location.png)
