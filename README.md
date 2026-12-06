# Portfolio – React + ASP.NET Core

Dit project is een portfolio-applicatie met een React-frontend, een ASP.NET Core Web API en SQL Server. De applicatie toont projecten en blogposts. Bezoekers kunnen de content bekijken zonder ingelogd te zijn. Gebruikers met de rollen Editor en Admin kunnen projecten en blogposts toevoegen, wijzigen en verwijderen.

De applicatie kan lokaal met Docker Compose worden gestart en is daarnaast gepubliceerd in Microsoft Azure.

## Online versie

De gepubliceerde applicatie is beschikbaar via:

https://portfolio-web.bluewater-900c2d59.francecentral.azurecontainerapps.io/

## Architectuur

De applicatie bestaat uit de volgende onderdelen:

- **Frontend:** React + Vite
- **Webserver / reverse proxy:** Nginx
- **Backend:** ASP.NET Core Web API
- **Database:** SQL Server lokaal / Azure SQL Database online
- **Authenticatie:** ASP.NET Core Identity
- **Containers:** Docker
- **Lokale orchestration:** Docker Compose
- **Container registry:** Azure Container Registry
- **Cloud hosting:** Azure Container Apps
- **CI:** GitHub Actions

Online verloopt een request globaal als volgt:

```text
Browser
   |
   | HTTPS
   v
Azure Container App - Frontend
React + Nginx
   |
   | /api
   v
Azure Container App - API
ASP.NET Core
   |
   v
Azure SQL Database
```

Nginx serveert de gebouwde React-applicatie en stuurt `/api`-requests door naar de ASP.NET Core API.

## Lokaal starten met Docker Compose

Maak in de hoofdmap een `.env`-bestand aan met het wachtwoord voor de lokale SQL Server-container:

```text
MSSQL_SA_PASSWORD=<eigen-sterk-wachtwoord>
```

Het `.env`-bestand wordt niet opgenomen in Git en mag geen onderdeel zijn van de repository.

Start daarna vanuit de hoofdmap:

```powershell
docker compose up -d --build
```

Docker Compose start drie services:

- `db` – SQL Server
- `api` – ASP.NET Core Web API
- `web` – React-productiebuild via Nginx

De lokale website is beschikbaar via:

```text
http://localhost:8082
```

De API is lokaal beschikbaar via:

```text
http://localhost:8081
```

De database gebruikt een named Docker volume:

```text
portfolio-data
```

Hierdoor blijft de database behouden wanneer containers worden vervangen.

Een container kan bijvoorbeeld opnieuw worden aangemaakt met:

```powershell
docker compose up -d --force-recreate
```

Zolang het volume niet wordt verwijderd, blijft de opgeslagen data bestaan.

Gebruik daarom niet `docker compose down -v` wanneer de databasegegevens behouden moeten blijven.

## Lokaal starten zonder Docker

### Backend

Open een terminal in de hoofdmap:

```powershell
dotnet restore
dotnet ef database update
dotnet run
```

De backend draait tijdens development op:

```text
http://localhost:5232
```

### Frontend

Open een tweede terminal:

```powershell
cd frontend
npm ci
npm run dev
```

Vite toont vervolgens de lokale frontend-URL, bijvoorbeeld:

```text
http://localhost:5173
```

Tijdens development stuurt de Vite proxy requests naar `/api` door naar:

```text
http://localhost:5232
```

De API-aanroepen van de frontend staan gescheiden van de React-componenten in:

```text
frontend/src/api
```

## Database en EF Core migrations

De backend gebruikt de connection string:

```text
DefaultConnection
```

Lokaal wordt SQL Server gebruikt.

Voor Azure wordt Azure SQL Database gebruikt. De productieconnection string wordt niet in de repository opgeslagen, maar via de configuratie van Azure Container Apps als secret beschikbaar gemaakt aan de backend.

De bestaande EF Core migrations kunnen worden toegepast met:

```powershell
dotnet ef database update
```

De migrations maken onder andere de tabellen voor projecten, blogposts en ASP.NET Core Identity aan.

De Azure SQL Database blijft bestaan wanneer een nieuwe versie van de API- of frontendcontainer wordt gepubliceerd. Hierdoor blijft bestaande gebruikersdata en content behouden na een nieuwe deployment.

## Authenticatie en rollen

De applicatie gebruikt ASP.NET Core Identity.

Er zijn drie rollen:

- **Gast** – kan projecten en blogposts bekijken.
- **Editor** – kan projecten en blogposts bekijken, toevoegen, wijzigen en verwijderen.
- **Admin** – kan projecten en blogposts bekijken, toevoegen, wijzigen en verwijderen.

Nieuwe geregistreerde gebruikers krijgen standaard de rol **Gast**.

De backend gebruikt de authorization policy:

```text
CanEditContent
```

Deze policy vereist de rol Editor of Admin voor schrijfoperaties.

De autorisatie wordt daardoor door de API afgedwongen en niet alleen door de React-interface.

Voor het testen kunnen vooraf ingestelde testaccounts tijdens het starten van de backend een Editor- of Adminrol krijgen.

## Online geteste functionaliteit

Op de Azure-versie zijn onder andere de volgende scenario's getest:

- Projecten bekijken zonder ingelogd te zijn
- Blogposts bekijken zonder ingelogd te zijn
- Registreren van een nieuw account
- Nieuw account krijgt standaard Gast-rechten
- Inloggen
- Ingelogde sessie herkennen
- Uitloggen
- Gast kan content bekijken maar niet wijzigen
- Editor kan content toevoegen, wijzigen en verwijderen
- Data blijft aanwezig nadat een API-container opnieuw wordt gepubliceerd
- Rechtstreeks openen van React-routes zoals `/projects`
- Vernieuwen van een React-route zonder 404-fout

## HTTPS en configuratie

De publieke frontend wordt via HTTPS aangeboden door Azure Container Apps.

De frontend gebruikt Nginx als webserver en reverse proxy. Requests naar `/api` worden door Nginx doorgestuurd naar de API.

De productieconnection string en registrygegevens worden niet hardcoded in de broncode. Gevoelige configuratie wordt via Azure-configuratie en secrets beschikbaar gemaakt.

Het lokale `.env`-bestand is opgenomen in `.gitignore` en wordt niet naar GitHub gepusht.

## Docker images

Er zijn afzonderlijke Dockerfiles voor frontend en backend.

### Backend

De backend wordt met een multi-stage Docker build gepubliceerd als ASP.NET Core-container en luistert in de container op poort `8080`.

### Frontend

De frontend wordt eerst met Node gebouwd:

```text
npm run build
```

De bestanden uit `dist` worden vervolgens door Nginx geserveerd.

De Nginx-configuratie ondersteunt:

- `/api` reverse proxy
- React client-side routing
- rechtstreeks openen en vernieuwen van React-routes

## Azure

Voor de online omgeving worden de volgende Azure-resources gebruikt:

- **Resource Group:** `portfolio-opdracht6`
- **Azure Container Registry:** `aleezaportfolioacr`
- **Azure Container Apps Environment:** `portfolio-env`
- **Frontend Container App:** `portfolio-web`
- **API Container App:** `portfolio-api`
- **Azure SQL Server:** `aleezaportfoliosql`
- **Azure SQL Database:** `PortfolioDb`

De frontend- en backendimages worden opgeslagen in Azure Container Registry.

De frontend en API draaien als afzonderlijke Azure Container Apps. De API maakt via een beveiligde connection string verbinding met Azure SQL Database.

## GitHub Actions

De repository bevat één workflow:

```text
.github/workflows/ci-cd.yml
```

De workflow wordt uitgevoerd bij:

- een push naar `main`
- een pull request naar `main`
- handmatige uitvoering via `workflow_dispatch`

De huidige verificatie voert achtereenvolgens uit:

1. Repository ophalen
2. .NET 10 installeren
3. Node.js 22 installeren
4. Bestaande xUnit-backendtests uitvoeren
5. React-productiebuild uitvoeren

Een fout in de backendtests of React-build zorgt ervoor dat de workflow faalt.

De workflow is succesvol uitgevoerd voor de huidige Docker/Azure-configuratie.

### Azure-publicatie via GitHub Actions

Voor automatische Azure-publicatie volgens de gebruikte lesopzet is een Azure service principal / App Registration met OIDC nodig.

Bij het configureren hiervan bleek dat het gebruikte THUAS Azure-account onvoldoende directoryrechten heeft om zelf een App Registration/service principal aan te maken:

```text
Insufficient privileges to complete the operation.
```

Hierdoor kon de OIDC-koppeling voor automatische Azure-publicatie niet binnen het beschikbare studentenaccount worden afgerond.

De applicatie zelf is wel via dezelfde Dockerimages gepubliceerd naar Azure Container Registry en Azure Container Apps. De CI-verificatie van backendtests en de React-build wordt via GitHub Actions uitgevoerd.

## Backend testen

De backendtests kunnen vanuit de hoofdmap worden uitgevoerd met:

```powershell
dotnet test
```

Er zijn 20 bestaande backendtests. Deze tests slagen lokaal en worden ook automatisch uitgevoerd door GitHub Actions.

## Frontend productiebuild

De frontend kan handmatig worden gecontroleerd met:

```powershell
cd frontend
npm ci
npm run build
```

Dezelfde productiebuild wordt uitgevoerd in GitHub Actions.

## Republishing

Voor een nieuwe handmatige containerversie wordt een nieuwe Dockerimage gebouwd en naar Azure Container Registry gepusht.

Voorbeeld voor de API:

```powershell
docker build -t aleezaportfolioacr.azurecr.io/portfolio-api:<tag> .
docker push aleezaportfolioacr.azurecr.io/portfolio-api:<tag>
```

Daarna kan Azure Container Apps naar de nieuwe image worden bijgewerkt.

Voor de frontend:

```powershell
docker build -t aleezaportfolioacr.azurecr.io/portfolio-web:<tag> ./frontend
docker push aleezaportfolioacr.azurecr.io/portfolio-web:<tag>
```

Voor deployments worden unieke tags gebruikt zodat duidelijk is welke containerversie actief is.

De database staat los van de containers in Azure SQL Database. Hierdoor blijft bestaande content behouden wanneer frontend- of backendcontainers worden vervangen.

## Repository

GitHub:

https://github.com/Aleezanoor20/Portfolio-Backend