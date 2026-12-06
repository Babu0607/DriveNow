# DriveNow — Car Rental Management System

DriveNow is a web-based Car Rental Management System built with **Blazor Web App (.NET 10)**, **C#**, and **Bootstrap** for my Full Stack Development 1 final project. It lets staff log in, check fleet stats on the dashboard, manage cars and bookings, and browse rental branch locations.

---

## Project Overview

The app connects to three REST API endpoints (`cars`, `bookings`, and `locations`) through dedicated C# service classes using `HttpClient`. It uses reusable Blazor components, form validation with Data Annotations and `EditForm`, protected routes, and responsive Bootstrap styling.

---

## What It Can Do

* **Login & Session Handling:** Staff can sign in and out via `AuthService`. Protected pages redirect to `/login` if you are not logged in.
* **Dashboard:** Shows summary cards (`DashboardCard`) for Total Cars, Available Cars, Active Bookings, and Total Locations, plus quick links to each section.
* **Cars Management:** View all vehicles, search by text, filter by availability, add new cars, edit existing cars, and delete cars (with `ConfirmDeleteModal` and `409 Conflict` handling if a car has active bookings).
* **Bookings Management:** View bookings, create new bookings with date/customer validation and cost preview, prevent overlapping bookings (`409 Conflict`), and cancel/delete bookings.
* **Locations (Read-Only):** View all branches from the read-only Locations API, search by branch/city/county, and open a details modal with branch info and an embedded Google Map.

---

## APIs Used

| Service | Endpoint | Methods Used | Notes |
| :--- | :--- | :--- | :--- |
| `CarService` | `[https://egolance.com/api/cars](https://egolance.com/api/cars)` | `GET`, `POST`, `PUT`, `DELETE` | Full CRUD for cars |
| `BookingService` | `[https://egolance.com/api/bookings](https://egolance.com/api/bookings)` | `GET`, `POST`, `DELETE` | Create, view, and delete bookings |
| `LocationService` | `[https://egolance.com/api/locations](https://egolance.com/api/locations)` | `GET` | Read-only (no add/edit/delete) |

---

## Reusable Components

* `DashboardCard.razor` — KPI cards on the Dashboard
* `SearchBox.razor` — Search bar with two-way binding and a Clear button
* `ConfirmDeleteModal.razor` — Confirmation dialog before deleting cars or bookings
* `AppAlert.razor` — Dismissible alert banner for errors, conflicts, and success messages
* `NavMenu.razor` — Sidebar navigation with active link styling

---

## How to Run It

### Requirements
* **.NET 10 SDK**
* **JetBrains Rider**, Visual Studio, or VS Code
* Internet access to reach `[https://egolance.com/api/](https://egolance.com/api/)...`

### Steps

1. Clone the repository:
   ```bash
   git clone https://github.com/Babu0607/DriveNow.git
   cd DriveNow


## Screenshots

### 1. Login
![Login Page](screenshots/login-page.png)

### 2. Dashboard
![Dashboard Page](screenshots/dashboard-page.png)

### 3. Cars
![All Cars List](screenshots/car-all-list-page.png)
![Searching Car](screenshots/searching-car.png)
![Creating New Car](screenshots/creating-new-car.png)
![Add New Car](screenshots/add-new-car.png)
![Creating Done Cars Page](screenshots/creating-done-cars-page.png)

### 4. Bookings
![Rental All Bookings](screenshots/rental-all-bookings.png)
![Rental Booking Search](screenshots/rental-booking-search.png)
![Create New Booking](screenshots/create-new-booking.png)

### 5. Locations
![Searching Rental Locations](screenshots/searching-rental-locations.png)
![All Locations](screenshots/all-location.png)
![Location Details](screenshots/location.png)
