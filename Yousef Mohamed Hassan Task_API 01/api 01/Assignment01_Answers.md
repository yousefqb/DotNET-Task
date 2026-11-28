# WebAPI Assignment 1 - Articles, Data Seeding & Self Study Report

---

## 2. LinkedIn Article: RESTful API

# 🌐 Understanding RESTful APIs: The Backbone of Modern Web Communication

Every time a mobile app, web frontend, or microservice exchanges data with a backend, chances are it's talking through a **RESTful API**.

### What is REST?
**REST (Representational State Transfer)** is an architectural style introduced by Roy Fielding in 2000 for designing networked applications over HTTP. An API that follows REST principles is called a **RESTful API**.

### Core Principles of REST
1. **Resource-Based URLs:** Everything is treated as a resource identified by a clear URI (e.g., `/api/Course`, `/api/Course/1`) using nouns rather than action verbs.
2. **Standard HTTP Methods (Verbs):**
   - `GET` → Retrieve data
   - `POST` → Create a new resource
   - `PUT` → Update an existing resource
   - `DELETE` → Remove a resource
3. **Statelessness:** Each request from the client contains all the information the server needs to process it—no client session state is stored on the server between requests.
4. **Uniform Interface & Representations:** Resources are represented in standard formats like **JSON** or XML, along with meaningful **HTTP Status Codes** (`200 OK`, `201 Created`, `204 No Content`, `400 Bad Request`, `404 Not Found`).
5. **Client-Server Separation:** The UI (Frontend / Mobile) evolves independently from the business logic and database (Backend).

### Why RESTful APIs Matter
They keep systems decoupled, scalable, language-agnostic, and easy for any client to consume.

#RESTfulAPI #WebAPI #DotNet #BackendDevelopment #SoftwareArchitecture

---

## 3. LinkedIn Article: Onion Architecture

# 🧅 Onion Architecture Explained: Building Maintainable & Testable Applications

As applications grow, tightly coupling business logic to databases or frameworks turns simple changes into risky nightmares. **Onion Architecture** solves this cleanly.

### What is Onion Architecture?
Proposed by Jeffrey Palermo, **Onion Architecture** organizes code into concentric layers around a central **Domain Model**, where **all dependencies point inward** toward the core—never outward.

### The Layers (From Inside Out)
1. **Domain / Entities (Core):** Contains business entities, value objects, and domain rules. It has **zero dependencies** on databases, UI, or external frameworks.
2. **Repository / Application Interfaces:** Defines contracts (e.g., `ICourseRepository`, `IUnitOfWork`) and application services/DTOs without knowing *how* data is persisted.
3. **Infrastructure / Persistence:** Implements the interfaces using specific technologies (e.g., **EF Core**, SQL Server, external email/payment APIs).
4. **Presentation / API Layer (Outermost):** ASP.NET Core Controllers, middlewares, and endpoints that handle HTTP requests and delegate work to the inner layers.

### Key Benefits
- **High Testability:** Business logic can be unit-tested without spinning up a database.
- **Database & Framework Independence:** Swap SQL Server or EF Core with minimal impact on the core domain.
- **Clean Separation of Concerns:** Every layer has one clear responsibility.

#OnionArchitecture #CleanArchitecture #DotNet #SoftwareEngineering #DesignPatterns

---

## 4. What is Data Seeding?

**Data Seeding** is the process of populating a database with an initial set of default, lookup, or test data automatically when the database is created or migrated.

### Why is Data Seeding Used?
- **Lookup / Reference Data:** Pre-loading fixed values such as roles (`Admin`, `User`), countries, categories, or initial courses.
- **Default Admin Accounts:** Creating an initial administrator user so the system can be accessed immediately after deployment.
- **Development & Testing:** Ensuring developers and testers always have consistent sample records without manually inserting rows.

### Data Seeding in EF Core (Code First)
In Entity Framework Core, seeding can be configured inside `OnModelCreating` using `HasData(...)`:
```csharp
modelBuilder.Entity<Course>().HasData(
    new Course { ID = 1, Crs_name = "CSharp", crs_desc = "C# Programming Fundamentals and OOP", Duration = 60 }
);
```
EF Core tracks this data in **Migrations** (`InsertData` / `DeleteData`) and applies it cleanly during `Update-Database`.

---

## 5. Self Study Report

### Topic: HTTP Status Codes, Attribute Routing & Content Negotiation in ASP.NET Core Web API

1. **HTTP Status Codes Semantics:**
   - **2xx (Success):**
     - `200 OK`: Request succeeded with a response body (e.g., `GET` returning courses, or `DELETE` returning remaining list).
     - `201 Created`: A new resource was created (`POST`), optionally returning a `Location` header via `CreatedAtAction`.
     - `204 No Content`: Request succeeded with no body needed (ideal for `PUT` updates).
   - **4xx (Client Errors):**
     - `400 Bad Request`: Invalid input, null body, or mismatched ID (`id != course.ID`).
     - `404 Not Found`: The requested resource or collection is missing/empty.

2. **Attribute-Based Routing & Route Constraints:**
   - `[Route("api/[controller]")]` maps the controller to `/api/Course`.
   - Route constraints like `[HttpGet("{id:int}")]` vs `[HttpGet("{name}")]` prevent route ambiguity when multiple `GET` endpoints share a single route parameter segment.

3. **Model Binding & `[ApiController]` Behavior:**
   - `[ApiController]` enables automatic HTTP `400` responses on invalid models, automatic `[FromBody]` inference for complex types (`Course`), and `[FromRoute]`/`[FromQuery]` inference for primitive types (`id`, `name`).

4. **Content Negotiation:**
   - ASP.NET Core inspects the request's `Accept` header (e.g., `application/json`) and serializes C# objects into the requested representation format using `System.Text.Json` by default.
