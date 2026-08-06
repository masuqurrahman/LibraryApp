\# Library Management System - Core MVC, OAuth2 \& EF Core



!\[.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge\&logo=dotnet)

!\[C#](https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge\&logo=c-sharp)

!\[EF Core](https://img.shields.io/badge/EF%20Core-SQLite%2FSQLServer-512BD4?style=for-the-badge)

!\[OAuth2](https://img.shields.io/badge/Authentication-Google%20%7C%20Facebook%20%7C%20Microsoft-0078D4?style=for-the-badge)



An \*\*ASP.NET Core 9 MVC\*\* Library Management System featuring automated scaffolding, EF Core migrations, custom customer profile linking, and OAuth2 social authentication via \*\*Google\*\*, \*\*Facebook\*\*, and \*\*Microsoft Accounts\*\*\[cite: 8].



\---



\## ⚡ Key Features



\* \*\*Scaffolded Controller Architecture:\*\* Auto-generated MVC controllers and Razor views for managing `Books`, `Authors`, `Customers`, `LibraryBranches`, and `Requisitions`\[cite: 8].

\* \*\*Entity Framework Core Migrations:\*\* Complete database history tracking including initial schema creation, model updates, and Identity-to-Customer profile links\[cite: 8].

\* \*\*OAuth2 Social Authentication:\*\* Integrated external sign-in with Google, Facebook, and Microsoft via ASP.NET Core Identity\[cite: 8].

\* \*\*Secure Secret Storage:\*\* Local development security using .NET User Secrets to isolate sensitive client IDs and secrets outside the source tree\[cite: 8].



\---



\## 🛠️ Package Installation \& Setup



Restore and install all necessary dependencies for EF Core, scaffolding, and social authentication\[cite: 8]:



```bash

\# EF Core \& Tools Setup

dotnet add package Microsoft.EntityFrameworkCore.Sqlite

dotnet add package Microsoft.EntityFrameworkCore.Tools

dotnet add package Microsoft.EntityFrameworkCore.Design

dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design

dotnet add package Microsoft.EntityFrameworkCore.SqlServer



\# Scaffolding \& Code Generator Tools

dotnet tool install --global dotnet-ef

dotnet tool install --global dotnet-aspnet-codegenerator



\# Social Authentication Packages

dotnet add package Microsoft.AspNetCore.Authentication.Google

dotnet add package Microsoft.AspNetCore.Authentication.Facebook

dotnet add package Microsoft.AspNetCore.Authentication.MicrosoftAccount

```\[cite: 8]



\---



\## 🏗️ Controller Scaffolding Commands



Generate full CRUD controllers and Razor views against `LibraryApp.Data.AppDbContext`\[cite: 8]:



```bash

dotnet aspnet-codegenerator controller -name BooksController -m Book -dc LibraryApp.Data.AppDbContext --relativeFolderPath Controllers --useDefaultLayout --referenceScriptLibraries

dotnet aspnet-codegenerator controller -name AuthorsController -m Author -dc LibraryApp.Data.AppDbContext --relativeFolderPath Controllers --useDefaultLayout --referenceScriptLibraries

dotnet aspnet-codegenerator controller -name CustomersController -m Customer -dc LibraryApp.Data.AppDbContext --relativeFolderPath Controllers --useDefaultLayout --referenceScriptLibraries

dotnet aspnet-codegenerator controller -name LibraryBranchesController -m LibraryBranch -dc LibraryApp.Data.AppDbContext --relativeFolderPath Controllers --useDefaultLayout --referenceScriptLibraries

dotnet aspnet-codegenerator controller -name RequisitionsController -m Requisition -dc LibraryApp.Data.AppDbContext --relativeFolderPath Controllers --useDefaultLayout --referenceScriptLibraries

```\[cite: 8]



\---



\## 🗄️ Database Migrations



Apply database migrations and updates sequentially\[cite: 8]:



```bash

\# Initial Database Creation

dotnet ef migrations add InitialCreate

dotnet ef database update



\# Author Model Updates

dotnet ef migrations add UpdateAuthorModel

dotnet ef database update



\# Identity \& Customer Link Integration

dotnet tool update --global dotnet-ef

dotnet ef migrations add IdentityWithCustomerLink

dotnet ef database update

```\[cite: 8]



\---



\## 🔑 OAuth2 Social Authentication Configuration



Configure local secrets for external OAuth identity providers using `.NET User Secrets`\[cite: 8]:



```bash

\# Initialize User Secrets

dotnet user-secrets init



\# Google OAuth Configuration

dotnet user-secrets set "Authentication:Google:ClientId" "<YOUR\_GOOGLE\_CLIENT\_ID>"

dotnet user-secrets set "Authentication:Google:ClientSecret" "<YOUR\_GOOGLE\_CLIENT\_SECRET>"



\# Facebook OAuth Configuration

dotnet user-secrets set "Authentication:Facebook:AppId" "<YOUR\_FACEBOOK\_APP\_ID>"

dotnet user-secrets set "Authentication:Facebook:AppSecret" "<YOUR\_FACEBOOK\_APP\_SECRET>"



\# Microsoft OAuth Configuration

dotnet user-secrets set "Authentication:Microsoft:ClientId" "<YOUR\_MICROSOFT\_CLIENT\_ID>"

dotnet user-secrets set "Authentication:Microsoft:ClientSecret" "<YOUR\_MICROSOFT\_CLIENT\_SECRET>"



\# Verify configured secrets

dotnet user-secrets list

```\[cite: 8]



> \*\*Local Redirect URIs:\*\*

> \* \*\*Google:\*\* `https://localhost:5001/signin-google`\[cite: 8]



\---



\## 🚀 How to Run



```bash

dotnet run

```\[cite: 8]

Access the application at `https://localhost:5001`\[cite: 8].

