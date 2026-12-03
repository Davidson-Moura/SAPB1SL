# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

SapB1SL is a .NET 10 class library that wraps the SAP Business One Service Layer (a REST/OData API) — login/session handling, OData query/filter building, `$batch` multipart requests, and typed SQLQueries (SAP B1 "User Queries") access. There is no host application in this repo; `SapB1SL` is a library consumed elsewhere, exercised here only by the `Test` MSTest project.

## Commands

```bash
# Build everything (solution file is SapB1SL.slnx, the new XML-free slnx format)
dotnet build SapB1SL.slnx

# Run all tests
dotnet test Test/Test.csproj

# Run a single test by fully-qualified name
dotnet test Test/Test.csproj --filter "FullyQualifiedName~ValidateParameterTest.TestURL"
```

The `Test` project uses `MSTest.Sdk` (not the classic MSTest SDK) with `UseVSTest=true`. There is no linter/formatter configured.

`ConnectionTest`/`SLResourcesTest` are **live integration tests** against a real Service Layer, not unit tests — they need actual network access and credentials. `Test/TestConfig.cs` centralizes the login (`Url`/`CompanyDB`/`UserName`/`Password`), `ItemCode`, and `Partner` (`CardCode`) used across them; edit it to point at your own SAP company before running. Each call in `SLResourcesTest` is wrapped in a helper that calls `Assert.Inconclusive` (not a failure) when the server is unreachable or returns `SAP_B1_SLException`, so `dotnet test` stays green in environments with no route to the configured host (e.g. CI, sandboxes) — assertions made on data that *did* come back still fail normally, so this doesn't hide real query/deserialization bugs.

## Architecture

### Layering

- `SapB1SL/Domain/` — pure domain: models, DTOs, interfaces, query/filter builders, exceptions. No I/O.
- `SapB1SL/Infra/` — implementations that talk over HTTP: `SLConnection` (session + HTTP verbs), the batch request builder/response parser, and the SQLQueries repository. Infra types implement Domain interfaces (e.g. `SLConnection : ISLConnection`, `SQLQuerySLRepository : ISQLQuerySLRepository`) and are constructor-injected with them (see `SQLQuerySLRepository`, which only depends on `ISLConnection`).

### Namespace convention is folder-based

Namespaces mirror the physical folder: `SapB1SL/Domain/**` → `SapB1SL.Domain...` (e.g. `SapB1SL.Domain.SLs.Queries`, `SapB1SL.Domain.SLs.Batches`, `SapB1SL.Domain.SLs.Entities.Enums`), `SapB1SL/Infra/**` → `SapB1SL.Infra...` (e.g. `SapB1SL.Infra.SLs.Batches`). This used to be split between `Api.Domain.SLs.*`/`Api.AppInfra.SLs.*` (most of `Domain/SLs/**` and `Infra/SLs/**`) and `SapB1SL.Domain.*` (`Exceptions`, `Extensions`, `SLs/Errors`, `SLs/Models/**`) — the whole tree was unified to the folder-based `SapB1SL.*` form. When adding a new file, match its **sibling files in the same folder**.

### Core request flow

1. `SLLoginParameters` (record) holds `URL`/`CompanyDB`/`UserName`/`Password` for one SAP company; its `Key` (`SLSessionKey`) identifies a session in `SLConnection`'s static `_connections` session cache, so multiple `SLConnection` instances for the same login parameters share one SAP session.
2. `SLConnection` implements `ISLConnection`: `LoginAsync`/`LogoutAsync`, `GetAsync<T>`/`PostAsync<T>`/`PatchAsync`/`DeleteAsync`, and `BatchAsync<T>`. Every call re-checks session expiry (`SetHttp`) and re-logs in transparently. `GetAsync`/`PostAsync`/`PatchAsync`/`DeleteAsync` take an `SLODataQuery`, not a raw string — there is no way to hit an endpoint without going through the query builder (see below).
3. `SapB1SLURLExtension.NormalizeServiceLayerUri` normalizes a bare host/URL into `https://host/b1s/vX/`, validating the `b1s/vX` path segment and requiring http/https.
4. Non-2xx responses are parsed by `SapErrorExtractor.ExtractError` (handles both string and `{value: "..."}` SAP error message shapes) and re-thrown as `SAP_B1_SLException` with `SLCode`/`SLMessage` populated from the SAP response, distinct from `.Code` (the local `SAP_B1_SLErrorEnum`).

### OData query building (`Domain/SLs/Queries`) — the only sanctioned way to address a resource

`SLODataQuery.For(resource, key)` starts a fluent builder chaining `.Filter(...)`, `.Apply(...)`, `.OrderBy(...)`, `.Select(...)`, `.Expand(...)`, `.Top/.Skip`, `.InlineCount`/`.Count`, `.Action(name)` (bound function/action suffix, e.g. `SQLQueries('X')/List`), `.CustomParam`, `.Raw(fragment)` (an already-formatted `key=value` fragment, for cases like SQLQuery parameters the caller builds itself). `.Build()` renders the final path+query string; nothing in the library accepts a bare `string` endpoint — `ISLConnection.GetAsync/PostAsync/PatchAsync/DeleteAsync` and every `SLBatchRequest`/`SLBatchChangeset` `Add*` method take an `SLODataQuery`, so there is no way to hand-construct or misformat a URL and reach the wire. `SLFilterBuilder` builds `$filter` expressions (`Where`, `WhereContains`, `WhereGroup` for parenthesized and/or nesting, `WhereRaw` as an escape hatch). Output is **not URL-encoded** by design — `$filter`/`$apply` are sent as readable text directly in the query string — don't introduce encoding here without checking every caller.

### Batch requests (`Domain/SLs/Batches`, `Infra/SLs/Batches`)

`SLBatchRequest` holds an ordered list of `ISLBatchRequestPart` — standalone `SLBatchOperation`s (e.g. GET, non-transactional) or `SLBatchChangeset`s (grouped POST/PATCH/PUT/DELETE treated as one SAP transaction). Both `SLBatchRequest.Add*` and `SLBatchChangeset.Add*` take an `SLODataQuery` (e.g. `changeset.AddPost(SLODataQuery.For("JournalEntries"))`), which `SLBatchOperation` resolves to its final `Path` string via `.Build()` in the constructor — same enforcement as the non-batch calls. `SLBatchRequestBuilder.Build` renders the SAP-specific multipart/mixed wire format: outer `batch_{guid}` boundary, one `changeset_{guid}` boundary per changeset, and inside a changeset an extra blank line between the MIME part headers and the `Content-ID` before the HTTP request line — this exact layout was validated against a real Service Layer and is easy to break by "cleaning up" whitespace. `SLBatchResponseParser` parses the corresponding multipart response back into a `SLBatchResponse`.

### SQLQueries (`Domain/SLs/SQLQueries`, `Infra/SLs/SQLQueries`)

Wraps SAP B1's User Queries (`SQLQueries` resource). `SQLQuerySLRepository.ListOrCreateSQLQuery` calls `List`, and if SAP returns SL error code `-2028` (query doesn't exist), transparently creates it via `Create` then retries `List` — the intended way to run an ad-hoc SQL query is idempotent get-or-create, not separate exists/create calls.

### SAP entities & enums (`Domain/SLs/Entities`)

One folder per Service Layer resource under `Domain/SLs/Entities/<Resource>/` (folder name = the matching `SLResource` constant), each with an `<EntityType>SL` data class + an (often-empty) `<EntityType>SLFilter : SAPB1SLFilterBase`. Coverage: every `B1ObjectEnum` member that actually has a Service Layer REST endpoint (132 of its 139 values — `BoRecordset`, `BoRecordsetEx`, `BoBridge`, `JournalVouchers`, `WorkOrders`, `PurchaseInvoicesReserves`, `InvoicesReserves` are DI-API/COM-only concepts with no OData entity and are simply not modeled). Several `B1ObjectEnum` names map to a *different* real EntitySet name than you'd guess from the enum (e.g. `SaleOrders`→`Orders`, `CurrencyCodes`→`Currencies`, `UserFields`→`UserFieldsMD`) — when in doubt, check `SLResource` for the real constant rather than assuming the enum name.

Several resources share one `EntityType` (same schema, different endpoint) — don't duplicate the class, just add the `SLResource` constant:
- `DocumentSL`/`DocumentLineSL` (`Entities/Documents`) back 26 resources: Invoices, Orders, PurchaseInvoices, PurchaseOrders, DownPayments, PurchaseDownPayments, CreditNotes, DeliveryNotes, Returns, Quotations, Drafts, PurchaseCreditNotes, PurchaseDeliveryNotes, PurchaseReturns, PurchaseQuotations, CorrectionInvoice(Reversal), CorrectionPurchaseInvoice(Reversal), InventoryGenEntries/Exits, PurchaseRequests, ReturnRequest, GoodsReturnRequest, SelfInvoices, SelfCreditMemos.
- `PaymentSL` (`Entities/Payments`) backs IncomingPayments, VendorPayments, PaymentDrafts.
- `StockTransferSL` (`Entities/StockTransfers`) backs StockTransfers, StockTransferDrafts, InventoryTransferRequests.
- `SalesTaxInvoiceSL`/`PurchaseTaxInvoiceSL` have their own `EntityType` (not `Document`) despite being marketing-document-like.

Every class is **fidelity to top-level scalar properties only, deliberately not exhaustive** — each one's XML doc comment lists which nested sub-collections/complex types (e.g. `BusinessPartner`'s `BPAddress`/`BPBankAccount`/`ContactEmployee`, `Item`'s `ItemPrice`/`ItemWarehouseInfo`, `Document`'s `DocumentLines` being the one exception that *is* modeled) are **not yet modeled** — check that comment before assuming a field is missing by accident. Tenant-specific UDFs (`U_*`) are excluded everywhere — they belong to whichever SAP install produced `metadata.xml`, not the general-purpose lib. Anything not modeled is still reachable via `.Select`/`.CustomParam` on `SLODataQuery` against the raw field name.

**Every property on every entity/filter class is nullable** (`string?`, `int?`, `DateTime?`, `List<T>?`, ...) — an explicit app requirement: Service Layer's `$select` and OpenType entities mean a field can simply be absent from a response, and a non-nullable `int`/`DateTime` can't distinguish "not returned" from "returned as zero/default". When adding a new property to any entity class, make it nullable too, consistent with the rest of the class.

SAP `EnumType`s (e.g. `BoYesNoEnum`, `BoStatus`, `DocumentAuthorizationStatusEnum`) show up on entity properties as plain `string?`, **not** C# `enum`s — Service Layer serializes these fields as the member-name string, and `SLConnection.JsonOptions` has no `JsonStringEnumConverter` registered, so a real `enum`-typed property would fail to deserialize. Each such property has a one-line XML doc comment naming the real SAP enum (e.g. `/// <summary>SAP BoDocSummaryTypes.</summary>`), except `BoYesNoEnum` which instead references the matching `SLYesNo` struct (`Domain/SLs/Entities/Enums`, `Yes="tYES"`/`No="tNO"`) — the only SAP enum with a dedicated helper struct so far; others are documented but not (yet) given constants. (`B1ObjectEnum` and `SLDocumentAuthorizationStatusEnum` predate this convention and are real `int`-backed `enum`s used as local lookup/reference tables, not bound to JSON.)

### Errors (`Domain/Exceptions/SAP_B1_SLException.cs`)

All library-raised errors are `SAP_B1_SLException` wrapping `SAP_B1_SLErrorEnum`; the exception message is built from the enum's `[Description]` attribute via `string.Format`, so enum members with `{0}` placeholders must always be constructed with a matching value. `.Code` is the local enum; `.SLCode`/`.SLMessage` (when present) are the raw values SAP itself returned — check `.SLCode` (a string) when branching on a specific SAP error like `-2028`, not `.Code`.
