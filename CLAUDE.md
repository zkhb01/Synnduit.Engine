# Repo coding standards (Claude Code memory)

This repo is a **Synnduit (MEF) host/runner** for the SharePoint Online sync — config-driven
via `appsettings.json`, writing into DistrictDataHub / the SchoolObjectModel. Like Sync-SRC-DDH
it configures a generic sync engine rather than hand-coding the sync. It follows the
organization's coding principles; canonical definitions live in SystemsCatalog and are imported
below. **This file sets the priority for THIS repo.**

> ⚠️ **Secrets:** `src/Synnduit/appsettings.json` carries the `syncuser` Azure SQL connection
> string (password in plaintext, reused across repos). Treat secrets-management as a hard gate;
> rotate + use a secret-file/Key Vault reference like Sync-SRC-DDH's `TO_BE_RETRIEVED_FROM_SECRET_FILE`
> placeholders. See `C:\Repos\SECRETS-ROTATION-WORKLIST.md`.

## Principles (canonical definitions)

@../SystemsCatalog/principles/exception-handling.md
@../SystemsCatalog/principles/secrets-management.md
@../SystemsCatalog/principles/unit-testing-and-mocks.md
@../SystemsCatalog/principles/ddh-data-modeling.md
@../SystemsCatalog/principles/database-naming-standard.md
@../SystemsCatalog/principles/solid.md
@../SystemsCatalog/principles/naming-conventions.md
@../SystemsCatalog/principles/sql-formatting-standards.md
@../SystemsCatalog/principles/smart.md
@../SystemsCatalog/principles/data-driven-design.md
@../SystemsCatalog/principles/project-dimensions.md

## Priority overlay for THIS repo

| Principle                | Priority | Meaning here                                                                 |
|--------------------------|----------|------------------------------------------------------------------------------|
| Secrets management       | P1       | Blocking — `syncuser` connection string committed in appsettings.json; rotate, use a secret-file/Key Vault reference |
| Exception handling       | P1       | Blocking — C# enrich + log once; SQL TRY/CATCH; never swallow                  |
| Unit testing and mocks   | P1       | Blocking — DI-injected collaborators, mockable seams                          |
| DDH data modeling        | P1       | Blocking — POCOs/CRUD writing DDH respect Entity extension + GUID `Id` + `BK_` |
| Database naming standard | P1       | Blocking — DDH-destination names follow the standard                          |
| SOLID                    | P2       | Strong preference — per-entity Feed/POCO/CRUD: SRP, depend on abstractions     |
| Naming conventions       | P2       | Strong preference — consistent across C# / SQL / config                       |
| SQL formatting standards | P2       | Strong preference — DDH-side SQL follows the house format                     |
| SMART                    | P3       | Advisory — simple, DRY, testable feeds                                       |
| Data-driven design       | P3       | Advisory — Synnduit config as data; keep behaviour generic, not branched       |
| Project dimensions       | P3       | Advisory — Synnduit data-sync dimensions (resumable, delta + thresholds, GC)   |

Priority key:
- **P1 — Blocking.** Flag every deviation. Candidate for a CI gate.
- **P2 — Strong preference.** Apply proactively; call out deviations in review.
- **P3 — Advisory.** Apply when low-cost; mention but never block.

## How to apply
- Follow P1 and P2 by default; report review deviations P1 first; never silently relax a P1.
