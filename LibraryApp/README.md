# Mini Library Management (ASP.NET Core .NET 8)

Features
- Books: add/edit/delete (Title, Author, Genre, Summary, Tags)
- Check-in / Check-out with optional borrower + due date
- Search by title/author/genre/tags, filter by status
- AI Enrichment (optional): auto-suggest Summary/Tags
  - Uses OpenAI if OPENAI_API_KEY provided; falls back to simple heuristics

Tech
- ASP.NET Core MVC (.NET 8), EF Core, SQLite, Bootstrap

Run
1) dotnet tool restore (optional)
2) Update-Database (or the app creates library.db on first run if EnsureCreated is used)
3) Press F5 in Visual Studio

AI (optional)
- Set env var `OpenAI__ApiKey` or add to `appsettings.json` under OpenAI:ApiKey

Notes
- Designed to complete core features in ~1 hour (per assessment).
