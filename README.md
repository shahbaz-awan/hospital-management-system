# 🏥 Hospital Management System

> A full-featured **Windows Forms** Hospital Management System built with **C# (.NET Framework 4.7.2)** and **Oracle Database XE**, developed by **Shahbaz Awan**.

---

## 👨‍💻 Developer

| Field | Detail |
|---|---|
| **Name** | Shahbaz Awan |
| **GitHub** | [@shahbaz-awan](https://github.com/shahbaz-awan) |
| **Repository** | [hospital-management-system](https://github.com/shahbaz-awan/hospital-management-system) |
| **Year** | 2024 |

---

## 📋 Project Overview

The **Hospital Management System (HMS)** is a desktop application that streamlines the day-to-day operations of a hospital. It supports multiple user roles, each with their own login, dashboard, and dedicated features.

---

## 🗂️ User Roles & Features

| Role | Features |
|---|---|
| 🔑 **Admin** | Login, Dashboard (stats), Manage Employees (Doctors, Receptionists, Support Staff), Manage Patients, Manage Appointments, View Profile |
| 👨‍⚕️ **Doctor** | Login, Signup, View & Manage Appointments, View Profile |
| 🧑‍⚕️ **Patient** | Login, Signup, Book Appointments, View Records, View Profile |
| 🏢 **Receptionist** | Login, Home, View Profile |

---

## 🛠️ Tech Stack

| Technology | Details |
|---|---|
| **Language** | C# |
| **Framework** | .NET Framework 4.7.2 |
| **UI** | Windows Forms (WinForms) |
| **Database** | Oracle Database XE (Express Edition) |
| **ORM / Driver** | Oracle Managed Data Access (ODP.NET) |
| **Entity Framework** | EF 6.0 |
| **PDF Generation** | iTextSharp 5.5 / iText 7 |
| **IDE** | Visual Studio 2022 |

---

## ⚙️ Setup & Installation

### Prerequisites

- [Visual Studio 2022](https://visualstudio.microsoft.com/) (with .NET Desktop development workload)
- [Oracle Database XE](https://www.oracle.com/database/technologies/xe-downloads.html) installed locally
- Oracle SQL Developer (optional, for DB management)

### Database Setup

1. Install **Oracle Database XE** and start the service.
2. Open Oracle SQL Developer or SQL*Plus and connect as `SYSTEM`.
3. Create the HMS schema user:

```sql
CREATE USER HMS IDENTIFIED BY 123;
GRANT CONNECT, RESOURCE, DBA TO HMS;
```

4. Run your table creation scripts under the `HMS` user to create tables:
   - `Admin`, `Doctor`, `Patient`, `Receptionist`, `Customer_support_Staff`, `Appointment`

### Application Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/shahbaz-awan/hospital-management-system.git
   ```

2. Open `Database_project.sln` in **Visual Studio 2022**.

3. Update `App.config` with your Oracle connection details if needed:
   ```xml
   <add name="OracleDbContext"
        providerName="Oracle.ManagedDataAccess.Client"
        connectionString="DATA SOURCE=localhost:1521/XE;USER ID=HMS;PASSWORD=123" />
   ```

4. Build the solution (`Ctrl + Shift + B`).

5. Run the application (`F5`).

---

## 📁 Project Structure

```
hospital-management-system/
├── Properties/
│   └── AssemblyInfo.cs          # Project metadata (author, version)
├── Resources/                   # Images and assets
├── DbHelper.cs                  # Centralized DB connection string helper
├── App.config                   # Database configuration (connection string)
├── Program.cs                   # Application entry point
├── mainpage.cs                  # Main role-selection screen
├── adminlogin.cs                # Admin login
├── AdminHome.cs                 # Admin home dashboard
├── DashBoard.cs                 # Statistics dashboard
├── ManageEmp.cs                 # Manage employees (Doctors, Receptionists)
├── ManagePatients.cs            # Manage patients
├── AdminManageAppointment.cs    # Admin appointment management
├── Doclogin.cs / Docsignup.cs  # Doctor login / signup
├── DocHome.cs                   # Doctor home
├── DocmngAppointment.cs         # Doctor appointment view
├── patientlogin.cs / patientsignup.cs  # Patient login / signup
├── patientHome.cs               # Patient home
├── PatientAppointment.cs        # Book/view appointments
├── ReceptionistLogin.cs         # Receptionist login
├── ReceptionistHome.cs          # Receptionist home
├── ViewRecord.cs                # View patient records
└── *ChkProfile.cs               # Profile viewers for each role
```

---

## 🖼️ Screenshots

> *(Add screenshots of your app here)*

---

## 📄 License

This project is developed for educational purposes by **Shahbaz Awan** © 2024.

---

## 🤝 Contributing

Pull requests are welcome. For major changes, please open an issue first to discuss what you would like to change.

---

*Made with ❤️ by [Shahbaz Awan](https://github.com/shahbaz-awan)*
