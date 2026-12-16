# Vecka 4: Buggfix, dokumentation & demo

## Mål för veckan
Åtgärda samtliga Kritiska/Höga fel kopplade till betygskraven, slutföra all inlämningsdokumentation senast tisdag i vecka 4 och genomföra en tydlig och trygg demo.

## Steg 1 – Åtgärda buggrapporten från vecka 3
- [ ] Gå igenom varje punkt i buggrapporten som mottogs från testaren.
- [ ] Åtgärda samtliga **Kritiska/Höga** fel som är kopplade till betygskraven (CRUD, autentisering/roller, M:N-relationer, frontend-CRUD, utlovad pitch-omfattning).
- [ ] Dokumentera tydligt vad som åtgärdats för varje fixat fel.
- [ ] För övriga fel (Medel/Låg eller utan koppling till betygskraven): markera som åtgärdat eller ej åtgärdat tillsammans med en saklig motivering.

## Steg 2 – Slutför inlämningsdelar (deadline tisdag vecka 4)
- [ ] Kontrollera att GitHub-repot är **publikt** och att länken fungerar.
- [ ] Kontrollera att `README` är uppdaterad med förutsättningar, installationssteg och miljövariabler/konfiguration (utan hemligheter i koden).
- [ ] Kontrollera att Git-historiken visar kontinuerligt arbete över flera tillfällen under kursen.
- [ ] Fyll i hela systemdokumentationsmallen.
- [ ] Bifoga både den åtgärdade buggrapporten och den uppförda buggrapporten på klasskamratens projekt.

## Steg 3 – Demo-förberedelser och genomförande
- [ ] Förbered genomgång av tekniska val och arkitektur (`PlanCrewBuild.Api`, `PlanCrewBuild.Core`, `PlanCrewBuild.Infrastructure`, frontend, databas/EF Core).
- [ ] Förbered genomgång av dataflöde: hur en request går från klient/Scalar/Postman genom auth, controller/service och EF Core till databasen och tillbaka.
- [ ] Förbered djupgående genomgång av JWT-säkerhet: hur token skapas vid login, hur roller via claims läses av, skyddade endpoints (`401`/`403`) och ägarskapskontroll.
- [ ] Gör en provkörning av hela demoscenariot (inloggning, kalkyl/bokning/konfliktkontroll, tidrapportering, CRUD i frontend och Scalar/Postman).