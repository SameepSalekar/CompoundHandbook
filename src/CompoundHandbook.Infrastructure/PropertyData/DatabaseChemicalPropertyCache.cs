/*
DatabaseChemicalPropertyCache provides a database-oriented implementation of
the Compound Handbook's IChemicalPropertyCache contract.
The Compound Handbook may retrieve experimental chemical-property information
from external property providers.
After retrieving such information, the Compound Handbook may cache the
property so that the same information does not need to be retrieved repeatedly.

The Infrastructure architecture contains two implementations of
IChemicalPropertyCache; those are MemoryChemicalPropertyCache and DatabaseChemicalPropertyCache.
MemoryChemicalPropertyCache represents temporary in-memory cache storage and
DatabaseChemicalPropertyCache represents the database-oriented cache implementation.
Both classes expose the same operations because both implement IChemicalPropertyCache.
This is why the code using IChemicalPropertyCache does not need to know which concrete cache 
implementation is being used.

The cache contract requires a Lookup() and Set() function
DatabaseChemicalPropertyCache also uses ICacheFreshnessPolicy when determining 
whether an existing entry should be reported as HitFresh or HitStale.

The class does NOT introduce another persistence interface because the current Infrastructure 
UML does not define one. It also does not introduce a specific database technology.
For now, the database cache maintains its database-oriented record collection
internally while preserving the public behavior required by IChemicalPropertyCache.
*/

/*
DatabaseChemicalPropertyCache must implement the operations declared by IChemicalPropertyCache.
Until a specific database technology is introduced by the architecture, the class uses an internal 
Dictionary to represent its stored cache records. The Dictionary maps string to CachedPropertyEntry,
where the string represents the identity contained in PropertyCacheKey.

This cache also does not defines its own freshness rule. And even in this class the OR function will
be utilized to ensure that no internal key is missed.
*/

using System;
using System.Collections.Generic;
using CompoundHandbook.DataContracts;

namespace CompoundHandbook.Infrastructure.PropertyData 
{
    // DatabaseChemicalPropertyCache is the database-oriented implementation of IChemicalPropertyCache shown in the Infrastructure UML.
    public sealed class DatabaseChemicalPropertyCache : IChemicalPropertyCache
    {
        /* 
        'records' represents the cache records maintained by this implementation. Each entry associates 
        Each entry associates PropertyCacheKey identity to CachedPropertyEntry. The internal key is 
        represented as a string containing the three identifying parts of PropertyCacheKey.
        */
        private readonly System.Collections.Concurrent.ConcurrentDictionary<string, CachedPropertyEntry> records;

        // freshnessPolicy determines whether a CachedPropertyEntry should currently be considered fresh or not.
        // This responsibility remains separate from cache storage
        private readonly ICacheFreshnessPolicy freshnessPolicy;

        /*
        The constructor creates the database-oriented cache implementation.
        The freshness policy is supplied through dependency injection.
        This allows the Compound Handbook to change the freshness rule without changing DatabaseChemicalPropertyCache itself
        */
        public DatabaseChemicalPropertyCache(ICacheFreshnessPolicy freshnessPolicy)
        {
            // Store the supplied freshness policy.
            this.freshnessPolicy = freshnessPolicy;

            // Create the internal collection used to represent the stored cache records.
            // OrdinalIgnoreCase allows textual portions of the generated key to be compared without case sensitivity.
            records = new System.Collections.Concurrent.ConcurrentDictionary<string, CachedPropertyEntry>(StringComparer.OrdinalIgnoreCase);
        }

        // Lookup searches for a cached experimental property corresponding to the supplied PropertyCacheKey.
        public PropertyCacheLookupResult Lookup(PropertyCacheKey key)
        {
            // Convert the supplied PropertyCacheKey into the internal key used by this implementation.
            string storageKey = CreateStorageKey(key);

            /*
            TryGetValue searches the stored records. If the key (i.e. entry) is found, it will recieve
            the associated CachedPropertyEntry. If the key is not found, TryGetValue returns false.
            */
            if (!records.TryGetValue(storageKey, out var entry))
            {
                // No cached property exists for the requested key. The lookup result here will be Miss.
                // Since no entry exists, the Entry portion of the result is null.
                return new PropertyCacheLookupResult(CacheLookupStatus.Miss, null);
            }

            // A CachedPropertyEntry was found.
            // Ask ICacheFreshnessPolicy whether that entry should still be considered fresh at the current time.
            bool isFresh = freshnessPolicy.IsFresh(entry, DateTimeOffset.UtcNow);

            // If the cached entry remains fresh, report HitFresh.
            if (isFresh)
            {
                return new PropertyCacheLookupResult(CacheLookupStatus.HitFresh, entry);
            }

            // An entry exists, but the freshness policy considers it stale. This is therefore HitStale rather than Miss.
            return new PropertyCacheLookupResult(CacheLookupStatus.HitStale, entry);
        }

        // Set stores a CachedPropertyEntry using the supplied PropertyCacheKey.
        // If an entry already exists for the same cache identity, the previous value is replaced.
        public void Set(PropertyCacheKey key, CachedPropertyEntry entry)
        {
            // Generate the internal storage identity.
            string storageKey = CreateStorageKey(key);

            /*
            The Dictionary indexer provides insert-or-replace behavior. If the storageKey doesn't exists,
            a new cached record will be created, and if the storageKey already exists, then the exisiting
            CachedPropertyEntry is replaced. This allows newly retrieved property information to replace an
            older cached value
            */ 
            records[storageKey] = entry;
        }

        // CreateStorageKey produces the internal identity used to locate cache records.
        private static string CreateStorageKey(PropertyCacheKey key)
        {
            // String interpolation combines the three identifying components.
            return $"{key.EntityId}|{key.PropertyKind}|{key.ProviderKey}";
        }
    }
}