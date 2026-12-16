# Vecka 2: Kalkylberäkning, prislåsning & frontend-start

## Mål för veckan
Bygga den ekonomiska kalkyl- och prognoslogiken med prislåsning i backend samt starta upp frontend med inloggning/utloggning och fullständig CRUD på minst två entiteter.

## Steg 1 – Prislåsning vid skapande av bokningar och material
- [ ] Spara `HourlyCostAtQuote` när en `EmployeeAssignment` eller `MachineAssignment` skapas (hämtat från aktuell `Employee.HourlyCost` eller `Machine.HourlyCost`).
- [ ] Spara `UnitPriceAtQuote` när en `MaterialUsage`-post skapas (hämtat från aktuell `Material.UnitPrice`).
- [ ] Verifiera att en ändring i grundregistrets tim- eller enhetspris inte ändrar historiska kalkyler på befintliga projekt.

## Steg 2 – Kalkylberäkning och marginalprognos
- [ ] Skapa `CalculationService` i `PlanCrewBuild.Core/Services`.
- [ ] Beräkna personalkostnad, maskinkostnad och materialkostnad (inklusive `WastePercent` på `EstimatedQuantity`).
- [ ] Beräkna total beräknad kostnad, offertpris (`QuotedPrice`), prognostiserad vinst/förlust (`QuotedPrice - TotalEstimatedCost`) och marginal i procent.
- [ ] Exponera beräknad kalkyl- och prognosdata i projekt-/moment-responsen.

## Steg 3 – Frontend-projekt, Auth & CRUD på minst två entiteter
- [ ] Lägg till valt frontendprojekt i lösningen och koppla det mot `PlanCrewBuild.Api` (med `Authorization: Bearer <token>`).
- [ ] Bygg login- och logout-flöde i frontend och anpassa synliga vyer/åtgärder efter inloggad roll (`Admin`, `ProjectManager`, `Employee`).
- [ ] Bygg fullständig CRUD (skapa, lista, redigera, ta bort + validering och felmeddelanden) på minst två entiteter (till exempel `Project` och `WorkTask`).
- [ ] Testa hela flödet från frontend -> API -> databas och tillbaka.

## Steg 4 – Dokumentation & Git-hygien
- [ ] Uppdatera `README` med eventuella nya konfigurationsinställningar eller startsteg.
- [ ] Fyll i motsvarande avsnitt i systemdokumentationsmallen.
- [ ] Gör små, avgränsade Git-commits för prislåsning, kalkylservice och frontend-vyer.