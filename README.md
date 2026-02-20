# BookManager
Production-style take-home assignment: a full-stack Book Manager app with Angular frontend and ASP.NET Core Web API backend using an in-memory store.

## Tech Stack
- Frontend: Angular 17 (standalone components), Angular Material, Reactive Forms
- Backend: ASP.NET Core Web API (.NET 8), controller-based architecture
- Storage: In-memory, thread-safe repository (`ConcurrentDictionary` + `Interlocked`)

## Repository Layout
```text
.
├─ README.md
├─ .editorconfig
├─ .gitignore
├─ frontend/
│  └─ book-manager/
└─ backend/
   └─ BookManager.Api/
```

## Prerequisites
- .NET 8 SDK (or newer SDK that supports targeting `net8.0`)
- Node.js 18+
- npm 9+
- Angular CLI (optional if using `npm start` scripts)

## Run Backend
```powershell
cd backend/BookManager.Api
dotnet restore
dotnet build
dotnet run
```

Backend URLs:
- `http://localhost:5000`
- `https://localhost:5001`

Swagger (Development):
- `http://localhost:5000/swagger`
- `https://localhost:5001/swagger`

## Run Frontend
```powershell
cd frontend/book-manager
npm install
npm start
```

Frontend URL:
- `http://localhost:4200`

API base URL is configured in `frontend/book-manager/src/environments/environment.ts`:
- `apiBaseUrl: 'http://localhost:5000'`

## API Endpoints
Base path: `/api/books`

- `GET /api/books` : get all books (sorted by `id` ascending)
- `GET /api/books/{id}` : get one book by id
- `POST /api/books` : create a book (returns `201 Created` + `Location`)
- `PUT /api/books/{id}` : update an existing book
- `DELETE /api/books/{id}` : delete a book (returns `204 No Content`)

## Validation Rules
- `title`: required, max 200
- `author`: required, max 120
- `isbn`: required, digits and hyphens only, 10-13 digits after removing hyphens
- `publicationDate`: required, ISO date (`YYYY-MM-DD`)

Validation happens:
- Frontend: Reactive Forms + custom ISBN validator
- Backend: DataAnnotations + service-level ISBN validation and conflict checks

## Notes on Architecture
- Thin `BooksController`
- `BookService` handles business rules and DTO/domain mapping
- `InMemoryBookRepository` handles thread-safe CRUD + startup seed data (5 books)
- Global exception middleware returns problem-details style JSON
- CORS policy `FrontendCors` allows `http://localhost:4200`

## Troubleshooting
- CORS errors:
  - Ensure backend is running on `http://localhost:5000`
  - Ensure frontend uses matching `apiBaseUrl` in `environment.ts`
- Angular cannot reach API:
  - Verify backend is running and no port conflict exists
- HTTPS certificate issues:
  - Run `dotnet dev-certs https --trust`
