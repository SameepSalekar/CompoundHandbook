/*
EXPERIMENTAL CHEMICAL PROPERTY RETRIEVAL

Chemical entities can be associated with various physical and chemical
properties that describe their behavior under particular conditions.

Examples of such properties include:

(i) Melting Point.
(ii) Boiling Point.
(iii) Density.
(iv) Solubility.
(v) Vapor Pressure.
(vi) Enthalpy of Formation.

Certain chemical properties cannot be reliably determined from the
molecular formula or molecular connectivity alone.

For example, knowing that the molecular formula associated with Ethanol
is C2H6O does not directly provide its experimentally measured boiling point.

Furthermore, Ethanol and Dimethyl Ether have the same molecular formula
but significantly different boiling points because of differences in
their molecular structures and intermolecular interactions.

Therefore, the Compound Handbook requires a mechanism through which
previously recorded experimental chemical property information can be
retrieved.

This information may originate from chemical databases, scientific
publications, experimental measurements, or other documented sources.

The Compound Handbook should also preserve information concerning the
origin and experimental conditions associated with each measurement.

For example, an experimentally measured boiling point may be represented
using the following information:

Chemical Entity: Ethanol
Property: Boiling Point
Value: 78.37
Unit: Degrees Celsius
Conditions: Atmospheric pressure of approximately 101.325 kPa
Source: Documented experimental reference

The numerical value alone does not communicate all the information
required to properly interpret the experimental measurement.

This is why the Compound Handbook represents experimental chemical
properties using several associated Domain objects:

(i) ExperimentalPropertyKind : Identifies the type of chemical property being represented.
(ii) ChemicalQuantity : Represents the numerical value and its associated unit of measurement.
(iii) PropertyConditions : Represents information concerning the conditions associated with the measurement.
(iv) PropertySource : Represents information concerning the provider and reference associated with the measurement.
(v) ExperimentalKind : Combines the property type, measured quantity, experimental conditions, and source information.
*/

/*
OFFLINE CHEMICAL PROPERTY PROVIDER

Chemical property information can be retrieved from different types
of information providers.

An online chemical property provider may communicate with an external
chemical database through a network connection.

An offline chemical property provider retrieves information that is
already available locally without requiring an external network request
during the retrieval operation.

The Compound Handbook maintains locally available chemical information
using ExternalChemicalEntityDto objects.

Each ExternalChemicalEntityDto object can contain a collection of
CatalogProperty objects associated with the corresponding chemical entity.

A CatalogProperty object contains the following information:

(i) Kind : Identifies the type of chemical property represented by the record.
(ii) Value : Represents the numerical value associated with the chemical property.
(iii) Unit : Identifies the unit associated with the numerical value.
(iv) Conditions : Describes the conditions associated with the recorded measurement.
(v) Provider : Identifies the provider from which the property information was obtained.
(vi) Reference : Provides the reference associated with the recorded property information.

However, CatalogProperty belongs to the external chemical data
representation rather than the Compound Handbook's Domain representation.

Therefore, the locally stored property records must be converted into
the corresponding Domain objects before they are returned to other
components of the Compound Handbook.

This is why OfflineChemicalPropertyProvider is being created.

The OfflineChemicalPropertyProvider performs the following operations:

(i) Identifies the locally available chemical record associated with the requested chemical entity.
(ii) Retrieves the property records associated with that chemical entity.
(iii) Selects only the property types requested by the calling component.
(iv) Rejects property records containing nonfinite numerical values.
(v) Rejects property records that do not contain a unit, provider, or reference.
(vi) Converts the accepted property records into the corresponding Domain objects.
(vii) Returns the retrieved properties together with any applicable informational message.

The provider does not independently perform chemical experiments,
calculate unknown chemical properties, or communicate with an external
chemical database.

It retrieves and transforms chemical property information that has
already been supplied through the local catalog.
*/

/*
EXPERIMENTAL PROPERTY DATA VALIDATION

The presence of a chemical property record inside a local catalog does
not necessarily mean that the record contains sufficient information
to be returned to the Compound Handbook.

For example, consider the following numerical property value:

Value = 78.37

Without an associated unit, it is not possible to determine whether
this value represents degrees Celsius, degrees Fahrenheit, Kelvin,
or another quantity.

Similarly, an experimental property without an associated provider
or reference lacks the source information required to identify where
the recorded measurement originated.

The current implementation therefore requires each returned property
record to contain:

(i) A property type that was requested by the calling component.
(ii) A finite numerical value.
(iii) A nonempty unit of measurement.
(iv) A nonempty provider.
(v) A nonempty reference.

A finite numerical value is a numerical value that is neither NaN
(Not a Number), Positive Infinity, nor Negative Infinity.

The implementation uses double.IsFinite() to determine whether the
numerical value associated with a property satisfies this requirement.

However, these validation operations do not independently establish
the scientific accuracy of the recorded measurement.

For example, the presence of a nonempty unit string does not guarantee
that the unit is dimensionally appropriate for the specified property.

Similarly, the presence of a provider and reference does not guarantee
that the referenced information is scientifically reliable or that
the reference can actually be accessed.

The current implementation performs basic data-completeness and
numerical-validity checks rather than comprehensive scientific
validation of experimental measurements.
*/

using CompoundHandbook.DataContracts;
using CompoundHandbook.Domain;
using CompoundHandbook.Infrastructure.ChemicalData;

namespace CompoundHandbook.Infrastructure.PropertyData
{
    /*
    The following OfflineChemicalPropertyProvider class provides a
    concrete implementation of the IChemicalPropertyProvider interface.

    IChemicalPropertyProvider establishes the contract that components
    responsible for retrieving chemical property information must follow.

    By implementing this interface, OfflineChemicalPropertyProvider can
    be used by other components without requiring those components to
    depend directly upon its particular retrieval implementation.

    For example, a component requesting experimental chemical properties
    can depend upon IChemicalPropertyProvider without needing to know
    whether the underlying implementation retrieves information from
    a local catalog or an external chemical database.

    The class is declared as sealed.

    This prevents another class from inheriting from
    OfflineChemicalPropertyProvider.

    The class uses the primary constructor syntax introduced for
    ordinary C# classes in C# 12.

    The primary constructor receives the following parameter:

    IReadOnlyCollection<ExternalChemicalEntityDto> records

    The records parameter represents the collection of externally
    represented chemical entities available to the offline provider.

    Each ExternalChemicalEntityDto object can contain experimental
    property records associated with its corresponding chemical entity.

    The IReadOnlyCollection interface allows the provider to enumerate
    the supplied collection and retrieve its Count without exposing
    collection-modification operations through that interface.

    However, IReadOnlyCollection does not necessarily establish that
    the underlying collection or the objects contained inside it
    are immutable.

    Since the records parameter is used inside the GetProperties
    instance method, the compiler retains the parameter value as
    part of the constructed provider's state.

    Supplying the collection through the constructor is a form of
    constructor-based dependency injection.

    The OfflineChemicalPropertyProvider does not independently
    construct or load the local chemical catalog.

    Instead, the collection upon which it depends is supplied by
    the component responsible for constructing the provider.
    */
    public sealed class OfflineChemicalPropertyProvider(IReadOnlyCollection<ExternalChemicalEntityDto> records) : IChemicalPropertyProvider
    {
        /*
        The following GetProperties method retrieves locally available
        experimental chemical properties associated with a particular
        chemical entity.

        The method receives the following parameter:

        PropertyQuery query

        PropertyQuery represents a request for chemical property
        information.

        The current implementation uses two pieces of information
        contained inside the supplied PropertyQuery object:

        (i) Entity : Identifies the chemical entity whose experimental properties must be retrieved.
        (ii) RequestedKinds : Identifies the types of experimental chemical properties requested by the calling component.

        For example, a PropertyQuery may request the melting point,
        boiling point, and density associated with Ethanol.

        The provider examines the locally available chemical property
        records and returns only the supported records corresponding
        to those requested property types.

        The return datatype of the method is PropertyRetrievalResult.

        PropertyRetrievalResult allows the retrieved experimental
        property information and any associated informational messages
        to be returned together.

        The method performs its retrieval operation synchronously
        because the supplied chemical records are already available
        through the local collection.

        No asynchronous file-reading or network communication
        operations are performed by this method.
        */
        public PropertyRetrievalResult GetProperties(PropertyQuery query)
        {
            /*
            Determines whether the supplied PropertyQuery reference
            is null.

            ArgumentNullException.ThrowIfNull() throws an
            ArgumentNullException when the supplied argument is null.

            If query contains a valid object reference, execution
            continues normally.

            This prevents the subsequent operations from attempting
            to retrieve Entity or RequestedKinds through a null
            PropertyQuery reference.

            However, this operation does not independently validate
            the individual properties contained inside the supplied
            PropertyQuery object.
            */
            ArgumentNullException.ThrowIfNull(query);

            /*
            CHEMICAL ENTITY RECORD RETRIEVAL

            Searches the locally available chemical entity records
            for a record associated with the chemical entity specified
            inside the supplied PropertyQuery.

            The FirstOrDefault() method provided by LINQ retrieves
            the first element of a collection that satisfies the
            supplied condition.

            The following lambda expression:

            record => record.ExternalId == query.Entity.Id

            compares the ExternalId associated with each locally
            available chemical record against the Id associated
            with the requested Domain chemical entity.

            The ExternalId property belongs to the external chemical
            data representation.

            The Id property belongs to the Compound Handbook's
            Domain chemical entity representation.

            The ChemicalEntityMapper uses the external identifier
            when constructing the corresponding Domain chemical
            entity.

            Consequently, the identifier can be used to associate
            the Domain entity with its original catalog record.

            For example:

            ExternalChemicalEntityDto.ExternalId = "702"
            ChemicalEntity.Id = "702"

            Since both identifiers contain the same value, the
            corresponding external chemical record satisfies
            the supplied search condition.

            The string equality operator performs a case-sensitive
            ordinal comparison of the identifier values.

            Therefore, the identifiers "CHEM-001" and "chem-001"
            are not considered equivalent by this operation.

            If multiple records contain the same matching identifier,
            FirstOrDefault() retrieves only the first matching
            record encountered during enumeration.

            If no matching record exists, FirstOrDefault() returns
            the default value associated with ExternalChemicalEntityDto.

            Since ExternalChemicalEntityDto is a record class,
            its default value is null.

            The resulting record reference is assigned to the
            variable named record.
            */
            var record = records.FirstOrDefault(record => record.ExternalId == query.Entity.Id);

            /*
            CHEMICAL PROPERTY FILTERING AND DOMAIN OBJECT CONSTRUCTION

            The following LINQ expression performs three primary
            operations:

            (i) Retrieves the property collection associated with the matching chemical record.
            (ii) Filters the property collection according to the requested property types and data-validity requirements.
            (iii) Converts the accepted CatalogProperty objects into ExperimentalKind Domain objects.

            PROPERTY COLLECTION RETRIEVAL

            The following expression:

            record?.Properties

            uses the null-conditional operator.

            If record contains a valid ExternalChemicalEntityDto
            reference, the expression retrieves its Properties
            collection.

            If record is null, the expression evaluates to null
            without attempting to access the Properties property.

            The subsequent null-coalescing operator:

            ?? []

            supplies an empty collection when the preceding
            expression evaluates to null.

            Consequently, the property-filtering operation can
            proceed using an empty collection when no matching
            chemical record exists.

            The same behavior applies if the Properties collection
            associated with an existing record is itself null.

            PROPERTY FILTERING

            The Where() method provided by LINQ selects only those
            elements of a collection that satisfy the supplied
            Boolean condition.

            Each CatalogProperty object is examined against the
            following requirements:

            (i) query.RequestedKinds.Contains(property.Kind) : Determines whether the property type is included among the requested experimental property types.
            (ii) double.IsFinite(property.Value) : Determines whether the numerical property value is neither NaN nor positive or negative infinity.
            (iii) !string.IsNullOrWhiteSpace(property.Unit) : Determines whether the property contains a nonempty unit of measurement.
            (iv) !string.IsNullOrWhiteSpace(property.Provider) : Determines whether the property contains a nonempty provider.
            (v) !string.IsNullOrWhiteSpace(property.Reference) : Determines whether the property contains a nonempty reference.

            The logical AND operator combines these requirements.

            Consequently, every requirement must be satisfied
            before a CatalogProperty object is included in the
            resulting filtered sequence.

            For example, suppose the requested property types are:

            Boiling Point
            Density

            The locally available chemical record contains:

            Boiling Point = 78.37 Degrees Celsius
            Density = 0.789 g/cm3
            Melting Point = -114.1 Degrees Celsius

            Assuming that the required source information is present,
            the boiling point and density records satisfy the
            requested property-type condition.

            The melting point record is excluded because melting
            point was not included among the requested property types.

            Similarly, consider a property record containing:

            Property Type = Boiling Point
            Value = NaN
            Unit = Degrees Celsius

            Although boiling point may be among the requested
            property types, this record is excluded because
            double.IsFinite() returns false for NaN.

            The double.IsFinite() operation does not require the
            numerical value to be positive.

            Negative numerical values can represent valid chemical
            property measurements.

            For example, a melting point of -114.1 degrees Celsius
            is a finite numerical value and can satisfy this
            numerical-validity requirement.

            The string.IsNullOrWhiteSpace() method returns true
            when the supplied string is null, empty, or composed
            entirely of whitespace characters.

            Applying the logical negation operator requires the
            corresponding string to contain at least one
            non-whitespace character.

            The current implementation does not require the
            Conditions property to contain a nonempty value.

            Consequently, a measurement without documented
            experimental conditions can still be returned when
            all the other requirements are satisfied.

            DOMAIN OBJECT CONSTRUCTION

            After the filtering operation, the Select() method
            provided by LINQ transforms each accepted CatalogProperty
            object into an ExperimentalKind object.

            The ExperimentalKind constructor receives four arguments:

            (i) property.Kind : Identifies the type of experimental chemical property being represented.
            (ii) new ChemicalQuantity(property.Value, property.Unit) : Constructs the Domain representation of the numerical property value and its associated unit.
            (iii) new PropertyConditions(property.Conditions ?? "") : Constructs the Domain representation of the conditions associated with the recorded measurement.
            (iv) new PropertySource(property.Provider, property.Reference) : Constructs the Domain representation of the provider and reference associated with the recorded measurement.

            CHEMICAL QUANTITY

            The following expression:

            new ChemicalQuantity(property.Value, property.Unit)

            combines the numerical property value with its
            corresponding unit of measurement.

            For example:

            Value = 78.37
            Unit = "Degrees Celsius"

            These two values are supplied to the ChemicalQuantity
            constructor to create the corresponding Domain object.

            The current provider does not perform unit conversion.

            The numerical value and unit are supplied to the
            ChemicalQuantity constructor as recorded in the
            external chemical property representation.

            PROPERTY CONDITIONS

            The following expression:

            new PropertyConditions(property.Conditions ?? "")

            constructs a PropertyConditions object using the
            experimental condition information associated with
            the CatalogProperty object.

            Experimental conditions may contain information
            concerning temperature, pressure, solvent, or other
            circumstances associated with a measurement.

            For example:

            "Measured at 101.325 kPa"

            The null-coalescing operator supplies an empty string
            when property.Conditions is null.

            This prevents a null condition string from being
            passed directly to the PropertyConditions constructor.

            An empty string does not establish that the measurement
            was performed under standard conditions.

            It simply indicates that no condition description
            has been supplied through this operation.

            The provider does not independently interpret or
            normalize the supplied experimental condition information.

            PROPERTY SOURCE

            The following expression:

            new PropertySource(property.Provider, property.Reference)

            constructs a PropertySource object containing the
            source information associated with the recorded
            experimental chemical property.

            The Provider property identifies the information
            provider from which the property record originated.

            The Reference property identifies or describes the
            reference associated with the property information.

            Both values have already satisfied the preceding
            nonempty-string requirements.

            However, the current provider does not independently
            verify the authenticity or accessibility of the
            supplied reference.

            COLLECTION MATERIALIZATION

            The Where() and Select() operations produce LINQ
            sequences that are ordinarily evaluated through
            deferred execution.

            Deferred execution means that the filtering and
            transformation operations are performed when the
            resulting sequence is enumerated.

            The subsequent ToArray() operation enumerates the
            resulting sequence and stores the constructed
            ExperimentalKind objects inside an array.

            Consequently, the filtering and Domain object
            construction operations are completed before the
            GetProperties method returns its result.

            The resulting ExperimentalKind array is assigned
            to the variable named properties.

            If no CatalogProperty objects satisfy the specified
            requirements, the resulting array contains zero elements.

            The current implementation does not remove duplicate
            measurements or combine multiple measurements of
            the same experimental property.

            Therefore, if multiple sourced measurements associated
            with the same property type satisfy the filtering
            requirements, each measurement is independently
            converted into an ExperimentalKind object.
            */
            var properties = (record?.Properties ?? []).Where(property => query.RequestedKinds.Contains(property.Kind) && double.IsFinite(property.Value) && 
            !string.IsNullOrWhiteSpace(property.Unit) && !string.IsNullOrWhiteSpace(property.Provider) && !string.IsNullOrWhiteSpace(property.Reference)).Select(property 
            => new ExperimentalKind(property.Kind, new ChemicalQuantity(property.Value, property.Unit), new PropertyConditions(property.Conditions ?? ""), new PropertySource(property.Provider, property.Reference))).ToArray();

            /*
            PROPERTY RETRIEVAL RESULT CONSTRUCTION

            Constructs the PropertyRetrievalResult object associated
            with the completed chemical property retrieval operation.

            The constructor receives two arguments:

            (i) properties : Provides the array containing the retrieved ExperimentalKind objects.
            (ii) properties.Length == 0 ? ["The local catalog has no sourced measurements for this compound."] : [] : Provides an informational message collection when no experimental properties have been retrieved.

            The Length property associated with the properties
            array identifies the number of ExperimentalKind objects
            contained inside that array.

            The following conditional expression:

            properties.Length == 0

            determines whether the retrieval operation produced
            an empty experimental property collection.

            If the condition evaluates to true, a collection
            containing the following informational message
            is supplied to the PropertyRetrievalResult constructor:

            "The local catalog has no sourced measurements for this compound."

            If the condition evaluates to false, an empty
            informational message collection is supplied.

            The square-bracket expressions use the collection
            expression syntax introduced in C# 12.

            The compiler determines their corresponding collection
            types from the constructor parameter datatype.

            An empty experimental property collection can result
            from several different circumstances:

            (i) No locally available chemical record matches the identifier associated with the requested chemical entity.
            (ii) The matching chemical record does not contain any experimental property records.
            (iii) None of the available experimental property records correspond to the requested property types.
            (iv) All the requested experimental property records fail one or more of the data-validity requirements.
            (v) The supplied collection of requested property types is empty.

            The current implementation does not distinguish
            between these circumstances when constructing the
            informational message.

            Therefore, the message indicates that no qualifying
            experimental properties were returned by the current
            retrieval operation.

            It does not necessarily establish that the local
            catalog contains no experimental measurements
            associated with the chemical entity.

            The implementation also does not generate individual
            informational messages for requested property types
            that could not be retrieved.

            For example, if the calling component requests both
            boiling point and density but only a valid boiling
            point measurement is available, the result contains
            the boiling point measurement and an empty message
            collection.

            The constructed PropertyRetrievalResult object is
            returned to the calling component.
            */
            return new PropertyRetrievalResult(properties, properties.Length == 0 ? ["The local catalog has no sourced measurements for this compound."] : []);
        }
    }
}