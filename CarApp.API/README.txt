# CarApp

## How to Run

### Backend
1. Open CarApp.sln in Visual Studio
2. Press F5 to run
3. API runs at https://localhost:44383
4. Swagger available at https://localhost:44383/swagger

### Frontend
1. Open terminal in CarApp.Client folder
2. Run: ng serve
3. Open: http://localhost:4200

## Login Credentials
- Username: admin
- Password: password123

## Architecture
- Backend: .NET 8 Clean Architecture
- Database: SQLite with Dapper (no Entity Framework)
- Frontend: Angular 14 with lazy loading
- Auth: JWT Bearer tokens