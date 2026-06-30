# ADR-001 — Modularni monolit

- **Status:** Prihvaćeno
- **Datum:** 2026-06-30

## Kontekst

Sistem treba da pokrije više poslovnih oblasti skladišta delova za viljuškare
(delovi, zalihe, dobavljači, nabavka, viljuškari) sa jasnim granicama, uz
jednostavan deployment desktop aplikacije (jedan instalater, jedan proces).

## Odluka

Aplikacija je jedan izvršni proces sa 5 nezavisnih funkcionalnih modula:
**Parts, Inventory, Suppliers, Procurement, Forklifts**. Svaki modul ima
sopstvene slojeve (Domain/Application/Infrastructure) i registruje se
nezavisno u DI kontejneru. Moduli se ne referenciraju direktno jedni
preko drugih (izuzev Procurement → Suppliers.Application, jedine svesne
zavisnosti, radi dobijanja najbolje ponude dobavljača).

## Posledice

**Prednosti:**
- Jasne granice između poslovnih oblasti.
- Jednostavan deployment (jedan WPF proces, jedna SQLite baza).
- Mogućnost kasnijeg izdvajanja modula (npr. Procurement) u zaseban servis
  bez velikih izmena Domain/Application sloja.

**Kompromisi:**
- Komunikacija između modula mora ići kroz apstrakcije (vidi
  [ADR-004](0004-event-driven-komunikacija.md)), a ne kroz direktne reference.

## Povezane odluke
- [ADR-002 — Clean + Hexagonal arhitektura](0002-clean-hexagonal-arhitektura.md)
- [ADR-004 — Event-driven komunikacija](0004-event-driven-komunikacija.md)
