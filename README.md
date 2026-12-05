# TravelMate (ASP.NET Core MVC)

Run: open `TravelMate.sln` in Visual Studio and press F5.
The database (SQL Server LocalDB) is created automatically on first run from the Migrations folder.
Alternative: run `TravelMate/database.sql` on SQL Server, then update the connection string in `appsettings.json`.

Features: Sign up / Login (form processing), CRUD + search on Trips (Entity Framework Core),
Cookies (RememberedEmail, LastDestination), Sessions (UserId, UserName, TripsAdded).
