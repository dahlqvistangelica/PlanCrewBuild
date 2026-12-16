# Vecka 1: Grundskelett, EF Core, JWT & CRUD för alla 10 entiteter

## Mål för veckan
Skapa en stabil och körbar backend-grund med alla tio entiteter i databasen, JWT-autentisering med roller via claims (`Admin`, `ProjectManager`, `Employee`) samt komplett CRUD (`GET`, `POST`, `PUT`, `DELETE`) verifierbar i Scalar eller Postman.

## Steg 1 – Lösningsstruktur och databas
- [ ] Skapa lösningen `PlanCrewBuild` i Visual Studio med `PlanCrewBuild.Api`, `PlanCrewBuild.Core` och `PlanCrewBuild.Infrastructure`.
- [ ] Sätt upp projektreferenser: `Api` -> `Core` och `Infrastructure`, samt `Infrastructure` -> `Core`.
- [ ] Hoppa över container-stöd i API-projektet och konfigurera lokal databasanslutning via User Secrets (`DefaultConnection`).
- [ ] Installera nödvändiga NuGet-paket för EF Core, databaskoppling och JWT-autentisering.

## Steg 2 – Entiteter, relationer och seed-data
- [ ] Skapa alla 10 entiteter i `PlanCrewBuild.Core/Entities`:
  - `User`
  - `Employee`
  - `Project`
  - `WorkTask`
  - `EmployeeAssignment` (M:N)
  - `MachineAssignment` (M:N)
  - `MaterialUsage` (M:N)
  - `TimeReport` (M:N)
  - `Machine`
  - `Material`
- [ ] Definiera primärnycklar, främmande nycklar, relationer och decimalprecision i `AppDbContext` (`PlanCrewBuild.Infrastructure/Data`).
- [ ] Skapa `DbSeeder` med testanvändare för alla tre roller samt grunddata för projekt, moment, maskiner och material.
- [ ] Skapa och kör första EF Core-migrationen och verifiera att tabellerna skapats i databasen.

## Steg 3 – JWT-autentisering och roller via claims
- [ ] Konfigurera JWT-nyckel, issuer, audience och token-validering i `Program.cs`.
- [ ] Bygg `POST /api/auth/login` som verifierar användare och utfärdar en JWT med roll-claim (`Admin`, `ProjectManager`, `Employee`) och relevanta identifikatorer (t.ex. `UserId` och vid behov `EmployeeId`).
- [ ] Bygg `POST /api/auth/logout` och dokumentera flödet.
- [ ] Skydda endpoints med `[Authorize]` och `[Authorize(Roles = "...")]`.

## Steg 4 – CRUD på alla 10 entiteter & test i Scalar/Postman
- [ ] Bygg DTO:er och controllers för samtliga 10 entiteter (`GET` alla, `GET` per id, `POST`, `PUT`, `DELETE`).
- [ ] Testa varje endpoint i Scalar eller Postman med Bearer-token.
- [ ] Verifiera att anrop utan token ger `401 Unauthorized` och anrop med fel roll ger `403 Forbidden`.
- [ ] Gör kontinuerliga, tydliga Git-commits under hela veckan.