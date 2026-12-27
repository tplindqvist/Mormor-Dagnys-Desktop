# Mormor Dagnys bageri - Inlämning 3 (Databashantering)

Skrivbordsapp i Avalonia för att hantera leverantörer och råvaror.

Databasen bygger vidare på designen från inlämningsuppgift 1, men använder PostgreSQL och EF core istället för SQLite.

## Funktioner

- Lista leverantörer
- Lägga till leverantörer
- Radera leverantörer (råvarorna finns kvar men får ingen leverantör, 'ON DELETE SET NULL')
- Lista råvaror med leverantör
- Uppdatera pris och leverantör på en råvara

## Kom igång

Kräver .NET 10 SDK (10.0.401 eller senare) och en PostgreSQL-databas.

Lägg in anslutningssträngen som user secret. Kör kommandot i mappen där `MormorDagnys.slnx` ligger:

```
dotnet user-secrets set "ConnectionStrings:pgsql" "DIN-ANSLUTNINGSSTRÄNG" --project MormorDagnys.Desktop
```

Starta appen:

```
dotnet run --project MormorDagnys.Desktop
```

Tabellerna skapas och testdata läggs in automatiskt vid första starten.

## Teknik

- Avalonia 12 + MVVM (CommunityToolkit.Mvvm)
- Entity Framework Core med PostgreSQL (Npgsql)
- Repository pattern med `IGenericRepository<T>` / `GenericRepository<T>`
- DTO:er i presentationslagret, inga entiteter i vyerna
- Dependency Injection (Microsoft.Extensions.DependencyInjection)

## Struktur

- **MormorDagnys.Core:** entiteter och `IGenericRepository<T>`
- **MormorDagnys.Infrastructure:** DbContext, konfigurationer, migrationer, `GenericRepository<T>` och testdata
- **MormorDagnys.Desktop:** vyer, ViewModels, DTO:er, mappning och dialogruta