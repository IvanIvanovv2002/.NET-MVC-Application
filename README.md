# 🔐 ASP.NET Core Authentication & Contact System

This is a web application built with **ASP.NET Core MVC**, featuring user authentication, role-based authorization, and a contact message system with an admin panel.

---

## 🚀 Features

* ✅ User registration and login (ASP.NET Identity)
* 🔐 Role-based authorization (Admin & User)
* 📩 Contact form for authenticated users
* 🛠 Admin panel to manage contact messages
* 🗑 Delete messages functionality
* ✔️ Server-side validation using Data Annotations
* 🗄 Database integration with Entity Framework Core

---

## 🧱 Technologies Used

* ASP.NET Core MVC
* Entity Framework Core
* ASP.NET Identity
* MySQL / SQL Database
* Razor Views
* C#

---

## 👤 Authentication & Roles

The application uses **ASP.NET Identity** for authentication.

### 🔑 Default Admin Account

Created automatically on application startup:

* **Email:** [admin@example.com](mailto:admin@example.com)
* **Password:** Ivan050702*
* **Role:** Admin

> ⚠️ It is recommended to change these credentials in production.

---

## 📂 Project Structure

```
Authentication/
│
├── Controllers/
│   ├── HomeController.cs
│   └── AdminController.cs
│
├── Models/
│   └── Contact.cs
│
├── Services/
│   └── ContactService.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── SeedData.cs
│
└── Views/
```

---

## 📩 Contact System

* Only **authenticated users** can send messages
* Email is automatically taken from the logged-in user
* Validation rules:

  * Name: minimum 3 characters
  * Email: valid format
  * Message: minimum 10 characters

---

## 🛠 Admin Panel

Accessible only by users with the **Admin role**

### Features:

* View all contact messages
* Delete messages

Route:

```
/admin
```

---

## ⚙️ Setup Instructions

### 1. Clone the repository

```
git clone https://github.com/your-username/your-repo-name.git
```

### 2. Configure Database

Update your connection string in:

```
appsettings.json
```

### 3. Apply Migrations

```
dotnet ef database update
```

### 4. Run the Application

```
dotnet run
```

---

## 🧠 How It Works

* **SeedData.cs** creates the Admin role and default admin user
* **HomeController** handles public pages and contact form
* **AdminController** is protected by role-based authorization
* **ContactService** handles database operations
* **ApplicationDbContext** manages database and Identity tables

---

## 🔒 Authorization

* `[Authorize]` → Only logged-in users
* `[Authorize(Roles = "Admin")]` → Only admin users

---

## 📌 Future Improvements

* ✨ Edit contact messages
* 📊 Dashboard statistics
* 📧 Email notifications
* 📱 Responsive UI improvements
* 🔍 Search and filtering in admin panel

---

## 📄 License

This project is open-source and available under the MIT License.

---

## 👨‍💻 Author

Developed as a learning project for:

* ASP.NET Core MVC
* Authentication & Authorization
* Clean architecture practices

---
