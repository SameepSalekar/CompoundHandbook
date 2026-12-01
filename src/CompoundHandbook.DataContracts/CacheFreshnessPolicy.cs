
/*
CacheFreshnessPolicy provides the functionality required to determine
whether a cached chemical-property entry should still be considered
fresh within the Compound Handbook.

The Compound Handbook retrieves chemical-property information
associated with chemical substances.

Examples of chemical properties include melting point, boiling point,
density, and other experimental or reference property values.

Some of this information may be obtained from external
chemical-property providers.

External property retrieval may involve network communication,
database queries, or other operations that require additional time
and computational resources.

Repeatedly retrieving the same chemical-property information
would be unnecessary when a previously retrieved value
is still considered valid.

For this reason, the Compound Handbook Property Data architecture
includes a caching mechanism.

A cache stores previously retrieved information so that
the application can reuse it when appropriate.

The current cache architecture represents an individual
cached chemical-property result using CachedPropertyEntry.

CachedPropertyEntry contains three important properties.

Property stores the chemical-property information
associated with the cached entry.

RetrievedAt records the point in time when the property
was originally retrieved.

ExpiresAt records the point in time when the cached entry
should stop being considered fresh.

These timestamps allow the application to determine
whether previously retrieved information can still
be reused or whether another retrieval may be necessary.

However, CachedPropertyEntry is primarily a data object.

Its responsibility is to store the cached information
and the timestamps associated with that information.

It should not independently determine whether its
stored property is still fresh.

That decision belongs to a separate component.

Within the Compound Handbook architecture, the
ICacheFreshnessPolicy interface defines the operation
required to evaluate cache freshness.

CacheFreshnessPolicy provides the concrete implementation
of that interface.

Its responsibility is deliberately narrow.

It compares the supplied current time with the expiration
timestamp stored inside a CachedPropertyEntry.

The current freshness rule is based on a strict
comparison between these two timestamps.

A cached entry is fresh when the supplied current time
is earlier than its expiration timestamp.

A cached entry is stale when the supplied current time
is equal to or later than its expiration timestamp.

This means that the cached entry becomes stale
at the exact moment its expiration time is reached.

For example, consider a cached chemical-property entry
retrieved at 10:00 AM with an expiration time of 11:00 AM.

At 10:30 AM, the entry is fresh because its expiration
time has not yet been reached.

At 10:59 AM, the entry is still fresh for the same reason.

At exactly 11:00 AM, the entry becomes stale.

At 11:30 AM, the entry remains stale because its expiration
time has already passed.

The comparison deliberately uses the less-than operator
rather than the less-than-or-equal-to operator.

This distinction ensures that an entry is not considered
fresh at its exact expiration timestamp.

CacheFreshnessPolicy does not determine how long
a chemical-property entry should remain cached.

The cache lifetime is determined elsewhere when
the CachedPropertyEntry is created.

For example, CachedChemicalPropertyService may receive
a configured cache lifetime and use that duration
to calculate the ExpiresAt timestamp.

CacheFreshnessPolicy does not calculate or modify
that expiration timestamp.

It only evaluates the timestamp already stored
inside the cached entry.

The Compound Handbook cache architecture therefore
separates several related responsibilities.

CachedPropertyEntry stores the cached property
and its retrieval and expiration timestamps.

IChemicalPropertyCache defines the operations used
to store and retrieve cached entries.

CacheFreshnessPolicy determines whether a cached entry
is still fresh at a specified point in time.

CachedChemicalPropertyService coordinates cache usage
and external chemical-property retrieval.

This separation follows the Single Responsibility Principle,
which encourages each component to have one clearly
defined responsibility.

It also makes the freshness policy independent
of the particular cache-storage implementation.

For example, cached entries may eventually be stored
in memory, a local database, or another persistence system.

CacheFreshnessPolicy does not need to know where
the cached entry was stored.

It only requires the CachedPropertyEntry
and the time at which freshness should be evaluated.

The policy performs the following operations:
(i)   Verify that a CachedPropertyEntry object was supplied.
(ii)  Read the ExpiresAt timestamp from the cached entry.
(iii) Compare the supplied current time with ExpiresAt.
(iv)  Determine whether the current time is earlier than expiration.
(v)   Return true when the cached entry is fresh.
(vi)  Return false when the cached entry is stale.

The policy does not modify the CachedPropertyEntry.

It does not retrieve chemical properties from external providers.

It does not store entries in the cache.

It does not calculate cache lifetimes or expiration timestamps.

Its responsibility is limited to interpreting the
expiration information already associated with
a cached chemical-property entry.
*/

/*
CacheFreshnessPolicy is declared as a sealed class
that implements ICacheFreshnessPolicy.

The sealed keyword prevents another class from
inheriting from this class.

ICacheFreshnessPolicy is an interface that defines
the operation required to determine whether
a CachedPropertyEntry is still fresh.

By implementing ICacheFreshnessPolicy, this class
agrees to provide the IsFresh method required
by the interface.

The IsFresh method receives two parameters.

The entry parameter contains the CachedPropertyEntry
whose freshness should be evaluated.

The now parameter contains the point in time
at which the freshness evaluation is performed.

The method returns a Boolean value.

The bool type represents one of two possible values.

A return value of true indicates that the cached
entry is still fresh.

A return value of false indicates that the cached
entry has expired and should be considered stale.

The implementation uses DateTimeOffset to represent
the current time supplied to the method.

DateTimeOffset represents a date and time together
with an offset from Coordinated Universal Time.

This is useful when timestamps may originate from
different computers, systems, or time zones.

For example, two DateTimeOffset values may use
different UTC offsets while representing the
same actual instant in time.

DateTimeOffset comparisons account for those offsets
when comparing the represented instants.

This allows the freshness policy to compare timestamps
without manually converting them between time zones.

The implementation uses the less-than operator
to compare now with entry.ExpiresAt.

The expression 'now < entry.ExpiresAt' evaluates
to true when now represents an earlier instant
than the expiration timestamp.

It evaluates to false when now is equal to
or later than the expiration timestamp.

The policy therefore considers an entry stale
at the exact moment its expiration time is reached.

The implementation uses ArgumentNullException.ThrowIfNull(...)
to verify that the CachedPropertyEntry exists.

ArgumentNullException is an exception used when
a method receives a null argument that is not permitted.

Rejecting a null entry before accessing ExpiresAt
prevents a less informative NullReferenceException
from occurring later.

The class does not contain instance fields
or mutable internal state.

It does not store the current time internally.

Instead, the current time is supplied directly
through the now parameter.

This design makes the freshness calculation deterministic.

For a given CachedPropertyEntry expiration timestamp
and a given now value, the method always produces
the same Boolean result.

This is particularly useful for unit testing.

A test can create a CachedPropertyEntry with a known
expiration timestamp and supply an exact DateTimeOffset
to the IsFresh method.

The test does not need to depend on the computer's
current clock or DateTimeOffset.Now.

This allows the freshness policy to be tested
repeatedly with predictable results.

The class does not determine cache lifetime,
perform cache retrieval, or contact external
chemical-property providers.

Those responsibilities remain assigned to other
components within the Compound Handbook architecture.
*/

using System;

namespace CompoundHandbook.DataContracts
{
    /*
    CacheFreshnessPolicy is the concrete implementation
    of ICacheFreshnessPolicy.

    It determines whether a CachedPropertyEntry
    is still fresh by comparing a supplied timestamp
    with the entry's expiration timestamp.

    The policy does not calculate expiration times
    or modify cached chemical-property information.
    */
    public sealed class CacheFreshnessPolicy : ICacheFreshnessPolicy
    {
        /*
        IsFresh determines whether the supplied
        CachedPropertyEntry should still be considered
        fresh at the specified point in time.

        The entry parameter represents the cached
        chemical-property entry being evaluated.

        The now parameter represents the point in time
        at which freshness should be checked.

        The method compares now with entry.ExpiresAt.

        It returns true when now is earlier
        than the expiration timestamp.

        It returns false when now is equal to
        or later than the expiration timestamp.

        The method does not modify the cached entry
        or calculate a new expiration time.
        */
        public bool IsFresh(CachedPropertyEntry entry, DateTimeOffset now)
        {
            /*
            Verify that a CachedPropertyEntry object
            was supplied.

            ArgumentNullException.ThrowIfNull(...)
            examines the supplied reference and throws
            an ArgumentNullException when entry is null.

            The freshness policy requires a cached entry
            because the expiration timestamp is stored
            inside its ExpiresAt property.

            Without this object, the method cannot
            determine when the cached information expires.

            Rejecting a null argument immediately
            prevents subsequent code from attempting
            to access ExpiresAt through a null reference.

            This also makes the method's precondition
            explicit to callers.
            */
            ArgumentNullException.ThrowIfNull(entry);

            /*
            Compare the supplied current time with
            the cached entry's expiration timestamp.

            The now parameter contains a DateTimeOffset
            representing the time at which the cache
            freshness check is being performed.

            entry.ExpiresAt contains the DateTimeOffset
            representing the expiration instant
            associated with the cached property.

            The less-than operator compares these values.

            If now is earlier than entry.ExpiresAt,
            the expression evaluates to true.

            This means that the cached entry has
            not yet reached its expiration time.

            The entry is therefore considered fresh.

            If now is equal to entry.ExpiresAt,
            the expression evaluates to false.

            This means that the cached entry expires
            at the exact expiration timestamp.

            If now is later than entry.ExpiresAt,
            the expression also evaluates to false.

            This means that the cached entry
            has already expired.

            DateTimeOffset comparisons account for
            the UTC offsets associated with the values.

            Consequently, the comparison evaluates
            the represented instants rather than
            merely comparing their displayed local times.

            The resulting Boolean value is stored
            in the local variable named isFresh.

            The variable contains true for a fresh
            entry and false for a stale entry.
            */
            bool isFresh = now < entry.ExpiresAt;

            /*
            Return the result of the freshness comparison.

            If isFresh is true, the cached entry
            has not yet reached its expiration time.

            If isFresh is false, the cached entry
            has reached or passed its expiration time.

            The calling component can use this result
            when deciding whether previously retrieved
            chemical-property information may be reused.

            CacheFreshnessPolicy does not independently
            retrieve a replacement property when
            an entry is stale.

            That responsibility belongs to the
            cache-coordination component.

            This completes the freshness evaluation.
            */
            return isFresh;
        }
    }
}