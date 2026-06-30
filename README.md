# ForkliftPartsWMS

Sistem za upravljanje skladištem rezervnih delova za viljuškare — desktop (WPF) aplikacija razvijena kao modularni monolit, uz primenu Clean i Heksagonalne arhitekture.

> *Razvoj modularne WPF aplikacije uz primenu Clean i heksagonalne arhitekture*

## Sadržaj
- [Opis sistema](#opis-sistema)
- [Arhitektura](#arhitektura)
- [Moduli](#moduli)
- [Event mehanizam](#event-mehanizam)
- [Napredni zahtevi (implementirano)](#napredni-zahtevi-implementirano)
- [Pokretanje projekta](#pokretanje-projekta)
- [Testiranje](#testiranje)
- [Struktura projekta](#struktura-projekta)
- [Dijagrami](#dijagrami)
- [Git workflow](#git-workflow)

## Opis sistema

Aplikacija omogućava skladišnim radnicima i menadžerima nabavke da:
- vode katalog rezervnih delova za viljuškare (sa kompatibilnošću po modelima),
- prate stanje zaliha po lokacijama u skladištu,
- evidentiraju prijem i izdavanje delova,
- upravljaju dobavljačima i njihovim cenovnicima,
- automatski generišu predlog narudžbenice kada zaliha padne ispod minimuma,
- vode evidenciju viljuškara i njihove servisne istorije (koji deo je zamenjen, kada).

**Nefunkcionalni zahtevi:**
- **Održivost** — jasno razdvojeni slojevi (Domain/Application/Infrastructure) i moduli olakšavaju izmene bez efekta "talasa" kroz ceo sistem.
- **Testabilnost** — Application sloj se testira nezavisno od baze i UI-ja (fake/mock implementacije portova).
- **Proširivost** — novi modul (npr. `Reports`) ili nova implementacija repozitorijuma (npr. SQL Server) dodaje se bez izmene postojeće poslovne logike, jer se sve oslanja na portove (interfejse).

## Arhitektura

Projekat kombinuje tri arhitektonska principa:

1. **Modularni monolit** — jedna aplikacija/proces, ali sa 5 jasno odvojenih funkcionalnih modula (`Parts`, `Inventory`, `Suppliers`, `Procurement`, `Forklifts`) plus `SharedKernel` i `WMS.Infrastructure`. Moduli međusobno **ne zavise direktno** jedni od drugih (izuzev `Procurement` koji koristi `Suppliers.Application` za dobijanje najbolje ponude — jedina svesna, jednosmerna zavisnost; sva ostala komunikacija ide preko event mehanizma).
2. **Clean Architecture** — svaki modul je podeljen na slojeve:
   - **Domain** — entiteti, poslovna pravila, portovi (interfejsi repozitorijuma). Nema zavisnosti ni od čega osim `SharedKernel`-a.
   - **Application** — use case-ovi (servisi), DTO-ovi, orkestracija domenske logike. Zavisi samo od `Domain`.
   - **Infrastructure** — konkretne implementacije portova (EF Core/SQLite repozitorijumi, alternative implementacije). Zavisi od `Domain` i `WMS.Infrastructure`.
3. **Heksagonalna arhitektura (Ports & Adapters)** — Application sloj definiše portove (`IPartRepository`, `IInventoryRepository`, `IEventPublisher`...), a Infrastructure sloj ih implementira kao adaptere. UI (WPF) zavisi samo od `Application` interfejsa, nikad direktno od `Infrastructure` ili EF Core-a.

Pravilo zavisnosti ide **uvek ka unutra**: `Infrastructure → Application → Domain → SharedKernel`. Nema cikličnih zavisnosti (videti `docs/module-dependency-diagram.svg`).

## Moduli

| Modul | Odgovornost |
|---|---|
| **Parts** | Katalog delova (šifra, naziv, proizvođač, kompatibilni modeli, min. zaliha) |
| **Inventory** | Stanje zaliha po lokaciji, prijem/izdavanje, istorija transakcija, emituje `StockLevelLowEvent` |
| **Suppliers** | Dobavljači i njihovi cenovnici po delu |
| **Procurement** | Narudžbenice (ručne i automatske), **reaguje** na `StockLevelLowEvent` |
| **Forklifts** | Evidencija viljuškara i servisna istorija (zamenjeni delovi) |
| **SharedKernel** | Zajednička baza: `Entity`, `IDomainEvent`, `IEventPublisher`, `IEventHandler`, `Result` |
| **WMS.Infrastructure** | Zajednički EF Core `DbContext`, `InMemoryEventPublisher` (adapter), DI opcije |
| **WMS.UI** | WPF prezentacioni sloj + **composition root** (DI registracija svih modula) |

### Use case-ovi (8)
1. Dodavanje/izmena dela u katalogu (Parts)
2. Pregled stanja zaliha po lokacijama (Inventory)
3. Prijem robe na skladište (Inventory)
4. **Izdavanje dela sa skladišta** — kompleksnija operacija: proverava dostupnost, ažurira zalihu, beleži transakciju i uslovno emituje događaj (Inventory)
5. Pregled istorije transakcija po delu (Inventory)
6. Upravljanje dobavljačima i cenovnicima (Suppliers)
7. Ručno i **automatsko kreiranje narudžbenice** (Procurement)
8. Registracija viljuškara i evidentiranje servisnih zapisa (Forklifts)

## Event mehanizam

```
Inventory.IssueStockAsync(...)
        │  (kolicina padne ispod minimuma)
        ▼
  StockLevelLowEvent  ──publish──▶  IEventPublisher (port)
                                          │
                                          ▼
                         InMemoryEventPublisher (adapter, WMS.Infrastructure)
                                          │  pronalazi registrovane handlere kroz DI
                                          ▼
                       LowStockEventHandler : IEventHandler<StockLevelLowEvent>
                                          │  (Procurement.Application)
                                          ▼
                         ProcurementService.CreateAutoOrderAsync(...)
                                          │
                                          ▼
                       Nova PurchaseOrder (AutoGenerated = true)
```

`Inventory` modul ne zna ništa o `Procurement` modulu — samo objavljuje događaj preko porta `IEventPublisher`. `Procurement` modul zna samo za tip događaja (`StockLevelLowEvent`, definisan u `Inventory.Domain`), ne i za `Inventory.Application`/`Infrastructure`. Vezu između publisher-a i handler-a pravi isključivo DI kontejner u `WMS.UI` (composition root).

## Napredni zahtevi (implementirano)

Projekat implementira **3 od traženih minimalno 2** stavke za više ocene:

1. **CI/CD pipeline** — `.github/workflows/ci.yml`, GitHub Actions automatski build + testovi pri svakom push/PR-u (windows-latest runner, jer je WPF Windows-only).
2. **Više implementacija repozitorijuma** — `IPartRepository` ima dve implementacije: `PartEfRepository` (SQLite/EF Core) i `InMemoryPartRepository`. Izbor je konfigurabilan kroz `appsettings.json` (`Wms:RepositoryMode`: `Sqlite` | `InMemory`), bez izmene poslovne logike (`PartService` ne zna koja implementacija je aktivna).
3. **Mock/fake implementacije za testiranje** — `Inventory.Tests` i `Procurement.Tests` koriste `FakeInventoryRepository`/`FakeProcurementRepository` i `Moq` mock-ove (`IEventPublisher`, `ISupplierService`) da testiraju Application sloj potpuno izolovano od baze podataka.

(CQRS nije implementiran u ovoj verziji — može se dodati kao četvrta stavka po potrebi.)

## Pokretanje projekta

> **Napomena:** WPF projekti zahtevaju **Windows** i Visual Studio 2022 (ili `dotnet` SDK sa Windows Desktop workload-om). Projekat nije moguće build-ovati na Linux/macOS.

1. Otvori `ForkliftPartsWMS.sln` u Visual Studio 2022 (.NET 8 SDK + ".NET Desktop Development" workload).
2. Visual Studio će automatski uraditi `NuGet restore` (potrebna internet konekcija pri prvom otvaranju).
3. Postavi `WMS.UI` kao Startup Project (desni klik → Set as Startup Project).
4. Pokreni (F5). Pri prvom pokretanju aplikacija automatski kreira SQLite bazu (`forklift_wms.db`) u izlaznom folderu.
5. Aplikacija ima 5 tabova: Delovi, Zalihe, Dobavljači, Nabavka, Viljuškari.

**Predlog scenarija za demo video:**
1. Dodaj nekoliko delova (tab *Delovi*).
2. Dodaj dobavljača i postavi cenu za bar jedan deo (tab *Dobavljači*) — preduslov da automatska narudžbenica uspe.
3. Primi nešto robe na zalihu (tab *Zalihe* → Primi robu).
4. Izdaj veću količinu da zaliha padne ispod minimuma (tab *Zalihe* → Izdaj deo).
5. Pređi na tab *Nabavka* i pokaži da je automatski nastala narudžbenica (`AutoGenerated = True`) — ovo demonstrira event mehanizam uživo.
6. Registruj viljuškar i evidentiraj servisni zapis (tab *Viljuškari*).

## Testiranje

```
dotnet test ForkliftPartsWMS.sln
```

- **23 jedinična testa** ukupno (traženo minimum 5):
  - `Domain.Tests` (14 testova) — testira entitete direktno (`Part`, `StockItem`, `PurchaseOrder`) bez ikakvih zavisnosti.
  - `Inventory.Tests` (6 testova) — pokriva prijem/izdavanje zalihe, grešku pri nedovoljnoj zalihi, i **emitovanje/neemitovanje `StockLevelLowEvent`**.
  - `Procurement.Tests` (3 testa) — pokriva kreiranje ručne narudžbenice, neuspeh automatske narudžbenice bez cene, i **reakciju `LowStockEventHandler`-a na događaj**.
- Svi testovi rade isključivo nad Domain/Application slojem, bez zavisnosti od baze podataka (koriste fake repozitorijume i Moq mock-ove).

## Struktura projekta

```
ForkliftPartsWMS/
├── ForkliftPartsWMS.sln
├── .github/workflows/ci.yml
├── docs/
│   ├── module-dependency-diagram.svg
│   └── c4-diagram.svg
├── src/
│   ├── SharedKernel/
│   ├── Infrastructure/                 (WMS.Infrastructure - DbContext, event publisher)
│   ├── Modules/
│   │   ├── Parts/        (Parts.Domain, Parts.Application, Parts.Infrastructure)
│   │   ├── Inventory/    (Inventory.Domain, Inventory.Application, Inventory.Infrastructure)
│   │   ├── Suppliers/    (Suppliers.Domain, Suppliers.Application, Suppliers.Infrastructure)
│   │   ├── Procurement/  (Procurement.Domain, Procurement.Application, Procurement.Infrastructure)
│   │   └── Forklifts/    (Forklifts.Domain, Forklifts.Application, Forklifts.Infrastructure)
│   └── WMS.UI/            (WPF - Views, ViewModels, composition root)
└── tests/
    ├── Inventory.Tests/
    └── Procurement.Tests/
```

## Dokumentacija

- `docs/ForkliftPartsWMS-Architecture.pdf` — kompletna arhitektonska dokumentacija (opis sistema, dijagrami, ADR, struktura, implementacija).
- `docs/adr/` — Architecture Decision Records (4 odluke) u Markdown formatu.
- `docs/module-dependency-diagram.svg`, `docs/c4-diagram.svg`, `docs/c4-component-inventory.svg` — izvorni SVG dijagrami korišćeni u PDF-u.

## Dijagrami

- `docs/module-dependency-diagram.svg` — moduli, zavisnosti i tok event mehanizma.
- `docs/c4-diagram.svg` — C4 model, **Nivo 1 (System Context)** i **Nivo 2 (Container)**.
- `docs/c4-component-inventory.svg` — C4 **Nivo 3 (Component)** za Inventory modul, sa detaljnim prikazom toka event mehanizma do Procurement modula.

**Tehnologije:** .NET 8, WPF, EF Core (SQLite), Microsoft.Extensions.DependencyInjection, xUnit, Moq, GitHub Actions.
