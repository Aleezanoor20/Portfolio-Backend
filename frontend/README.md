# Portfolio – React + ASP.NET Core

Dit project is een portfolio-applicatie die bestaat uit een React-frontend en een ASP.NET Core Web API-backend. De applicatie toont projecten en blogposts. Bezoekers kunnen de content bekijken zonder ingelogd te zijn. Gebruikers met de rollen Editor en Admin kunnen projecten en blogposts toevoegen, wijzigen en verwijderen.

## Project starten

### Backend

Open een terminal in de hoofdmap van het project:

```powershell
dotnet restore
dotnet ef database update
dotnet run
```

`dotnet ef database update` voert de aanwezige Entity Framework Core migrations uit en maakt de benodigde tabellen in SQL Server aan. De initiële projecten en blogposts worden via een migration toegevoegd.

De backend draait lokaal op:

```text
http://localhost:5232
```

### Frontend

Open een tweede terminal en ga naar de frontend-map:

```powershell
cd frontend
```

Installeer de dependencies:

```powershell
npm ci
```

Start daarna de React-applicatie:

```powershell
npm run dev
```

Vite toont in de terminal op welke lokale URL de frontend beschikbaar is, bijvoorbeeld:

```text
http://localhost:5173
```

## SQL Server

De backend gebruikt SQL Server voor het opslaan van projecten, blogposts en Identity-gegevens.

De databaseverbinding wordt door de backend opgehaald uit de connection string `DefaultConnection`.

Voer vanuit de hoofdmap het volgende commando uit om de aanwezige migrations op de lokale database toe te passen:

```powershell
dotnet ef database update
```

Hierdoor worden onder andere de tabellen voor projecten, blogposts en ASP.NET Core Identity beschikbaar gemaakt. De data van projecten en blogposts blijft hierdoor behouden na het vernieuwen of opnieuw starten van de applicatie.

## Lokale koppeling frontend en backend

De React-applicatie communiceert met de ASP.NET Core Web API.

Tijdens development wordt hiervoor de Vite proxy gebruikt. Requests vanuit React naar `/api` worden lokaal doorgestuurd naar:

```text
http://localhost:5232
```

De API-aanroepen zijn gescheiden van de React-componenten en staan in:

```text
frontend/src/api
```

Bij requests waarvoor authenticatie nodig is, worden de Identity-cookies meegestuurd.

## Testrollen en rechten

De applicatie gebruikt ASP.NET Core Identity met drie rollen:

- **Gast** – kan projecten en blogposts bekijken.
- **Editor** – kan projecten en blogposts bekijken, toevoegen, wijzigen en verwijderen.
- **Admin** – kan projecten en blogposts bekijken, toevoegen, wijzigen en verwijderen.

Een nieuw geregistreerd account krijgt standaard de rol **Gast**.

Bij het starten van de backend worden de benodigde rollen aangemaakt als deze nog niet bestaan. Voor lokaal testen kunnen de daarvoor ingestelde testaccounts de rollen Editor en Admin krijgen.

De backend controleert schrijfoperaties met autorisatie. Alleen gebruikers met de rol **Editor** of **Admin** mogen projecten en blogposts toevoegen, wijzigen of verwijderen.

Hierdoor wordt de autorisatie niet alleen in React gecontroleerd, maar ook door de API zelf.

## Cookies en CSRF bij deployment

De applicatie gebruikt lokaal ASP.NET Core Identity-cookies voor authenticatie. Bij een latere deployment moeten de cookie-instellingen worden afgestemd op HTTPS en de gebruikte frontend- en backenddomeinen. Daarnaast moet bij beveiligde schrijfacties rekening worden gehouden met CSRF-bescherming wanneer authenticatie via cookies wordt gebruikt.

## Functionaliteiten

De applicatie bevat:

- Overzicht van projecten
- Detailpagina per project
- Overzicht van blogposts
- Detailpagina per blogpost
- Registreren
- Inloggen en uitloggen
- Behouden van de ingelogde sessie na het vernieuwen van de pagina
- Projecten toevoegen, wijzigen en verwijderen
- Blogposts toevoegen, wijzigen en verwijderen
- Bevestiging voordat content wordt verwijderd
- Loading-, error-, empty- en not-found states
- Autorisatie voor Gast, Editor en Admin
- Opslag van projecten en blogposts in SQL Server

## Backend testen

De bestaande backendtests kunnen vanuit de hoofdmap worden uitgevoerd met:

```powershell
dotnet test
```

Laatste resultaat:

```text
Test summary: total: 20, failed: 0, succeeded: 20, skipped: 0, duration: 5.2s
Build succeeded with 36 warning(s) in 12.5s
```

Alle 20 bestaande backendtests slagen.

## Frontend build

De productiebuild van React kan vanuit de frontend-map worden gecontroleerd met:

```powershell
npm run build
```

Laatste resultaat:

```text
vite v8.4.1 building client environment for production...
✓ 38 modules transformed.
computing gzip size...
dist/index.html                   0.45 kB │ gzip: 0.29 kB
dist/assets/index-Cbjp1Jjt.css    2.85 kB │ gzip: 1.06 kB
dist/assets/index-poVtZCjf.js   268.99 kB │ gzip: 84.34 kB

✓ built in 193ms
```

De React-productiebuild wordt succesvol uitgevoerd.