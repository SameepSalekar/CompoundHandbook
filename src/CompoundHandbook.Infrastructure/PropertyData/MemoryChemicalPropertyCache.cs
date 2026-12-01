/*
MemoryChemicalPropertyCache provides an in-memory implementation of the Compound Handbook's IChemicalPropertyCache contract.
The Compound Handbook may retrieve experimental chemical properties from external property providers.
Repeatedly contacting an external provider for the same information can be unnecessary when a previously retrieved value is still available.
A cache allows the program to temporarily store that information.

The architecture separates several responsibilities
PropertyCacheKey identifies WHAT cached property is being requested.
CachedPropertyEntry stores the experimental property together with its retrieval and expiration timestamps.
IChemicalPropertyCache defines HOW cached entries can be looked up and stored.
ICacheFreshnessPolicy decides whether an existing cached entry should currently be treated as fresh or stale.
MemoryChemicalPropertyCache is one concrete implementation of IChemicalPropertyCache. It stores memory only
application memory.

The whole procees will be:
Application starts -> Empty Memory Cache -> Set(...) -> Entry is stored in memory -> Lookup(...) ->
{Entry is absent} -> Miss                     ___> HitFresh
{Entry is present} -> {Freshness Policy} -----|____> HitStale

This implementation is all memory-based, therefore its contents will disappear when the application process terminates.
A future implementation could store the same cache information in a database, distributed cache, or another persistence 
mechanism while still implementing the same IChemicalPropertyCache interface.
*/

/*
This implementation uses a Dictionary to store cached entries.
Dictionary represents PropertyCacheKey -> CachedPropertyEntry
However, PropertyCacheKey is currently a normal class and does not define value-based equality.

Two separately constructed PropertyCacheKey objects containing identical EntityId, PropertyKind or 
ProviderKey would therefore not automatically behave as the same DictionaryKey.

To avoid changing the existing DataContracts class, this implementation creates an internal string 
storage key from those three values.
We must need to implement the OR Boolean function, so that we won't miss any important internal keys.
For this, dictionary has to use 'Dictionary<string, CachedPropertyEntry>' and not
Dictionary<PropertyCacheKey, CachedPropertyEntry>.

This class will also recieve ICacheFreshnessPolicy through its constructor. We can call this dependency injection
because MemoryChemicalPropertyCache does not invent its own freshness rule instead it asks the supplied policy.
This keeps storage and freshness policy as separate responsibilities.
*/

using System;
using System.Collections.Generic;
using CompoundHandbook.DataContracts;

namespace CompoundHandbook.Infrastructure.PropertyData 
{
    // MemoryChemicalPropertyCache is a concrete implementation of IChemicalPropertyCache. It stores cached experimental-property entries in memory.
    public sealed class MemoryChemicalPropertyCache : IChemicalPropertyCache 
    {
        /*
        'entries' is the in-memory storage used by this cache.
        The key is a normalized string created from EntityId, PropertyKind, and ProviderKey.
        The value is 'CachedPropertyEntry'.
        Therefore each dictionary entry represents: Property identity -> cached property information
        */
        private readonly System.Collections.Concurrent.ConcurrentDictionary<string, CachedPropertyEntry> entries;

        /*
        freshnessPolicy determines whether a cached entry should currently be considered as fresh.
        The cache itself is responsible for storage and the policy is responsible for the freshness decision.
        */
        private readonly ICacheFreshnessPolicy freshnessPolicy;

        /*
        The following contructor will create a new memory cache.
        It recieves the freshness policy implementation that will be used whenever an existing cache is found.
        */
        public MemoryChemicalPropertyCache(ICacheFreshnessPolicy freshnessPolicy)
        {
            /*
            Store the supplied freshness policy. The cache can later call IsFresh(...) without knowing 
            the exact rule used by the policy.
            */
            this.freshnessPolicy = freshnessPolicy;

            /*
            Create the Dictionary that will hold cached entries.
            StringComparer.OrdinalIgnoreCase makes textual portions of the generated storage key case-insensitive.
            Provider keys differing only by capitalization will refer to the same cache location.
            */
            entries = new System.Collections.Concurrent.ConcurrentDictionary<string, CachedPropertyEntry>(StringComparer.OrdinalIgnoreCase);
        }
        
        /*
        Lookup searches the in-memory cache for the supplied PropertyCacheKey. The 
        method must return a PropertyCacheLookupResult.
        */
        public PropertyCacheLookupResult Lookup(PropertyCacheKey key) 
        {
            // Convert the PropertyCacheKey object into the normalized string representation used internally by this implementation.
            string storageKey = CreateStorageKey(key);

            // TryGetValue performs a dictionary lookup.
            if (!entries.TryGetValue(storageKey, out var entry))
            {
                /* 
                No cached entry exists for this key. Therefore it returns CacheLookupStatus.Miss. There is no 
                CachedPropertyEntry associated with a cache miss, so null is supplied as the Entry value.
                */ 
                return new PropertyCacheLookupResult(CacheLookupStatus.Miss, null);
            } 
                
            /*
            An entry was found. The cache now asks the freshness policy whether the entry should
            still be treated as fresh at the current UTC time. DateTimeOffset.UtcNow provides the 
            current time with a UTC offset.
            */
            bool isFresh = freshnessPolicy.IsFresh(entry, DateTimeOffset.UtcNow);

            // If the policy considers the entry fresh, return HitFresh together with the cached entry.
            if (isFresh)
            {
                return new PropertyCacheLookupResult(CacheLookupStatus.HitFresh, entry);
            }

            /* 
            The entry exists but the freshness policy rejected it. This is different 
            from a Miss because the cached information is actually present.
            Therefore, return HitStale and preserve the stale entry in the result.
            */
            return new PropertyCacheLookupResult(CacheLookupStatus.HitStale, entry);
        }

        /*
        Set stores a CachedPropertyEntry in memory using the supplied PropertyCacheKey.
        The method returns void because the IChemicalPropertyCache contract
        does not require a result from the storage operation.
        */
        public void Set(PropertyCacheKey key, CachedPropertyEntry entry)
        {
            // Convert the domain-oriented cache key into the internal string representation used by this dictionary.
            string storageKey = CreateStorageKey(key);

            /*
            The dictionary indexer performs an "insert or replace" operation.
            If the storageKey doesn't already exists, a new entry is added.
            And if the storageKey already exists, then the the previous CachedPropertyEntry gets replaced.
            This behavior is appropriate for a cache because newly retrieved information should replace an 
            older entry for the same cache key.
            */
            entries[storageKey] = entry;
        }

        // CreateStorageKey converts PropertyCacheKey into the representation used internally by this memory-cache implementation.
        private static string CreateStorageKey(PropertyCacheKey key)
        {
            // String interpolation combines the three identifying components.
            // PropertyKind is an enum. When inserted into the interpolated string, its named value is converted to text automatically.
            return $"{key.EntityId}|{key.PropertyKind}|{key.ProviderKey}";
        }    
    }
}