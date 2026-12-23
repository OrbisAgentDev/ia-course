# 0001: Cache for /items (removed)

## Status

Superseded. The in-memory cache for `/items` was removed in KNO-14.

## Context

KNO-11 added an in-process cache (`IMemoryCache`) for `GET /items`, behind the `Features:ItemsCache` flag (off by default). It only works for a single API instance, and readers must see writes immediately.

## Decision

Remove the cache, the flag and the `IMemoryCache` registration. `GET /items` reads the store directly.

## Consequences

Every read hits the store. Reads always see the latest writes.

## Future

If caching is needed again, use a shared cache (Redis through Aspire) rather than an in-process one.

## Update (KNO-15)

KNO-15 explicitly requested an in-memory cache for `GET /items` again. It is a write-through `CachingItemStore` decorator (`Items/Infrastructure`) over the backing store, with no flag. Writes update the store first and then the cache, so readers see them immediately. It remains single-instance only; the Redis recommendation above still applies if the API is scaled out.
