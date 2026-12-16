# Vecka 3: Resursplanering, tidrapportering & testning/buggrapporter

## Mål för veckan
Implementera konfliktkontroll och beläggningsöverblick för resurser, färdigställa anställdas tidrapportering med ägarskapskontroll samt genomföra kamrattestning och buggrapportering.

## Steg 1 – Konfliktkontroll och beläggningsöverblick
- [ ] Skapa `ScheduleConflictService` i `PlanCrewBuild.Core/Services`.
- [ ] Kontrollera överlappande datumintervall (`StartDate`–`EndDate`) vid skapande och uppdatering av `EmployeeAssignment` och `MachineAssignment` för samma resurs.
- [ ] Returnera tydligt fel-/konfliktsvar (t.ex. `409 Conflict` eller `400 Bad Request` med tydligt meddelande) när dubbelbokning upptäcks.
- [ ] Bygg endpoint/vy för att se bokningar och lediga perioder/luckor över tid.

## Steg 2 – Anställdas uppdrag och tidrapportering (`TimeReport`)
- [ ] Skapa `TimeReportService` och uppdatera `TimeReportsController`.
- [ ] Koppla `EmployeeId` till den inloggade användaren på serversidan (via claims/användaruppslag) så att en anställd inte kan rapportera tid i en annan anställds namn.
- [ ] Kontrollera ägarskap vid uppdatering och borttagning av tidrapporter (`403 Forbidden` om någon försöker ändra/radera annans rapport, om inte behörighet finns).
- [ ] Bygg vy/flöde där inloggad `Employee` ser sina tilldelade arbetsmoment, planerad/rapporterad tid och kan hantera sina tidrapporter.

## Steg 3 – Kamrattestning och buggrapporter
- [ ] Testa en klasskamrats projekt noggrant mot krav och flöden.
- [ ] Skriv och lämna in din uppförda buggrapport på klasskamratens projekt.
- [ ] Ta emot buggrapporten för **PlanCrewBuild** från din testare och kategorisera varje punkt efter allvarlighetsgrad och koppling till betygskraven.

## Steg 4 – Förberedelse inför åtgärdsfasen
- [ ] Prioritera alla **Kritiska/Höga** fel som påverkar G/VG-kraven inför vecka 4.
- [ ] Fortsätt göra kontinuerliga commits i Git.