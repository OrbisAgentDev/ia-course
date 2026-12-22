# 0001: Cache for /items

## Context

`/items` is being brought back to Store.API. It was removed when KNO-8 was reverted, and that revert was a test. Readers must see changes as soon as data is written.

## Decision

The cache is in-process (`IMemoryCache`), with one copy per API instance. Entries never expire on a timer. Any successful POST, PUT or DELETE on `/items` removes the cached list before responding. Caching is behind the `Features:ItemsCache` flag, which is off by default.

## Consequences

This design works for a single instance only. With more than one API instance, each copy goes stale independently. Items are kept in memory, so they are lost on restart.

## Future

Move to a shared cache (Redis through Aspire) before the API runs as more than one instance. That is wanted, but not in the near future.
