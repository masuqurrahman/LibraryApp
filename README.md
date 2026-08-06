# Library Management System - Core MVC, OAuth2 & EF Core

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=c-sharp)
![EF Core](https://img.shields.io/badge/EF%20Core-SQLite%2FSQLServer-512BD4?style=for-the-badge)
![OAuth2](https://img.shields.io/badge/Authentication-Google%20%7C%20Facebook%20%7C%20Microsoft-0078D4?style=for-the-badge)

An **ASP.NET Core 9 MVC** Library Management System featuring automated scaffolding, EF Core migrations, custom customer profile linking, and OAuth2 social authentication via **Google**, **Facebook**, and **Microsoft Accounts**.

---

## ⚡ Key Features

* **Scaffolded Controller Architecture:** Auto-generated MVC controllers and Razor views for managing `Books`, `Authors`, `Customers`, `LibraryBranches`, and `Requisitions`.
* **Entity Framework Core Migrations:** Complete database history tracking including initial schema creation, model updates, and Identity-to-Customer profile links.
* **OAuth2 Social Authentication:** Integrated external sign-in with Google, Facebook, and Microsoft via ASP.NET Core Identity.
* **Secure Secret Storage:** Local development security using .NET User Secrets to isolate sensitive client IDs and secrets outside the source tree.

---

## 🛠️ Package Installation & Setup

Restore and install all necessary dependencies for EF Core, scaffolding, and social authentication:

```bash
# EF Core & Tools Setup
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
dotnet add package Microsoft.EntityFrameworkCore.SqlServer

# Scaffolding & Code Generator Tools
dotnet tool install --global dotnet-ef
dotnet tool install --global dotnet-aspnet-codegenerator

# Social Authentication Packages
dotnet add package Microsoft.AspNetCore.Authentication.Google
dotnet add package Microsoft.AspNetCore.Authentication.Facebook
dotnet add package Microsoft.AspNetCore.Authentication.MicrosoftAccount