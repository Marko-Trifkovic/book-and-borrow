# Book & Borrow: radni plan

Interni radni dokument. Struktura projekta se usklađuje sa projektom sa vježbi (eProdaja) kad bude dostupan.

## Okruženje

| Stavka | Vrijednost |
|---|---|
| Baza | SQL Server, ime baze `230224` |
| Backend | .NET 10, C#, EF Core (Code First) |
| Klijenti | Flutter (desktop Windows = admin, Android = korisnik) |
| Poruke | RabbitMQ → `BookBorrow.Worker` (zaseban kontejner) |
| E-mail | Mailtrap (SMTP sandbox) |
| Chatbot | Google Gemini API (free tier), umjesto recommendera |
| Konfiguracija | samo `.env` (u repo ide `.env-tajne.zip`) |

## Struktura po projektu sa vježbi

Izvor: `denis-music/rsII_exam_template_2024_25/eCommerce` (verzija 24/25).

Preuzima se:
- projekti `BookBorrow.Model` (Requests, Responses, SearchObjects, Messages, Exceptions), `BookBorrow.Services` (Database, servisi, state machine), `BookBorrow.WebAPI` (Controllers, Filters)
- `BaseService` / `BaseCRUDService` sa `ApplyFilter`, `MapToResponse`, `BeforeInsert/Update/Delete` hookovima
- `BaseController` / `BaseCRUDController`, `BaseSearchObject` (FTS, Page, PageSize), `PagedResult<T>`
- state machine po uzoru na `ProductStateMachine` (klasa po stanju, `AllowedActions`)
- Mapster, EasyNetQ (RabbitMQ), `ExceptionFilter`
- Flutter: `providers/base_provider.dart`, `layouts/master_screen.dart`, `model/*.dart` + `json_serializable`

Odstupanja od templatea, jer ih upute za 2026. eksplicitno zabranjuju ili traže drugačije:

| Template 24/25 | Upute 2026 |
|---|---|
| Basic auth | JWT + role, logout invalidira token |
| `RetrieveAll` bez limita | zabranjeno, PageSize max 100 |
| servisi `AddTransient` | servisi sa DbContextom `AddScoped` |
| hard delete u `DeleteAsync` | provjera FK + jasna poruka, statusi umjesto brisanja |
| `UserException` → 400, ostalo 500 | `BusinessException`, `NotFoundException` + mapiranje na HTTP status |
| connection string u kodu i compose-u | sve iz `.env` |
| `mssql/server:2022-latest` | eksplicitno verzionisan image tag |
| nema Workera | zaseban `BookBorrow.Worker` projekat i kontejner |
| `RabbitHutch.CreateBus` po pozivu | singleton bus |

## Model baze (nacrt)

### Glavne tabele (14, uslov je min. 10)

| Tabela | Svrha | Ključna polja |
|---|---|---|
| Users | članovi i bibliotekari | FirstName, LastName, Email, Phone, CityId, PasswordHash, ImageUrl, IsActive |
| Books | naslov u fondu | Title, AuthorId, PublisherId, CategoryId, PublicationYear, Description, CoverImage |
| BookCopies | fizički primjerak | BookId, InventoryCode (`OR-001`), Status (Available/Borrowed/Reserved/Lost) |
| Loans | zahtjev + posudba | UserId, BookCopyId, Status, RequestedAt, ApprovedAt, BorrowedAt, DueDate, ReturnedAt |
| LoanStatusHistory | audit trag | LoanId, FromStatus, ToStatus, ChangedByUserId, ChangedAt, Reason |
| Reservations | red čekanja | UserId, BookId, Status, CreatedAt, NotifiedAt, ExpiresAt (+48h) |
| Reviews | ocjena 1–5 + tekst | UserId, BookId, Rating, Comment, CreatedAt; unique (UserId, BookId) |
| WishlistItems | lista želja | UserId, BookId, AddedAt; unique (UserId, BookId) |
| Notifications | sistemske notifikacije | UserId, Title, Body, IsRead, CreatedAt |
| News | obavijesti biblioteke | Title, Body, ImageUrl, PublishedAt, AuthorUserId |
| ChatSessions | chatbot sesija (max 5 po korisniku) | UserId, Title, CreatedAt |
| ChatMessages | poruke (max 20 po sesiji) | ChatSessionId, Role (User/Assistant), Content, CreatedAt |
| RevokedTokens | logout invalidira JWT na serveru | Jti, ExpiresAt |
| PasswordResetTokens | reset lozinke | UserId, TokenHash, ExpiresAt, UsedAt |

### Referentne tabele

Countries, Cities, Categories, Authors, Publishers, Roles, UserRoles.

## Poslovna logika

### Posudba: state machine (centralizovano u jednom servisu)

```
Pending ──approve──▶ Approved ──pickup──▶ Borrowed ──return──▶ Completed
   │                    │
   ├──reject (razlog)──▶ Rejected
   └──cancel───────────▶ Cancelled ◀──cancel (admin)── Approved
```

- Odobravanje provjerava dostupnost primjerka na serveru, u transakciji.
- Jedan korisnik ne može imati dva otvorena zahtjeva za istu knjigu.
- Svaki prelaz se upisuje u LoanStatusHistory (ko, kada, razlog).
- Odbijanje traži razlog i šalje notifikaciju (RabbitMQ → Worker → e-mail).
- Recenzija je dozvoljena samo uz posudbu u statusu Completed.

### Rezervacija

- Dozvoljena samo kad knjiga nema slobodnih primjeraka.
- Kad se primjerak vrati, prvi u redu dobija notifikaciju i rok od 48h.
- Istek roka (Worker, periodična provjera) → Expired, pa se obavještava sljedeći u redu.

## Redoslijed rada

1. Backend: model, migracije, seed (sa slikama), auth (JWT + role), CRUD, paginacija
2. Worker + RabbitMQ + docker-compose
3. Desktop admin app + 2 PDF izvještaja
4. Mobilna app
5. Chatbot (Gemini)
6. README, `recommender-dokumentacija.md` (opis chatbota), release
