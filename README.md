<div align="center">

# 📚 Library Management System

A modern full-stack **Library Management System** built with **ASP.NET Core 8**, following Clean Architecture principles and a layered design. The project provides a complete solution for managing books, libraries, members, borrowing operations, room reservations, and administrative workflows through a REST API and an MVC web application.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=.net)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET-Core-5C2D91?style=for-the-badge)
![Entity Framework](https://img.shields.io/badge/EF-Core-6DB33F?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL-Server-CC2927?style=for-the-badge)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?style=for-the-badge&logo=bootstrap)

</div>

---

## ✨ Overview

This project was developed as a full-stack library management platform that simulates a real-world multi-branch library system. It separates responsibilities into dedicated layers, making the application scalable, maintainable, and easy to extend.

The solution consists of:

- RESTful Web API
- ASP.NET Core MVC Client
- Business Logic Layer
- Data Access Layer
- SQL Server Database

---

# 🚀 Features

### 📖 Book Management

- Create, update and delete books
- Book availability tracking
- Categories & genres
- Authors
- Languages
- Shelves
- Detailed book information

### 👥 User Management

- Secure registration
- Login & logout
- Email verification
- Password recovery
- JWT authentication
- Role-based authorization

### 🏛 Library Management

- Multiple library branches
- Library information
- Branch-specific resources

### 📚 Borrowing System

- Borrow books
- Return books
- Borrow history
- Due date tracking
- Reservation management

### 🪑 Room Reservations

- Study room booking
- Reservation history
- Availability management

### 📢 Announcements

- Publish announcements
- Member notifications

### 💬 Real-Time Chat

- SignalR integration
- Instant messaging

### 🤖 AI Assistant

- Google Gemini API integration
- AI-powered user assistance

### 📊 Dashboard & Statistics

- Administrative dashboard
- Library statistics
- Borrowing analytics
- Member insights

---

# 🛠 Tech Stack

| Category | Technologies |
|----------|--------------|
| Backend | ASP.NET Core 8, Web API |
| Frontend | ASP.NET Core MVC, Razor Views |
| Database | SQL Server |
| ORM | Entity Framework Core |
| Authentication | JWT, ASP.NET Identity |
| Mapping | AutoMapper |
| Real-Time | SignalR |
| AI | Google Gemini API |
| Styling | Bootstrap 5 |
| Documentation | Swagger |

---

# 🏗 Architecture

```
LibraryManagement
│
├── LibraryManagement.API
│   ├── Controllers
│   ├── Middleware
│   └── Configuration
│
├── LibraryManagement.Business
│   ├── DTOs
│   ├── Services
│   ├── Validators
│   └── Interfaces
│
├── LibraryManagement.DataAccess
│   ├── Entities
│   ├── Repositories
│   ├── DbContext
│   └── Configurations
│
├── LibraryManagement.Presentation
│   ├── Areas
│   ├── Controllers
│   ├── Views
│   ├── ViewModels
│   └── wwwroot
│
└── LibraryManagement.Tests
```

---

# 📂 Project Structure

```
📦 LibraryManagement
 ┣ 📂 API
 ┣ 📂 Business
 ┣ 📂 DataAccess
 ┣ 📂 Presentation (MVC)
 ┣ 📂 Tests
 ┗ 📄 Solution File
```

---

# 🔐 Authentication

The authentication flow includes:

- User Registration
- Email Verification
- Secure Login
- JWT Token Generation
- Role-Based Authorization

Supported roles:

- Administrator
- Librarian
- Member

---

# 📡 API Documentation

Swagger is enabled for testing and exploring all API endpoints.

Available resources include:

- Authentication
- Books
- Authors
- Libraries
- Members
- Borrowings
- Reservations
- Rooms
- Announcements
- Gallery
- Statistics
- Chat

---

# ⚙️ Getting Started

### Clone the repository

```bash
git clone https://github.com/ssevilll/LibraryApp.git
```

### Navigate into the project

```bash
cd LibraryManagement
```

### Restore packages

```bash
dotnet restore
```

### Update the database

```bash
dotnet ef database update
```

### Run the API

```bash
dotnet run --project LibraryManagement.API
```

### Run the MVC application

```bash
dotnet run --project LibraryManagement.Presentation
```

---

# 🧪 Testing

Run all tests using:

```bash
dotnet test
```
