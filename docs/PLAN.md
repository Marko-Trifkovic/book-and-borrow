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
| Users | članovi i bibliotekari | FirstName, LastName, Username, Email, PhoneNumber, CityId, PasswordHash, Image, IsActive |
| Books | naslov u fondu | Title, AuthorId, PublisherId, CategoryId, PublicationYear, Description, CoverImage |
| BookCopies | fizički primjerak | BookId, InventoryCode (`OR-001`), Status (Available/Reserved/Borrowed/Lost) |
| Loans | zahtjev + posudba | UserId, BookId, BookCopyId (dodjeljuje se pri odobravanju), Status, RequestedAt, ApprovedAt, BorrowedAt, DueDate, ReturnedAt, RejectionReason |
| LoanStatusHistory | audit trag | LoanId, FromStatus, ToStatus, ChangedByUserId, ChangedAt, Reason |
| Reservations | red čekanja | UserId, BookId, BookCopyId (kad je Notified), Status, CreatedAt, NotifiedAt, ExpiresAt (+48h) |
| Reviews | ocjena 1–5 + tekst | UserId, BookId, Rating, Comment, CreatedAt; unique (UserId, BookId) |
| WishlistItems | lista želja | UserId, BookId, AddedAt; unique (UserId, BookId) |
| Notifications | sistemske notifikacije | UserId, Title, Body, IsRead, CreatedAt |
| News | obavijesti biblioteke | Title, Body, Image, PublishedAt, AuthorUserId |
| ChatSessions | chatbot sesija (max 5 po korisniku) | UserId, Title, CreatedAt |
| ChatMessages | poruke (max 20 po sesiji) | ChatSessionId, Role (User/Assistant), Content, CreatedAt |
| RevokedTokens | logout invalidira JWT na serveru | UserId, Jti, ExpiresAt |
| PasswordResetTokens | reset lozinke | UserId, TokenHash, ExpiresAt, UsedAt |

Slike (korice, vijesti, profil) se čuvaju kao `byte[]` u bazi; seed slike su ugrađene u `BookBorrow.Services` (`Database/SeedImages`).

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
- Istek roka (periodična provjera u WebAPI-ju, vidi fazu 6) → Expired, pa se obavještava sljedeći u redu.

- Vraćen primjerak dobija status `Reserved` dok traje rok od 48h; preuzimanje ili istek ga oslobađa.

## Redoslijed rada

1. Backend: model, migracije, seed (sa slikama), auth (JWT + role), CRUD, paginacija
2. Worker + RabbitMQ + docker-compose
3. Desktop admin app + 2 PDF izvještaja
4. Mobilna app
5. Chatbot (Gemini)
6. README, `recommender-dokumentacija.md` (opis chatbota), release

## Plan izrade: backend (koraci 1 i 2)

Svaka faza završava kad se build prolazi, Swagger provjera radi i ide jedan commit.

### Faza 0: infrastruktura

- `docker-compose.yml`: `mssql/server` sa tačnim tagom, `rabbitmq:management`, kasnije `webapi` i `worker`.
- `.env` (lokalno) i `.env-tajne.zip` (u repo): connection string, JWT ključ/issuer/audience, RabbitMQ, Mailtrap, Gemini ključ.
- `Program.cs` u WebAPI: `DotNetEnv.Env.Load()`, DbContext, Mapster, JWT, Swagger sa „Authorize" dugmetom, `ExceptionFilter`.
- Gotovo kad: `docker compose up` diže bazu i RabbitMQ, API se pokreće i Swagger se otvara.

### Faza 1: model baze, migracija, seed

- Entiteti za 14 glavnih i 7 referentnih tabela (`BookBorrow.Services/Database`).
- Konfiguracija: unique indeksi (Email, InventoryCode, Reviews i WishlistItems po (UserId, BookId)), `DeleteBehavior.Restrict` na svim FK, enumi kao string.
- Migracija `Initial`, `Database.Migrate()` pri startu.
- Seed: role (Admin, Member), test korisnici (provjeriti tačna korisnička imena i lozinke iz uputa), gradovi, kategorije, autori, izdavači, ~20 knjiga sa koricama, primjerci, nekoliko posudbi u svim statusima, recenzije, vijesti.
- Gotovo kad: baza se kreira iz nule sa podacima jednim pokretanjem.

### Faza 2: osnova (po templateu)

- `Model`: `BaseSearchObject` (FTS, Page, PageSize max 100), `PagedResult<T>`, `BusinessException`, `NotFoundException`.
- `Services`: `BaseService` / `BaseCRUDService` sa hookovima.
- `WebAPI`: `BaseController` / `BaseCRUDController`, `ExceptionFilter` (Business → 400, NotFound → 404, ostalo 500 bez detalja).
- Gotovo kad: jedan referentni entitet (Categories) radi kroz cijeli lanac.

### Faza 3: autentifikacija

- Registracija (BCrypt), login → JWT sa `jti` i rolama, `/auth/me`.
- Logout: `jti` u `RevokedTokens`, provjera u `JwtBearerEvents.OnTokenValidated`.
- Promjena lozinke; reset lozinke preko tokena (hash u bazi, e-mail ide kroz faze 6).
- `[Authorize(Roles = "Admin")]` na admin endpointima, korisnik vidi samo svoje podatke.
- Gotovo kad: token nakon logouta vraća 401.

### Faza 4: CRUD

- Referentne: Countries, Cities, Categories, Authors, Publishers.
- Books (pretraga po naslovu, autoru, kategoriji; prosječna ocjena u odgovoru), BookCopies, Users (admin: pregled, (de)aktivacija), News.
- Korisničke: WishlistItems, Reviews (samo uz `Completed` posudbu), Notifications (moje, označi pročitano).
- Brisanje: provjera veza i jasna poruka; gdje postoji status, deaktivacija umjesto brisanja.

### Faza 5: posudbe i rezervacije

- `LoanService` sa state machineom (klasa po stanju, `AllowedActions`); svaki prelaz u transakciji i upis u `LoanStatusHistory`.
- Approve: provjera i zauzimanje slobodnog primjerka u istoj transakciji.
- Zabrana dva otvorena zahtjeva za istu knjigu.
- Reservations: kreiranje samo bez slobodnih primjeraka; pri povratu prvi u redu → `Reserved` primjerak + notifikacija + rok 48h.
- Gotovo kad: cijeli tok Pending → Completed i sve grane rade kroz Swagger, nedozvoljeni prelazi vraćaju 400.

### Faza 6: RabbitMQ i Worker

- Poruke u `Model/Messages` (npr. `LoanRejected`, `ReservationReady`, `PasswordReset`); singleton bus, publish iz servisa.
- Worker: consumer šalje e-mail preko Mailtrap SMTP-a.
- Istek rezervacija: `BackgroundService` u WebAPI-ju (već ima DbContext), svakih nekoliko minuta → `Expired` i obavijest sljedećem; Worker ostaje samo za e-mail.
- Dockerfile za WebAPI i Worker, sve u `docker-compose.yml`.
- Gotovo kad: odbijanje posudbe kroz Docker stigne kao mail u Mailtrap.

### Kasnije (uz korake 3 i 5)

- 2 PDF izvještaja (QuestPDF u Services) kao endpointi za desktop.
- Chatbot: ChatSessions/ChatMessages, limiti 5 i 20 na serveru, poziv Gemini API-ja.
