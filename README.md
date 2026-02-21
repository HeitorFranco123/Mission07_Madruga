# Mission 07 – Joel Hilton Movie Collection

## How to run
1. Make sure you have .NET 8 SDK installed.
2. From this project folder, restore and run:

```bash
dotnet restore
dotnet run
```

The app uses the provided SQLite database file:
- `JoelHiltonMovieCollection.sqlite`

## Features (Mission Requirements)
- View list of all movies
- Edit (update) movies
- Delete movies
- Bootstrap-styled table
- Validation:
  - Title required
  - Year required and >= 1888
  - Edited required (must choose Yes/No)
  - CopiedToPlex required (must choose Yes/No)
