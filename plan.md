# PlanCrewBuild – Planering, Arkitektur och Endpoint-översikt

Detta dokument sammanfattar den tekniska planeringen för **PlanCrewBuild** inför examensarbetet och VG-kraven.

## 1. Lösningsstruktur i Visual Studio

Starta med backend-grunden innan frontend läggs till, uppdelad i numrerade lager med tydliga beroenden och `Guid` som primärnyckel på samtliga entiteter:

* **`0.Pres.WebApi`** (ASP.NET Core Web API) – Controllers, Request/Response-DTOs, JWT-middleware, resursauktoriseringshandlers (`IAuthorizationHandler`), DI-registrering (`Program.cs`) och konfiguration.

* **`1.App.Services`** (Class Library) – Applikations- och affärstjänster bakom interfaces (`ICalculationService`, `IScheduleConflictService`, `ITimeReportService`), AutoMapper-profiler samt tjänster för CRUD-flöden.

* **`2.Domain.Models`** (Class Library) – Rena domänentiteter (alla 10 entiteter med `Guid`-ID:n, inklusive `User : IdentityUser<Guid>`), enums och domänkontrakt/interfaces.

* **`3a.DataAccess.Repos`** (Class Library) – Repositories bakom interfaces för dataåtkomst och mappning mellan `EntryModels` och `Domain.Models`.

* **`3b.DataAccess.DbContext`** (Class Library) – `AppDbContext` (`IdentityDbContext<UserEntry, IdentityRole<Guid>, Guid>`), EF Core-konfigurationer, `DbSeeder` och `Migrations`.

* **`3c.DataAccess.EntryModels`** (Class Library) – Databasmodeller för EF Core med primär- och främmande nycklar (`Guid`).

* **`4a.CrossCut.Encryptions` & `4b.CrossCut.Configuration`** (Class Libraries) – Säkerhets-/tokenhjälp (`JwtTokenGenerator`) samt typade konfigurationsklasser (`JwtSettings`, `DatabaseSettings`).

* **Frontend-projekt (`Blazor Web App` eller `Razor Pages`, läggs till när API och domänlogik är stabila)** – Hanterar login/logout med Bearer-token, UI-auktorisering (`IAuthorizationService`/claims) samt fullständig CRUD på `Project` och `WorkTask` (plus vy för anställdas tidrapportering).

## 2. Från Swagger till Scalar / Postman

* Använd **Scalar** eller **Postman** för att testa `GET`, `POST`, `PUT` och `DELETE` på alla 10 entiteter.

* Vid inloggning mot `POST /api/auth/login` tas en JWT-token emot och skickas som `Authorization: Bearer <token>` mot skyddade endpoints.

* Verifiera säkerhet och konflikthantering med testkonton för `Admin`, `ProjectManager` och `Employee`:

  * `401 Unauthorized`: Anrop utan JWT-token eller med utgången/ogiltig token.

  * `403 Forbidden`: Inloggad `Employee` försöker skapa/redigera ett projekt (`POST /api/projects`) eller ändra en annan anställds tidrapport (nekat via roll- eller resursauktorisering).

  * `409 Conflict`: Försök att boka en anställd eller maskin på ett datumintervall som överlappar en befintlig bokning.

## 3. Veckoplan (Vecka 1–4)

### Vecka 1 – Grundskelett, EF Core, JWT & CRUD för alla 10 entiteter

* Sätt upp de numrerade lagren (`0.Pres.WebApi` till `4b.CrossCut.Configuration`) med referenser och lokal databas via User Secrets (`DefaultConnection`) utan container-stöd i API-projektet.

* Skapa alla 10 entiteter (`User`, `Employee`, `Project`, `WorkTask`, `EmployeeAssignment`, `MachineAssignment`, `MaterialUsage`, `TimeReport`, `Machine`, `Material`) med `Guid` som primärnyckel samt relationer och seed-data.

* Implementera säkerhetsgrunden (Lager 1–4): `IdentityUser<Guid>`, JWT-autentisering med roller via claims (`Admin`, `ProjectManager`, `Employee`), login/logout samt controller-auktorisering.

* Bygg fullständig CRUD (`GET`, `POST`, `PUT`, `DELETE`) för samtliga 10 entiteter och verifiera i Scalar/Postman.

### Vecka 2 – Kalkylberäkning, prislåsning & frontend-start

* Implementera prislåsning (`HourlyCostAtQuote`, `UnitPriceAtQuote`) vid skapande av bokningar och materialåtgång.

* Bygg beräkningslogik för totalkostnad (inklusive spill), offertpris, prognostiserad vinst/förlust och marginal.

* Lägg till frontendprojektet och bygg login/logout, UI-auktorisering (Lager 6) samt fullständig CRUD på minst två entiteter (till exempel `Project` och `WorkTask`).

### Vecka 3 – Resursplanering, tidrapportering & testning/buggrapporter

* Implementera kontroll av överlappande datumintervall (`StartDate`–`EndDate`) på `EmployeeAssignment` och `MachineAssignment` samt överblick över bokningar och luckor.

* Bygg resursauktorisering (Lager 5: `IAuthorizationHandler` + `CrudOperations`) och endpoints/vy för anställdas tilldelade moment och egen tidrapportering (`TimeReport`) kopplad till inloggad användares `EmployeeId`.

* Genomför kamrattestning: skriv buggrapport på klasskamratens projekt och ta emot buggrapporten på **PlanCrewBuild**.

### Vecka 4 – Buggfix, dokumentation & demo (deadline tisdag vecka 4)

* Åtgärda samtliga **Kritiska/Höga** fel som påverkar betygskraven och dokumentera åtgärder samt motiveringar för övriga punkter i buggrapporten.

* Slutför `README` (förutsättningar, installationssteg, miljövariabler), fyll i hela systemdokumentationsmallen och säkerställ att Git-historiken visar kontinuerligt arbete.

* Förbered demon: 6-lagers säkerhetsarkitektur, JWT-flöde, claims, resursauktorisering, dataflöde och hur kalkyl, beläggning och tidrapportering fungerar i praktiken.

## 4. Backend-struktur (C# / ASP.NET Core)

```
0.Pres.WebApi/
├── Authorization/
│   ├── CrudOperations.cs
│   ├── ProjectAuthorizationHandler.cs
│   └── TimeReportAuthorizationHandler.cs
├── Controllers/
│   ├── AuthController.cs
│   ├── ProjectsController.cs
│   ├── WorkTasksController.cs
│   ├── EmployeeAssignmentsController.cs
│   ├── MachineAssignmentsController.cs
│   ├── MaterialUsagesController.cs
│   ├── TimeReportsController.cs
│   ├── EmployeesController.cs
│   ├── MachinesController.cs
│   └── MaterialsController.cs
├── DTOs/
│   ├── Auth/
│   ├── Projects/
│   ├── WorkTasks/
│   ├── Assignments/
│   └── TimeReports/
├── Program.cs
└── appsettings.json

1.App.Services/
├── Interfaces/
├── Services/
│   ├── CalculationService.cs
│   ├── ScheduleConflictService.cs
│   └── TimeReportService.cs
└── Mapping/
    └── DomainToEntryProfile.cs

2.Domain.Models/
├── Entities/
│   ├── User.cs
│   ├── Employee.cs
│   ├── Project.cs
│   ├── WorkTask.cs
│   ├── EmployeeAssignment.cs
│   ├── MachineAssignment.cs
│   ├── MaterialUsage.cs
│   ├── TimeReport.cs
│   ├── Machine.cs
│   └── Material.cs
├── Enums/
└── Abstractions/ (t.ex. IScheduledRange)

3a.DataAccess.Repos/
├── Interfaces/
└── Repositories/

3b.DataAccess.DbContext/
├── AppDbContext.cs
├── DbSeeder.cs
└── Migrations/

3c.DataAccess.EntryModels/
└── Entities/ (EF Core-modeller med Guid-nycklar)

4a.CrossCut.Encryptions/
└── JwtTokenGenerator.cs

4b.CrossCut.Configuration/
└── JwtSettings.cs
```

## 5. Endpoint-översikt (REST / CRUD)

* **Autentisering (öppna/inloggade):**

  * `POST /api/auth/login` (`AllowAnonymous`)

  * `POST /api/auth/register` (`AllowAnonymous` eller `Admin`)

  * `POST /api/auth/logout` (`Authorize`)

* **Projekt, arbetsmoment & kalkyl (`Admin`, `ProjectManager` för skrivning; läsning för behöriga):**

  * `GET /api/projects`, `GET /api/projects/{id}`, `POST /api/projects`, `PUT /api/projects/{id}`, `DELETE /api/projects/{id}`

  * `GET /api/projects/{projectId}/tasks`, `GET /api/tasks/{id}`, `POST /api/tasks`, `PUT /api/tasks/{id}`, `DELETE /api/tasks/{id}`

* **Bokningar & materialåtgång (M:N – `Admin`, `ProjectManager`):**

  * `GET /api/employee-assignments`, `POST /api/employee-assignments`, `PUT /api/employee-assignments/{id}`, `DELETE /api/employee-assignments/{id}`

  * `GET /api/machine-assignments`, `POST /api/machine-assignments`, `PUT /api/machine-assignments/{id}`, `DELETE /api/machine-assignments/{id}`

  * `GET /api/material-usages`, `POST /api/material-usages`, `PUT /api/material-usages/{id}`, `DELETE /api/material-usages/{id}`

* **Tidrapportering (`Employee` för egna rapporter via resursauktorisering; `Admin`/`ProjectManager` för överblick/godkännande):**

  * `GET /api/time-reports`, `GET /api/time-reports/{id}`, `POST /api/time-reports`, `PUT /api/time-reports/{id}`, `DELETE /api/time-reports/{id}`

* **Grundregister (`Employee`, `Machine`, `Material` – `Admin` för hantering; `ProjectManager` för läsning/kalkyl):**

  * `GET /api/employees`, `GET /api/employees/{id}`, `POST /api/employees`, `PUT /api/employees/{id}`, `DELETE /api/employees/{id}`

  * `GET /api/machines`, `GET /api/machines/{id}`, `POST /api/machines`, `PUT /api/machines/{id}`, `DELETE /api/machines/{id}`

  * `GET /api/materials`, `GET /api/materials/{id}`, `POST /api/materials`, `PUT /api/materials/{id}`, `DELETE /api/materials/{id}`

## 6. Säkerhetsarkitektur i 6 lager & VG-detaljer

Säkerheten byggs upp i sex tydliga lager där **Lager 4 och 5 alltid upprätthålls på serversidan**, medan **Lager 6** enbart styr vad som visas i gränssnittet:

1. **Lager 1 – Identity Foundation:** `User : IdentityUser<Guid>` och `IdentityRole<Guid>` i `AppDbContext` (`IdentityDbContext<UserEntry, IdentityRole<Guid>, Guid>`), med lösenordshashning via ASP.NET Core Identity.
2. **Lager 2 – Registration:** Användarregistrering via `UserManager<User>` med validering och koppling mellan `User` och `Employee` (1:1 via `Guid`).
3. **Lager 3 – Authentication (JWT + Claims):** `POST /api/auth/login` verifierar inloggningsuppgifter och utfärdar en JWT Bearer-token innehållande `UserId`, `Email`, roll-claims (`Admin`, `ProjectManager`, `Employee`) samt `EmployeeId`.
4. **Lager 4 – Controller & Page Authorization:** `[Authorize]` och `[Authorize(Roles = "...")]` på API-controllers samt sid-/komponentskydd i frontend.
5. **Lager 5 – Resource Authorization (`IAuthorizationHandler`):** Finstyrd behörighetskontroll per entitet med `CrudOperations` (`Create`, `Read`, `Edit`, `Delete`, `Approve`) via `TimeReportAuthorizationHandler` och `ProjectAuthorizationHandler` (säkerställer att en `Employee` endast kan hantera sina egna tidrapporter).
6. **Lager 6 – UI Authorization:** Frontend använder `IAuthorizationService` och användarens roll-claims för att visa eller dölja knappar och åtgärder (t.ex. skapa/ta bort projekt eller godkänna tidrapport).

### Övriga VG-krav

* **Arkitektur & beroenderiktning:** N-tier-separation med AutoMapper (`Domain.Models` <-> `DataAccess.EntryModels`), `Guid` som primärnyckel och lösa kopplingar via interfaces/DI där kärnan (`2.Domain.Models` och `4a/4b.CrossCut`) inte beror på `0.Pres.WebApi` eller `3b.DataAccess.DbContext`.
* **Hemligheter & dokumentation:** Konfigurera lokal databasanslutning och JWT-nyckel via User Secrets (`DefaultConnection`, `Jwt:Key`) utan container-stöd i API-projektet (checka inte in hemligheter i Git) och uppdatera `README` och systemdokumentation löpande.