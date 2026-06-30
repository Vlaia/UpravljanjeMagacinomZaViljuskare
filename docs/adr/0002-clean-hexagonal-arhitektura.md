# ADR-002 — Clean + Hexagonal arhitektura

- **Status:** Prihvaćeno
- **Datum:** 2026-06-30

## Kontekst

Poslovna logika (pravila oko zaliha, narudžbenica, kompatibilnosti delova)
ne sme zavisiti od UI-ja ili baze podataka, kako bi mogla biti testirana
izolovano i kako bi infrastruktura mogla da se menja (npr. SQLite → SQL Server)
bez dodirivanja poslovnih pravila.

## Odluka

Svaki modul je podeljen na tri sloja sa zavisnostima isključivo ka unutra:

- **Domain** — entiteti (`Part`, `StockItem`, `PurchaseOrder`...), poslovna
  pravila i portovi (`IPartRepository`, `IInventoryRepository`...).
- **Application** — use case-ovi (servisi: `PartService`, `InventoryService`...),
  DTO-ovi, orkestracija domenske logike. Zavisi samo od `Domain`.
- **Infrastructure** — adapteri koji implementiraju portove (`PartEfRepository`,
  `InMemoryPartRepository`...). Zavisi od `Domain` i `WMS.Infrastructure`.

UI (WPF) zavisi isključivo od `Application` interfejsa (`IPartService`,
`IInventoryService`...), nikad direktno od EF Core-a ili konkretnih
repozitorijuma.

## Posledice

**Prednosti:**
- Poslovna logika se testira bez baze, fajlova ili UI-ja (videti
  `Domain.Tests`, `Inventory.Tests`, `Procurement.Tests`).
- Zamena implementacije (npr. SQLite ↔ InMemory) ne zahteva izmenu
  `Application` ili `Domain` sloja.

**Kompromisi:**
- Veći broj projekata/fajlova po modulu (3 projekta umesto 1) i potreba za
  mapiranjem između Domain entiteta i DTO-ova u Application sloju.

## Povezane odluke
- [ADR-001 — Modularni monolit](0001-modularni-monolit.md)
- [ADR-003 — Zamenljive implementacije repozitorijuma](0003-zamenljivi-repozitorijumi.md)
