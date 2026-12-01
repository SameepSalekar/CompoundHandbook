/*
Chemical Entity = (Internal ID) + (Display Name) + (Collection of Chemical Identifiers) + (Optional Source Reference)

A chemical entity represents the general idea of something that can be stored and identified 
inside the Compound Handbook.

Example:-
Id: "CaCO3"
Display Name: Calcium Carbonate
Identifiers:
Common Name     -> "Chalk"
Systematic Name -> "Calcium Carbonate"
SMILES          -> "[Ca+2].[O-]C([O-])=O"
InChI           -> "InChI=1S/CH2O3.Ca/c2-1(3)4;/h(H2,2,3,4);/q;+2/p-2"
InChiKey        -> "VTYYLEPIZMXCLO-UHFFFAOYSA-L"

The Compound Handbook may obtain information about chemical entities from different
external data sources, such as chemical databases.

Simply storing the identifying information of a chemical entity would not necessarily
provide information about where that particular chemical entity record was obtained from.

This is why the SourceReference property is also being included inside the ChemicalEntity
class.

The SourceReference property allows the Compound Handbook to associate a chemical entity
with a reference to the source from which its information was obtained.

For example, this reference could be a URL pointing to the corresponding chemical entity
record inside an external chemical database.

However, not every ChemicalEntity object will necessarily have an associated external
source reference.

Therefore, SourceReference is being represented using a nullable string.
*/

/*
The following ChemicalEntity class contains four properties to store:

(i)   Id              : Stores the internal ID of the chemical entity.
(ii)  DisplayName     : Stores the name of the chemical entity that will be displayed to the user.
(iii) Identifiers     : Stores a collection of ChemicalIdentifier objects associated with the chemical entity.
(iv)  SourceReference : Stores an optional reference to the source associated with the chemical entity.

The Id, DisplayName, and Identifiers properties are read-only properties because they
contain only a 'getter' accessor.

Therefore, the values or references stored inside these properties cannot be directly
reassigned from outside of the class after the object has been constructed.

The SourceReference property, however, contains both a 'get' accessor and an 'init' accessor.

This allows the SourceReference property to be initialized when the ChemicalEntity object
is being created, without allowing its value to be reassigned through ordinary property
assignment after the initialization has been completed.

One ChemicalEntity object can be associated with multiple ChemicalIdentifier objects.

ChemicalEntity is an abstract class, a class that can be used as a base class for other classes.

An object cannot be directly created from an abstract class.

Therefore, instead of directly creating a ChemicalEntity object, the different specific
classes can inherit from ChemicalEntity and receive the common properties and functionality
that are defined inside this class.

The following class also contains a constructor, which is a special class member that
initializes an object when it is created.

The constructor is using the 'protected' access modifier because it is intended to be
called by the constructors of classes that inherit from ChemicalEntity.

The 'protected' access modifier allows these derived classes to call the ChemicalEntity
constructor and initialize the common properties that every ChemicalEntity must contain.

The constructor receives the following three pieces of information:

(i)   Id
(ii)  DisplayName
(iii) Collection of ChemicalIdentifier objects

The SourceReference property is not initialized through this constructor.

Instead, it can be initialized separately using an object initializer when an object
of a concrete class that inherits from ChemicalEntity is being created.
*/

namespace CompoundHandbook.Domain
{
    public abstract class ChemicalEntity
    {
        // Read-only property that stores the internal 'Id' of the chemical entity.
        // The datatype here is string.
        public string Id { get; }

        // Read-only property that stores the 'DisplayName' of the chemical entity.
        // The datatype here is string.
        public string DisplayName { get; }

        /*
        Property that stores an optional reference to the source associated with
        this chemical entity.

        The datatype here is string?.

        The '?' following the string datatype indicates that this property is a
        nullable reference type.

        Therefore, the SourceReference property can contain either:

        (i)  A string containing a reference to the source associated with the chemical entity.
        (ii) null, indicating that no source reference has been supplied.

        The SourceReference property contains both a 'get' accessor and an 'init' accessor.

        The 'get' accessor allows the value of the property to be read from outside
        of the class.

        The 'init' accessor allows the value of the property to be assigned during
        the initialization of the object, but prevents the value from being reassigned
        through ordinary property assignment after the initialization has been completed.

        If no value is explicitly assigned to the SourceReference property during
        initialization, the property will contain null.
        */
        public string? SourceReference { get; init; }

        /* 
        Read-only property that stores the collection of ChemicalIdentifier objects 
        associated with the chemical entity.

        IReadOnlyCollection here is a .NET generic interface that represents a collection
        whose elements can be accessed but cannot be added or removed through this interface.

        The collection contains ChemicalIdentifier objects.

        However, IReadOnlyCollection does not necessarily mean that the underlying
        collection itself is immutable.

        If the underlying collection is mutable, its contents may still be modified
        through another reference that provides access to its modification operations.

        The 'getter' accessor prevents the reference stored inside the Identifiers
        property from being directly reassigned after the object has been constructed.
        */
        public IReadOnlyCollection<ChemicalIdentifier> Identifiers { get; }

        // The supplied arguments in the following constructor are assigned to their corresponding read-only properties.
        // This constructor is intended to be called by the constructors of classes that inherit from ChemicalEntity.
        protected ChemicalEntity(string id, string displayName, IReadOnlyCollection<ChemicalIdentifier> identifiers)
        {
            // Stores the supplied internal identifier in the Id property.
            Id = id;

            // Stores the supplied display name in the DisplayName property.
            DisplayName = displayName;

            // Stores the supplied collection of ChemicalIdentifier objects in the Identifiers property.
            Identifiers = identifiers;
        }
    }
}