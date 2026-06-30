# ADR-003 — Zamenljive implementacije repozitorijuma

- **Status:** Prihvaćeno
- **Datum:** 2026-06-30

## Kontekst

Zahtev za višu ocenu traži da sistem omogući zamenu implementacije
repozitorijuma bez izmene poslovne logike, sa konfigurabilnim izborom
(kroz DI/konfiguraciju), kao i mogućnost testiranja Application sloja bez
zavisnosti od infrastrukture.

## Odluka

`IPartRepository` (port definisan u `Parts.Domain`) ima dve produkcijske/test
implementacije:

- `PartEfRepository` — EF Core / SQLite (produkcija).
- `InMemoryPartRepository` — drži podatke u memoriji (alternativna
  "lagana" implementacija, korisna i za brzo testiranje bez baze).

Izbor implementacije je konfigurabilan kroz `appsettings.json`
(`Wms:RepositoryMode`: `Sqlite` | `InMemory`) i razrešava se u kompozicionom
korenu (`WMS.UI/ServiceCollectionExtensions.cs`) — `PartService` ne zna
i ne mora da zna koja je implementacija aktivna.

Dodatno, u test projektima (`Domain.Tests`, `Inventory.Tests`,
`Procurement.Tests`) koriste se posvećene **fake** implementacije
(`FakeInventoryRepository`, `FakeProcurementRepository`) i **Moq** mock-ovi
(`IEventPublisher`, `ISupplierService`) za potpunu izolaciju Application
sloja od baze podataka.

## Posledice

**Prednosti:**
- Brzo pokretanje aplikacije/demoa bez SQLite fajla (InMemory mod).
- Brzi, deterministički testovi bez I/O operacija.

**Kompromisi:**
- Dodatni kod za održavanje (dve implementacije istog porta po modulu gde je
  primenjeno).

## Povezane odluke
- [ADR-002 — Clean + Hexagonal arhitektura](0002-clean-hexagonal-arhitektura.md)
