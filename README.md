# Portfolio Backend

Backend, gemaakt met ASP.NET Core Web API.

## .NET-versie

Dit project gebruikt **.NET 10**.

## API-keuze en structuur

Ik heb gekozen voor **Controllers**, omdat ik hiermee tijdens de lessen heb gewerkt en omdat de verschillende onderdelen van de applicatie hiermee duidelijk gescheiden zijn.

De structuur is:

```text
Controller → Service → DbContext / Entity Framework Core → SQL Server
```

De Controllers verwerken de HTTP-requests. De Services bevatten de applicatielogica en de DbContext verzorgt de datatoegang.

## SQL Server en database

De applicatie gebruikt **SQL Server Express**.

Server:

```text
localhost\SQLEXPRESS
```

Database:

```text
PortfolioDb
```

De connection string staat in `appsettings.json`.

De database wordt beheerd met **Entity Framework Core migrations**. De bestaande migrations kunnen worden toegepast met:

```bash
dotnet ef database update
```

De migrations bevatten de oorspronkelijke database-structuur voor projecten en blogposts en de later toegevoegde tabellen voor ASP.NET Core Identity.

## Applicatie starten

Open een terminal in de projectmap en voer uit:

```bash
dotnet run
```

Na het starten kan de API via Swagger worden getest. De URL en poort worden in de terminal weergegeven.

## Authenticatie en autorisatie

Voor gebruikersaccounts maakt de API gebruik van **ASP.NET Core Identity** met Entity Framework Core.

Er zijn drie rollen beschikbaar:

- Gast
- Editor
- Admin

Bij registratie krijgt iedere nieuwe gebruiker automatisch de rol `Gast`.

### Registreren

Een gebruiker kan zich registreren via:

```text
POST /api/Auth/register
```

De gebruiker wordt aangemaakt met `UserManager` en krijgt automatisch de rol `Gast`.

### Inloggen

Een gebruiker kan inloggen via:

```text
POST /api/Auth/login
```

Bij een succesvolle login wordt een authenticatiecookie aangemaakt.

Na een wijziging van een gebruikersrol moet de gebruiker opnieuw inloggen.

## Rollen en rechten

De GET-routes voor projecten en blogposts zijn openbaar en kunnen zonder login worden gebruikt.

Voor POST, PUT en DELETE is de policy `CanEditContent` vereist.

Deze policy geeft toegang aan de rollen:

- Editor
- Admin

De autorisatie wordt door de API zelf gecontroleerd.

De verwachte resultaten zijn:

- Niet ingelogd → `401 Unauthorized`
- Ingelogd als Gast → `403 Forbidden`
- Ingelogd als Editor → toegang toegestaan
- Ingelogd als Admin → toegang toegestaan

## Editor en Admin lokaal toekennen

Nieuwe gebruikers krijgen bij registratie automatisch de rol `Gast`.

Voor deze opdracht worden de rollen `Editor` en `Admin` handmatig toegevoegd in de lokale SQL Server-database.

Eerst wordt een gebruiker normaal geregistreerd via de API. Daarna kan bijvoorbeeld de rol `Editor` worden toegevoegd met:

```sql
INSERT INTO AspNetUserRoles (UserId, RoleId)
SELECT u.Id, r.Id
FROM AspNetUsers u
CROSS JOIN AspNetRoles r
WHERE u.Email = 'editor@test.com'
  AND r.Name = 'Editor'
  AND NOT EXISTS (
      SELECT 1
      FROM AspNetUserRoles ur
      WHERE ur.UserId = u.Id
        AND ur.RoleId = r.Id
  );
```

Voor een Admin wordt dezelfde werkwijze gebruikt, maar met de rol `Admin`.

Na het toevoegen of wijzigen van een rol moet de gebruiker opnieuw inloggen, zodat de nieuwe rol wordt meegenomen in de authenticatie.

Er worden geen wachtwoorden of andere geheime gegevens in de repository opgeslagen.

## Tests uitvoeren

De geautomatiseerde tests staan in het aparte xUnit-testproject `Backend.Tests`.

De tests kunnen vanuit de hoofdmap van de solution worden uitgevoerd met:

```bash
dotnet test
```

De tests controleren de CRUD-routes voor projecten en blogposts en de registratie- en loginfunctionaliteit via HTTP.

Voor de tests wordt een aparte InMemory-database gebruikt, zodat de testgegevens gescheiden blijven van de gewone `PortfolioDb`-database.