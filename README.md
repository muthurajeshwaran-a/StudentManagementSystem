# StudentManagementSystem
ASP.NET Core MVC Student Management System with Attendance Management, Role-Based Authentication, Dashboard Analytics, and Excel Export.
# Student Management System

## Project Overview

Student Management System is a web-based application developed using ASP.NET Core MVC and SQL Server. The application helps educational institutions manage student information, attendance records, users, and reports through a centralized platform.

The system provides role-based access for Administrators and Teachers, ensuring secure and controlled access to features.

---

# Objectives

* Manage student records efficiently.
* Track and maintain attendance.
* Generate attendance reports.
* Provide role-based security.
* Improve administrative productivity.

---

# Technology Stack

Frontend:

* HTML5
* CSS3
* Bootstrap 5
* JavaScript
* jQuery

Backend:

* ASP.NET Core MVC
* C#

Database:

* SQL Server

Libraries:

* Entity Framework Core
* DataTables
* Chart.js
* ClosedXML

---

# System Modules

## 1. Authentication Module

Features:

* User Login
* Logout
* Session Management
* Session Timeout Warning
* Auto Logout after inactivity

Roles:

* Administrator
* Teacher

---

## 2. Dashboard Module

Features:

* Total Students Count
* Total Departments Count
* Total Users Count
* Attendance Percentage
* Department-wise Student Chart
* Recent Students List

---

## 3. Student Management Module

Features:

* Add Student
* Edit Student
* Delete Student
* View Student Details
* Search Students
* Department Information

Stored Information:

* Student ID
* First Name
* Last Name
* Gender
* Date of Birth
* Department
* Email
* Phone Number

---

## 4. Attendance Management Module

Features:

* Mark Attendance
* Department Filter
* Attendance Date Selection
* Present Status
* Absent Status
* Late Status
* Attendance History

Business Rules:

* Attendance can be marked only once per student per day.
* Duplicate attendance records are prevented.

---

## 5. Attendance Reporting Module

Features:

* Attendance Report Generation
* Excel Export
* Department-wise Filtering

---

## 6. User Management Module

Features:

* Admin Access
* Teacher Access
* Role-Based Menu Visibility
* Role-Based Authorization

Administrator Permissions:

* Manage Students
* Manage Attendance
* Access Reports

Teacher Permissions:

* Manage Attendance
* Access Reports
* Restricted Student Access

---

# Database Design

Tables:

1. Users
2. Students
3. Attendance

Relationship:

Students (1)
|
|
Attendance (Many)

Attendance.StudentId → Students.StudentId

---

# Security Features

* Authentication
* Authorization
* Session Timeout Warning
* Auto Logout
* Protected Controllers
* Role-Based Menus

---

# Project Workflow

Login
↓
Dashboard
↓
Student Management
↓
Attendance Management
↓
Attendance Reports
↓
Export Reports

---

# Future Enhancements

* PDF Export
* Course Management
* Student Profile Photos
* Attendance Analytics
* Email Notifications
* Audit Logging

---

# Conclusion

The Student Management System simplifies the process of managing student records and attendance while providing secure access through role-based authentication. The application is scalable and can be enhanced further to meet the needs of educational institutions.
