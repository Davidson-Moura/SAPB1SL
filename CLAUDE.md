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

## Architecture

### Layering

- `SapB1SL/Domain/` — pure domain: models, DTOs, interfaces, query/filter builders, exceptions. No I/O.
- `SapB1SL/Infra/` — implementations that talk over HTTP: `SLConnection` (session + HTTP verbs), the batch request builder/response parser, and the SQLQueries repository. Infra types implement Domain interfaces (e.g. `SLConnection : ISLConnection`, `SQLQuerySLRepository : ISQLQuerySLRepository`) and are constructor-injected with them (see `SQLQuerySLRepository`, which only depends on `ISLConnection`).

### Namespace convention is NOT folder-based — read this before adding a file

Physical folders are `SapB1SL/Domain/**` and `SapB1SL/Infra/**`, but the C# namespaces mostly do *not* say `SapB1SL.*`. There are two conventions in play, split by subtree:

- `SapB1SL/Domain/SLs/**` (except `Errors/` and `Models/**`) → namespace `Api.Domain.SLs...` (e.g. `Api.Domain.SLs.Queries`, `Api.Domain.SLs.Batches`, `Api.Domain.SLs.Entities.Enums`).
- `SapB1SL/Infra/SLs/**` → namespace `Api.AppInfra.SLs...` (e.g. `Api.AppInfra.SLs.Batches`).
- `SapB1SL/Domain/Exceptions`, `SapB1SL/Domain/Extensions`, `SapB1SL/Domain/SLs/Errors`, `SapB1SL/Domain/SLs/Models/**` → namespace `SapB1SL.Domain...` (matches the folder).

When adding a new file, match the namespace of its **sibling files in the same folder** rather than assuming it follows the path — the two conventions coexist by design (or by history) and both are in active use.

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

### Errors (`Domain/Exceptions/SAP_B1_SLException.cs`)

All library-raised errors are `SAP_B1_SLException` wrapping `SAP_B1_SLErrorEnum`; the exception message is built from the enum's `[Description]` attribute via `string.Format`, so enum members with `{0}` placeholders must always be constructed with a matching value. `.Code` is the local enum; `.SLCode`/`.SLMessage` (when present) are the raw values SAP itself returned — check `.SLCode` (a string) when branching on a specific SAP error like `-2028`, not `.Code`.
