# InnovaMedix Pharmora — Pharmaceutical Company Website & Admin Panel

**Jawad Ul Bahar | Full-Stack AI Developer | Python • React • AI Automation | SQL & MongoDB**

> Repository name note: this GitHub repository is called `Online-Pharma`, while the product
> name used in the UI is **InnovaMedix Pharmora**. Renaming the repository to
> `InnovaMedix-Pharmora` is only a suggestion — it has not been renamed.

An ASP.NET Core MVC web application for a pharmaceutical company: a public website with a
live product catalog, contact and quote-request forms, candidate registration with career
applications (resume upload), an admin panel, and a built-in catalog assistant.

## What it actually does (verified in the code)

### Public site
- Home, About, Products (catalog grouped by category, with product detail modals),
  Contact, Quote request, Login/Register, Profile, Careers (login required, resume upload).
- **Pharmora Assistant** (bottom-right on every public page): answers from the live product
  catalog in the database plus site guidance for quotes, careers and accounts. It is a
  transparent rule/retrieval assistant built into this app — no paid AI API key is needed,
  and it refuses medical/dosage advice. Endpoint: `POST /Assistant/Ask` with JSON
  `{"question": "..."}`.

### Admin panel (`/Admin/Login`)
- Dashboard counts (products, quotes, messages, candidates, careers, sub-admins).
- Manage categories and products (create/edit/delete with image upload).
- Review quote requests, contact messages, registered candidates and career applications
  (approve/reject, optional email reply when SMTP is configured).
- Approve/reject pending sub-admin registrations. Admin pages require an admin session.

### Honest limitations
- Passwords for candidates/admins are stored as plain text in this diploma-era codebase.
  Do not deploy publicly without hashing (e.g. ASP.NET Core Identity) first.
- Email only sends when SMTP is configured outside source code (see below); otherwise
  submissions are still saved and email is skipped with a log entry.
- The SQLite demo seed contains clearly labelled sample catalog entries and a local-only
  demo admin. Replace them with real data before any real use.

## Technology (exact versions)

| Component | Version |
|---|---|
| .NET SDK (used to build/verify) | 8.0.428 (any 8.0.x SDK works) |
| Target framework | net8.0 |
| Microsoft.EntityFrameworkCore | 9.0.6 |
| Microsoft.EntityFrameworkCore.SqlServer | 9.0.6 |
| Microsoft.EntityFrameworkCore.Sqlite (demo route) | 9.0.6 |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 8.0.17 |
| Database (original) | SQL Server Express, database `e-project61` |
| Database (demo) | SQLite file `innovamedix-demo.db` (auto-created + seeded) |

## How to run

### Option A — one-click local demo (recommended, no SQL Server needed)
1. Install the **.NET 8 SDK** (8.0.428 or any 8.0.x):
   https://dotnet.microsoft.com/download/dotnet/8.0
2. Download/clone this repository and open its folder.
3. Double-click **`run.bat`**. It sets the SQLite demo route, restores packages,
   creates + seeds `innovamedix-demo.db`, and starts the site.
4. Open **http://localhost:5080**
5. Demo admin (local only): `admin@innovamedix.local` / `admin123`
   at http://localhost:5080/Admin/Login — change/remove before any real deployment.
6. Press `Ctrl+C` in the console window to stop.

`run.bat` is exactly equivalent to:
```bat
set Database__Provider=Sqlite
set Demo__AdminEmail=admin@innovamedix.local
set Demo__AdminPassword=admin123
dotnet run --project Project.csproj --urls http://localhost:5080
```

### Option B — original SQL Server route
1. Install the .NET 8 SDK (above) and SQL Server Express.
2. In `appsettings.json`, set `ConnectionStrings:CandidateContext` to your server,
   e.g. `Server=.\SQLEXPRESS;Database=e-project61;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=false`
   and keep `"Database": { "Provider": "SqlServer" }`.
3. Install the EF tool once: `dotnet tool install --global dotnet-ef --version 9.0.6`
4. Create the database from the included migrations: `dotnet ef database update`
5. Run: `dotnet run --project Project.csproj --urls http://localhost:5080`
6. Register an admin from `/Admin/Login` (registrations start as *pending* and must be
   approved by an existing admin in Manage Admins), or insert your first admin row
   directly in the `AdminLogins` table with `Role = 'admin'`.

### Email (optional)
No credentials are stored in this repository. To enable notification/reply email, set
environment variables (or user-secrets) before running:
```bat
set Email__Host=smtp.gmail.com
set Email__Port=587
set Email__From=your-address@example.com
set Email__AdminTo=your-address@example.com
set Email__Username=your-address@example.com
set Email__Password=your-app-password
```
Never commit a real password. If an old app password was ever committed to this
repository's history, revoke/rotate it in the mail provider — removing it from the
current code does not remove it from history.

## Project structure

```
Controllers/   Home (public + auth + careers), Admin, Products, Categories, Assistant
Services/      EmailService (config-based SMTP), PharmaAssistantService (catalog assistant)
Models/        Product, Category, Contact, Quote, CareerRequest, CandidateRegistration, AdminLogin
Data/          CandidateContext (EF Core DbContext)
Views/         Home, Admin, Products, Categories, Shared layouts
Migrations/    EF Core migrations for the SQL Server route
wwwroot/       Template assets, admin panel assets, uploads
run.bat        One-click SQLite demo run (Option A)
```

## Verification performed
- Built with .NET SDK 8.0.428 and run locally on the SQLite demo route.
- Checked: home page, product catalog (seeded demo entries), assistant answers
  (catalog + quote guidance + medical-advice refusal), candidate registration/login,
  admin login, admin dashboard, admin-only guard on catalog management, and that
  contact/quote submissions save even when SMTP is not configured.
- Screenshots and a slow feature-by-feature demo video were captured from the running app.

---

**Jawad Ul Bahar | Full-Stack AI Developer | Python • React • AI Automation | SQL & MongoDB**

## Demo

🎬 **Demo video:** [innovamedix-pharmora-demo-v2.mp4](innovamedix-pharmora-demo-v2.mp4)



### Screenshots

| Home | Product catalog |
| --- | --- |
| ![Home](screenshots/01-home.png) | ![Product catalog](screenshots/02-catalog.png) |
| **Pharmora Assistant** | **Admin dashboard** |
| ![Pharmora Assistant](screenshots/03-assistant.png) | ![Admin dashboard](screenshots/08-admin-dashboard.png) |

All screenshots: [Home](screenshots/01-home.png) · [Catalog](screenshots/02-catalog.png) · [Assistant](screenshots/03-assistant.png) · [Login/Register](screenshots/04-login-register.png) · [Profile](screenshots/05-profile.png) · [Quote](screenshots/06-quote.png) · [Admin login](screenshots/07-admin-login.png) · [Admin dashboard](screenshots/08-admin-dashboard.png) · [Admin products](screenshots/09-admin-products.png)
