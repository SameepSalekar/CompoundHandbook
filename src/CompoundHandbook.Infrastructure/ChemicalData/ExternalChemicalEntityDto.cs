/*
The Compound Handbook may obtain chemical information from external chemical
databases, chemical catalogs, locally stored datasets, and other chemical
information providers.

However, the representation of chemical information used by an external data
source may differ from the representation used internally by the Compound Handbook.

For example, an external chemical database may represent a chemical substance
using the following information:

(i) A unique identifier associated with the chemical substance inside the external database.
(ii) The name of the chemical substance.
(iii) The chemical formula associated with the substance.
(iv) A SMILES representation describing its molecular structure.
(v) An InChI representation describing its chemical identity.
(vi) A collection of atoms and chemical bonds describing its molecular connectivity.
(vii) A collection of experimentally determined or otherwise reported chemical properties.
(viii) References identifying the sources from which the chemical information was obtained.

The Compound Handbook requires a representation capable of receiving and
transporting this information before it is converted into the corresponding
objects belonging to the Domain layer.

This is why ExternalChemicalEntityDto is being created.

The ExternalChemicalEntityDto represents chemical information obtained from
an external source in a structured format that can subsequently be processed
by other components of the Compound Handbook.
*/

/*
DATA TRANSFER OBJECTS

DTO is an abbreviation for Data Transfer Object.

A Data Transfer Object is an object whose primary responsibility is to
transport information between different components, layers, or systems
of a software application.

Unlike a Domain object, which represents a particular concept belonging
to the problem domain of the application, a Data Transfer Object primarily
represents information that needs to be transferred or exchanged.

For example, the Molecule class belonging to the Domain layer represents
a molecular chemical entity and contains a MolecularGraph describing
its chemical connectivity.

An external chemical catalog, however, may represent the same molecular
structure using separate collections of atomic records and chemical
bond records.

ExternalChemicalEntityDto provides a representation capable of storing
such information before it is converted into the corresponding Domain
objects.

The following Data Transfer Objects are declared inside this file:

(i) ExternalChemicalEntityDto : Represents the chemical information associated with an externally sourced chemical entity.
(ii) CatalogAtom : Represents the information associated with an individual atom inside a chemical catalog.
(iii) CatalogBond : Represents the information associated with an individual chemical bond inside a chemical catalog.
(iv) CatalogProperty : Represents a reported chemical or physical property and its associated measurement and source information.

These objects primarily store information.

They do not independently perform chemical formula parsing, molecular
graph construction, chemical classification, unit conversion, or
chemical validation.

Those responsibilities must be performed by other components of the
Compound Handbook.
*/

/*
RECORDS IN C#

A record is a type provided by C# that is particularly useful for
representing objects whose primary purpose is to store information.

The records declared inside this file are reference types because
they are declared using the 'record' keyword rather than the
'record struct' keyword.

A positional record allows its primary data members to be declared
directly alongside the name of the record.

For example:

public record CatalogAtom(int Id, string Symbol, int FormalCharge);

The positional parameters allow the compiler to automatically generate
several members associated with the record.

These include:

(i) A constructor accepting the declared positional parameters.
(ii) Public properties corresponding to the declared positional parameters.
(iii) Value-based equality operations.
(iv) A GetHashCode() implementation consistent with the generated equality operations.
(v) A Deconstruct() method for extracting the positional property values.
(vi) A ToString() implementation that provides a textual representation of the record.

Unlike an ordinary class that uses reference-based equality by default,
records provide value-based equality by default.

For example, consider two CatalogAtom objects:

CatalogAtom atom1 = new CatalogAtom(1, "O", 0);
CatalogAtom atom2 = new CatalogAtom(1, "O", 0);

Although atom1 and atom2 refer to separately constructed objects,
the generated record equality operation considers them equal because
their corresponding property values are equal.

However, record equality does not automatically perform element-by-element
comparisons of arrays.

If a record contains array properties, the generated equality operations
normally compare those arrays according to their reference-based equality
behavior.

Furthermore, declaring an object as a record does not automatically
make the object or every object referenced by it immutable.

The 'init' accessor restricts when a property can be assigned, but
does not prevent the contents of a mutable object referenced by that
property from being modified.

This distinction is particularly important for the array properties
declared inside ExternalChemicalEntityDto.

The 'sealed' keyword prevents other classes or records from inheriting
from the corresponding record type.
*/

using CompoundHandbook.Domain;

namespace CompoundHandbook.Infrastructure.ChemicalData
{
    /*
    The following ExternalChemicalEntityDto record represents the chemical
    information associated with a chemical entity obtained from an external
    chemical information source.

    The record contains five positional parameters:

    (i) ExternalId : Represents the identifier associated with the chemical entity inside the external information source.
    (ii) Name : Represents the name associated with the chemical entity.
    (iii) FormulaText : Represents the chemical formula in its textual form.
    (iv) Smiles : Represents the SMILES notation associated with the chemical structure.
    (v) InChI : Represents the International Chemical Identifier associated with the chemical entity.


    EXTERNAL IDENTIFIER

    ExternalId represents an identifier used by an external chemical
    information provider to identify a particular chemical entity.

    For example, PubChem associates chemical compounds with identifiers
    referred to as Compound Identifiers, commonly abbreviated as CIDs.

    Some examples of PubChem Compound Identifiers are:

    Water: CID 962
    Ethanol: CID 702
    Benzene: CID 241

    An external identifier allows the Compound Handbook to retain the
    identity associated with a chemical entity inside its original
    information source.

    The external identifier is not necessarily identical to the internal
    identifier used by the Compound Handbook.

    Furthermore, an identifier that is unique within one external
    database is not necessarily unique across all chemical databases.

    ExternalId is represented using the string datatype rather than
    an integer because different chemical information providers may
    use numerical, alphabetical, or alphanumeric identifiers.


    CHEMICAL NAME

    Name represents the name associated with the chemical entity as
    supplied by the external information source.

    A chemical substance can be associated with multiple names.

    For example, the chemical substance represented by the molecular
    formula CH3COOH may be identified using:

    Common Name: Acetic Acid
    Systematic Name: Ethanoic Acid

    The Name property stores the name supplied to this particular
    Data Transfer Object.

    The record does not independently determine whether the supplied
    name is a common name, systematic name, or another type of
    chemical name.


    CHEMICAL FORMULA

    FormulaText represents the chemical formula associated with the
    chemical entity in its textual form.

    For example:

    Water: H2O
    Sodium Chloride: NaCl
    Calcium Hydroxide: Ca(OH)2
    Copper(II) Sulfate Pentahydrate: CuSO4·5H2O

    The chemical formula may describe the elemental composition of
    a molecule, the simplest ratio of elements inside an ionic solid,
    or another type of chemical composition.

    FormulaText is represented using the string datatype because
    the formula is being stored in its textual form rather than
    as a parsed ChemicalFormula object.

    The record does not independently determine the FormulaKind,
    elemental composition, or overall charge associated with the
    supplied formula.

    Those operations must be performed by the appropriate chemical
    formula processing components.


    SMILES

    SMILES is an abbreviation for Simplified Molecular Input Line
    Entry System.

    SMILES is a textual notation used to describe chemical structures
    through a sequence of characters representing atoms, chemical
    bonds, branching, ring closures, and other structural information.

    For example:

    Methane: C
    Ethanol: CCO
    Dimethyl Ether: COC
    Carbon Dioxide: O=C=O
    Benzene: c1ccccc1

    Unlike a molecular formula, SMILES can distinguish between
    certain molecules having identical elemental compositions
    but different molecular connectivity.

    For example, Ethanol and Dimethyl Ether both have the molecular
    formula C2H6O.

    However, their SMILES representations describe different
    arrangements of the carbon and oxygen atoms.

    Ethanol: CCO
    Dimethyl Ether: COC

    The Smiles property stores the supplied SMILES representation.

    It does not independently parse, validate, or canonicalize
    that representation.


    INCHI

    InChI is an abbreviation for International Chemical Identifier.

    InChI is a standardized textual representation developed to
    describe chemical substances using information derived from
    their chemical structures.

    An InChI representation can contain different layers of
    chemical information.

    Depending upon the chemical substance and the representation
    being generated, these layers may describe:

    (i) The chemical formula associated with the substance.
    (ii) The connectivity between the individual atoms.
    (iii) The hydrogen atoms associated with the molecular structure.
    (iv) The charge and protonation information associated with the substance.
    (v) The stereochemical configuration associated with the molecular structure.
    (vi) The isotopic composition associated with the substance.

    For example, the Standard InChI associated with Water is:

    InChI=1S/H2O/h1H2

    The Standard InChI associated with Ethanol is:

    InChI=1S/C2H6O/c1-2-3/h3H,2H2,1H3

    The InChI property stores the textual identifier supplied by
    the external chemical information source.

    The record does not independently generate or validate the
    supplied InChI representation.


    The five positional parameters are declared using the
    non-nullable string datatype.

    This indicates that the intended representation requires
    non-null string values for these properties.

    However, non-nullable reference-type annotations primarily
    provide compile-time nullability analysis.

    They do not independently guarantee that the supplied strings
    are non-null, nonempty, or chemically valid at runtime.

    In particular, certain chemical entities may not have an
    applicable molecular SMILES or InChI representation.

    The current record does not specify how unavailable or
    inapplicable identifier information must be represented.
    */
    public sealed record ExternalChemicalEntityDto(string ExternalId, string Name, string FormulaText, string Smiles, string InChI)
    {
        /*
        Represents the type of chemical entity described by the
        ExternalChemicalEntityDto object.

        The datatype associated with this property is CatalogEntityKind.

        CatalogEntityKind is an enumeration belonging to the Domain
        layer that represents different categories of chemical
        entities supported by the chemical catalog.

        The enumeration contains the following named values:

        (i) Molecule
        (ii) IonicSolid
        (iii) NetworkCovalentSolid
        (iv) Metal
        (v) Polymer
        (vi) Protein

        This distinction is important because not every chemical
        substance can be appropriately represented as an individual
        molecule.

        For example:

        Water can be represented as a Molecule.

        Sodium Chloride can be represented as an IonicSolid.

        Diamond can be represented as a NetworkCovalentSolid.

        Copper can be represented as a Metal.

        Polyethylene can be represented as a Polymer.

        Hemoglobin can be represented as a Protein.

        The EntityKind property provides information that can be
        used by another component when determining which type of
        Domain object should be constructed from the supplied
        catalog information.

        The property itself does not perform that conversion.

        The 'get' accessor allows the assigned enumeration value
        to be retrieved.

        The 'init' accessor allows the property to be assigned
        during object initialization but prevents ordinary
        reassignment after initialization has been completed.

        Since no explicit default value is assigned to this
        property, its initial value is the enumeration value
        associated with the underlying numerical value of zero.

        In the current CatalogEntityKind enumeration, that
        value corresponds to Molecule.

        Therefore, an ExternalChemicalEntityDto constructed
        without explicitly assigning EntityKind will initially
        have Molecule as its entity kind.

        This default value does not mean that the chemical
        substance has been independently identified as a molecule.
        */
        public CatalogEntityKind EntityKind { get; init; }

        /*
        Represents an optional reference identifying the source
        associated with the chemical entity record.

        Chemical information may be obtained from different
        chemical databases, scientific publications, chemical
        catalogs, or other information providers.

        Retaining source information is important because it
        allows the origin of the chemical information to be
        identified and potentially verified.

        SourceReference may contain information such as:

        (i) A URL identifying the original chemical database record.
        (ii) A reference identifying a scientific publication.
        (iii) A reference identifying a chemical catalog entry.
        (iv) Another textual identifier associated with the original information source.

        The datatype associated with this property is string?.

        The '?' indicates that the property is a nullable
        reference type.

        Therefore, SourceReference can contain either a string
        representing the source reference or null when that
        information has not been supplied.

        Unlike ExternalId, which identifies the chemical entity
        within an external information source, SourceReference
        provides information concerning the origin of the
        chemical entity record.

        The SourceReference property applies to the chemical
        entity record as a whole.

        Individual chemical properties may have their own
        sources, which are represented separately through the
        Provider and Reference properties of CatalogProperty.

        The 'init' accessor allows the source reference to be
        assigned during object initialization.
        */
        public string? SourceReference { get; init; }

        /*
        Represents the collection of atomic records associated
        with the chemical entity.

        The datatype associated with this property is CatalogAtom[].

        Each CatalogAtom object contains the information required
        to describe an individual atom inside the chemical catalog.

        That information consists of:

        (i) The internal identifier associated with the atom inside the catalog representation.
        (ii) The chemical element symbol associated with the atom.
        (iii) The formal charge associated with the atom.

        For example, a catalog representation of Water may contain
        the following atomic records:

        CatalogAtom(1, "O", 0)
        CatalogAtom(2, "H", 0)
        CatalogAtom(3, "H", 0)

        These records indicate that the represented molecular
        structure contains one oxygen atom and two hydrogen atoms.

        However, the atomic records alone do not specify how
        those atoms are chemically connected.

        The connectivity information is represented separately
        through the Bonds property.

        The following collection expression:

        []

        initializes the property with an empty CatalogAtom array.

        This provides an empty collection when explicit atomic
        information has not been supplied.

        An empty array does not necessarily indicate that the
        chemical entity contains no atoms.

        It may instead indicate that an explicit atomic
        representation is unavailable or has not been provided.

        The 'init' accessor prevents ordinary reassignment of
        the array reference after object initialization.

        However, arrays are mutable reference types in C#.

        Therefore, individual elements contained inside the
        array can still be replaced after initialization.

        The property does not guarantee that the atomic records
        have unique IDs, valid chemical element symbols, or
        chemically appropriate formal charges.
        */
        public CatalogAtom[] Atoms { get; init; } = [];

        /*
        Represents the collection of chemical bond records
        associated with the chemical entity.

        The datatype associated with this property is CatalogBond[].

        Each CatalogBond object describes a chemical connection
        between two atoms belonging to the catalog representation.

        The information associated with each CatalogBond consists of:

        (i) The identifier associated with the chemical bond.
        (ii) The identifier associated with the first atom connected by the chemical bond.
        (iii) The identifier associated with the second atom connected by the chemical bond.
        (iv) The BondOrder associated with the chemical bond.

        For example, consider the following atomic records
        representing Water:

        CatalogAtom(1, "O", 0)
        CatalogAtom(2, "H", 0)
        CatalogAtom(3, "H", 0)

        The corresponding chemical connectivity can be represented
        using the following chemical bond records:

        CatalogBond(1, 1, 2, BondOrder.Single)
        CatalogBond(2, 1, 3, BondOrder.Single)

        The first chemical bond connects the oxygen atom having
        an ID of 1 to the hydrogen atom having an ID of 2.

        The second chemical bond connects the oxygen atom having
        an ID of 1 to the hydrogen atom having an ID of 3.

        Together, the Atoms and Bonds collections provide the
        atomic and connectivity information that can be used
        by another component to construct a MolecularGraph.

        The ExternalChemicalEntityDto itself does not construct
        that MolecularGraph.

        The property is initialized using an empty CatalogBond
        array when explicit chemical connectivity information
        has not been supplied.

        The record does not independently verify that the atom
        IDs referenced by each chemical bond correspond to
        atomic records contained inside the Atoms collection.

        It also does not independently validate bond uniqueness,
        bond orders, atomic valencies, or molecular connectivity.
        */
        public CatalogBond[] Bonds { get; init; } = [];

        /*
        Represents the collection of reported chemical and
        physical properties associated with the chemical entity.

        The datatype associated with this property is CatalogProperty[].

        Chemical substances can be associated with different
        experimentally determined, calculated, or otherwise
        reported numerical properties.

        Examples of such properties include:

        (i) Melting Point
        (ii) Boiling Point
        (iii) Density
        (iv) Solubility
        (v) Vapor Pressure
        (vi) Enthalpy of Formation

        A numerical property value alone is generally insufficient
        to completely describe a chemical or physical property.

        The interpretation of that numerical value may depend
        upon its associated unit, measurement conditions,
        information provider, and original reference.

        Each CatalogProperty object therefore contains the
        following categories of information:

        (i) The type of chemical or physical property being represented.
        (ii) The numerical value associated with that property.
        (iii) The unit associated with the numerical value.
        (iv) The conditions associated with the reported property value.
        (v) The provider from which the property information was obtained.
        (vi) The reference associated with the property information.

        For example, the boiling point of Water may be reported
        as approximately 100 degrees Celsius at a pressure
        of 1 atmosphere.

        However, the boiling point of Water changes when the
        surrounding pressure changes.

        Therefore, retaining the conditions associated with
        the reported boiling point is important when interpreting
        or comparing the property information.

        The property is initialized using an empty CatalogProperty
        array when no chemical property information has been
        supplied.

        Multiple CatalogProperty objects may represent the same
        type of chemical property under different conditions
        or according to different information providers.

        The current record does not independently reconcile
        conflicting property values, normalize measurement
        units, or verify the reliability of the supplied
        information.
        */
        public CatalogProperty[] Properties { get; init; } = [];
    }

    /*
    The following CatalogAtom record represents an individual
    atomic record belonging to the catalog representation of
    a chemical entity.

    A molecular structure consists of atoms connected through
    chemical bonds.

    To represent the connectivity associated with a molecular
    structure, each individual atom must be distinguishable
    from the other atoms belonging to that structure.

    Furthermore, the chemical element and formal charge
    associated with each atom must be represented.

    This is why the CatalogAtom record is being created.

    The record contains three positional parameters:

    (i) Id : Represents the identifier associated with the individual atom inside the catalog representation.
    (ii) Symbol : Represents the chemical element symbol associated with the atom.
    (iii) FormalCharge : Represents the integer formal charge associated with the atom.


    ATOM IDENTIFIER

    The Id parameter is represented using the int datatype.

    The purpose of this identifier is to distinguish one atom
    from another atom inside the same catalog representation.

    For example, a molecule of Water contains two hydrogen atoms.

    Both hydrogen atoms have the same chemical element symbol,
    but they must have distinguishable identifiers so that
    their individual chemical bonds can be represented.

    CatalogAtom(1, "O", 0)
    CatalogAtom(2, "H", 0)
    CatalogAtom(3, "H", 0)

    The two hydrogen atoms are distinguished using the
    identifiers 2 and 3.

    The atom identifier must not be confused with the atomic
    number associated with a chemical element.

    The atomic number represents the number of protons
    contained inside the nucleus of an atom.

    The Id parameter instead represents the identity of an
    individual atomic record inside the catalog representation.

    The record does not independently enforce uniqueness
    among the IDs associated with different CatalogAtom objects.


    CHEMICAL ELEMENT SYMBOL

    The Symbol parameter is represented using the string datatype.

    A chemical element symbol is a standardized textual
    abbreviation used to represent a particular chemical element.

    For example:

    Hydrogen: H
    Carbon: C
    Nitrogen: N
    Oxygen: O
    Sodium: Na
    Chlorine: Cl

    Unlike the Atom class belonging to the Domain layer,
    CatalogAtom does not directly contain an Element object.

    Instead, it stores the chemical element symbol in its
    textual form.

    This symbol can subsequently be used by another component
    to retrieve the corresponding Element object from the
    element repository.

    The CatalogAtom record does not independently perform
    that lookup operation.

    It also does not validate whether the supplied symbol
    corresponds to a recognized chemical element.


    FORMAL CHARGE

    Formal charge is a bookkeeping quantity used in Lewis
    structural representations to describe the assignment
    of valence electrons to individual atoms.

    Formal charge is calculated by assuming that the electrons
    associated with a covalent bond are shared equally between
    the bonded atoms.

    The formal charge associated with an atom can be calculated
    using the following expression:

    Formal Charge = Valence Electrons - Nonbonding Electrons - (Bonding Electrons / 2)

    For example, consider the nitrogen atom contained inside
    the Ammonium ion, NH4+.

    Nitrogen has five valence electrons.

    In the conventional Lewis structure of the Ammonium ion,
    the nitrogen atom has four single covalent bonds and
    no nonbonding electrons.

    Therefore:

    Valence Electrons = 5

    Nonbonding Electrons = 0

    Bonding Electrons = 8

    Formal Charge = 5 - 0 - (8 / 2)

    Formal Charge = +1

    A catalog representation of this nitrogen atom may
    therefore be constructed as follows:

    CatalogAtom(1, "N", 1)

    The FormalCharge parameter is represented using the int
    datatype because formal charges in conventional Lewis
    structures are expressed using signed integer values.

    For example:

    FormalCharge = 0 represents an atom having zero formal charge.

    FormalCharge = 1 represents an atom having a formal charge of +1.

    FormalCharge = -1 represents an atom having a formal charge of -1.

    Formal charge must not be confused with oxidation state,
    partial atomic charge, or the overall charge associated
    with the complete chemical entity.

    The CatalogAtom record stores the supplied formal charge.

    It does not independently calculate the formal charge
    from the chemical bonds or valence electrons associated
    with the atom.
    */
    public sealed record CatalogAtom(int Id, string Symbol, int FormalCharge);

    /*
    The following CatalogBond record represents an individual
    chemical bond belonging to the catalog representation
    of a chemical entity.

    A chemical bond represents an interaction connecting
    atoms within a chemical structure.

    When a molecular structure is represented mathematically
    using a graph, atoms correspond to vertices and chemical
    bonds correspond to edges connecting those vertices.

    A CatalogBond object therefore needs to identify the
    two atoms connected by the chemical bond and the bond
    order associated with that connection.

    The record contains four positional parameters:

    (i) Id : Represents the identifier associated with the chemical bond inside the catalog representation.
    (ii) Atom1Id : Represents the identifier associated with the first atom connected by the chemical bond.
    (iii) Atom2Id : Represents the identifier associated with the second atom connected by the chemical bond.
    (iv) Order : Represents the BondOrder associated with the chemical bond.


    BOND IDENTIFIER

    The Id parameter is represented using the int datatype.

    The bond identifier allows an individual chemical bond
    record to be distinguished from other chemical bond
    records belonging to the same catalog representation.

    The bond identifier is independent of the identifiers
    associated with the atoms connected by that bond.

    The record does not independently enforce uniqueness
    among the IDs associated with different CatalogBond objects.


    ATOM IDENTIFIERS

    Atom1Id and Atom2Id are represented using the int datatype.

    These parameters identify the two atomic records
    connected by the chemical bond.

    For example, consider the following atomic records:

    CatalogAtom(1, "C", 0)
    CatalogAtom(2, "O", 0)

    A chemical bond connecting these two atoms may be
    represented as follows:

    CatalogBond(1, 1, 2, BondOrder.Double)

    In this example:

    Bond ID = 1

    First Atom ID = 1

    Second Atom ID = 2

    Bond Order = Double

    The chemical bond therefore represents a double bond
    connecting the carbon atom to the oxygen atom.

    The two atom IDs are intended to correspond to the
    Id properties associated with CatalogAtom objects.

    However, the CatalogBond record does not independently
    verify whether the referenced atomic records exist.

    Molecular connectivity is generally treated as an
    undirected relationship inside the molecular graph.

    Therefore, a chemical bond connecting atom 1 to atom 2
    describes the same connectivity as a chemical bond
    connecting atom 2 to atom 1.

    However, the automatically generated record equality
    operation does not treat Atom1Id and Atom2Id as
    interchangeable.

    Consequently, two CatalogBond records with reversed
    endpoint IDs are not necessarily considered equal,
    even when they describe the same chemical connectivity.


    BOND ORDER

    The Order parameter is represented using the BondOrder
    enumeration belonging to the Domain layer.

    Bond order provides information concerning the nature
    of the chemical connection between two atoms.

    In conventional localized covalent bonding representations:

    (i) A single bond corresponds to one shared electron pair.
    (ii) A double bond corresponds to two shared electron pairs.
    (iii) A triple bond corresponds to three shared electron pairs.

    For example:

    Ethane contains a carbon-carbon single bond.

    Ethene contains a carbon-carbon double bond.

    Ethyne contains a carbon-carbon triple bond.

    Aromatic molecular systems may also contain chemical
    bonds represented using BondOrder.Aromatic.

    This representation describes aromatic connectivity
    without requiring each aromatic bond to be represented
    as a permanently localized single or double bond.

    The Order parameter stores the supplied bond-order value.

    The CatalogBond record does not independently determine
    the bond order from the chemical elements, formal charges,
    or electronic structure associated with the connected atoms.

    It also does not independently validate whether the
    supplied bond order is chemically appropriate for
    the corresponding atomic arrangement.
    */
    public sealed record CatalogBond(int Id, int Atom1Id, int Atom2Id, BondOrder Order);

    /*
    The following CatalogProperty record represents a reported
    numerical chemical or physical property associated with
    a chemical entity.

    Chemical properties and physical properties are commonly
    obtained from experimental measurements, scientific
    publications, chemical databases, and computational
    investigations.

    However, the numerical value associated with a property
    cannot always be meaningfully interpreted without additional
    information concerning its unit, measurement conditions,
    and original source.

    For example, consider the following numerical value:

    Value = 100

    This value alone does not indicate which chemical or
    physical property is being represented.

    It could represent a temperature, pressure, density,
    concentration, or another numerical quantity.

    Even if the value represents a temperature, its
    interpretation depends upon the associated temperature
    unit.

    A temperature of 100 degrees Celsius is different from
    a temperature of 100 degrees Fahrenheit.

    Furthermore, if the temperature represents a boiling
    point, the surrounding pressure may also be necessary
    to interpret the reported value.

    This is why the CatalogProperty record is being created.

    The record contains six positional parameters:

    (i) Kind : Represents the type of chemical or physical property being described.
    (ii) Value : Represents the numerical value associated with the reported property.
    (iii) Unit : Represents the measurement unit associated with the numerical value.
    (iv) Conditions : Represents the conditions associated with the reported property value.
    (v) Provider : Represents the information provider from which the property information was obtained.
    (vi) Reference : Represents the reference associated with the reported property information.


    EXPERIMENTAL PROPERTY KIND

    The Kind parameter is represented using the
    ExperimentalPropertyKind enumeration belonging to
    the Domain layer.

    The purpose of this enumeration is to distinguish
    between different types of chemical and physical
    properties.

    For example, melting point and boiling point are
    both properties commonly expressed using temperature
    units.

    However, they describe different physical processes.

    The melting point describes the temperature associated
    with the transition between solid and liquid phases
    under specified conditions.

    The boiling point describes the temperature at which
    the vapor pressure of a liquid equals the surrounding
    pressure.

    The Kind parameter therefore identifies the meaning
    associated with the reported numerical value.

    Although the datatype is named ExperimentalPropertyKind,
    the enumeration value alone does not establish whether
    the supplied property value was experimentally measured,
    computationally predicted, or obtained through another
    method.


    NUMERICAL VALUE

    The Value parameter is represented using the double
    datatype.

    The double datatype represents a double-precision
    floating-point numerical value in C#.

    It allows the CatalogProperty record to represent
    numerical quantities containing fractional components.

    For example:

    100.0
    78.37
    0.997
    -285.83

    Negative values may be appropriate for certain chemical
    properties, such as temperatures expressed using the
    Celsius scale or particular thermodynamic quantities.

    However, negative values may be physically inappropriate
    for other properties.

    The validity of a numerical value therefore depends
    upon the type of property and its associated unit.

    The double datatype also supports special floating-point
    values such as NaN and positive or negative infinity.

    The CatalogProperty record does not independently
    determine whether the supplied numerical value is
    finite or physically appropriate.

    Furthermore, double-precision floating-point representation
    does not guarantee exact representation of every decimal
    numerical value.

    The record does not separately represent measurement
    uncertainty or the number of significant figures
    associated with the original reported value.


    MEASUREMENT UNIT

    The Unit parameter is represented using the string datatype.

    A measurement unit provides the reference scale associated
    with a numerical physical quantity.

    For example:

    Temperature: °C, K, °F

    Pressure: Pa, kPa, atm

    Density: g/cm3, kg/m3

    Molar Enthalpy: kJ/mol, J/mol

    The numerical value and its associated unit together
    describe a measured or reported quantity.

    For example:

    Value = 100

    Unit = °C

    The resulting quantity represents a temperature of
    100 degrees Celsius.

    However, the Unit parameter is stored as ordinary
    text rather than as a structured unit representation.

    The CatalogProperty record does not independently
    validate the unit, determine its physical dimensions,
    or convert the numerical value into another unit.


    PROPERTY CONDITIONS

    The Conditions parameter is represented using the
    string datatype.

    Chemical and physical properties can depend upon
    the conditions under which they are measured or reported.

    Some examples of relevant conditions include:

    (i) Temperature
    (ii) Pressure
    (iii) Solvent
    (iv) Concentration
    (v) pH
    (vi) Physical phase

    For example, the density of liquid Water depends
    upon its temperature.

    The boiling point of Water depends upon the
    surrounding pressure.

    The solubility of a chemical substance may depend
    upon the solvent and temperature associated with
    the measurement.

    The Conditions parameter allows this contextual
    information to be retained in textual form.

    For example:

    Conditions = "At 1 atm"

    Conditions = "At 25 °C"

    Conditions = "In water at 20 °C"

    Unlike a structured PropertyConditions object, this
    parameter stores the supplied conditions as ordinary
    text.

    The record does not independently extract numerical
    temperatures, pressures, or other quantities from
    the supplied condition string.


    INFORMATION PROVIDER

    The Provider parameter is represented using the
    string datatype.

    It identifies the information provider from which
    the chemical property information was obtained.

    Examples of chemical information providers include:

    (i) PubChem
    (ii) NIST Chemistry WebBook
    (iii) Scientific publications
    (iv) Chemical reference handbooks
    (v) External chemical catalogs

    Retaining the provider information allows chemical
    property values obtained from different information
    sources to be distinguished.

    The provider is not necessarily the organization
    that originally performed the experimental measurement.

    For example, a chemical database may reproduce
    an experimentally measured property obtained from
    a previously published scientific investigation.


    PROPERTY REFERENCE

    The Reference parameter is represented using the
    string datatype.

    It stores reference information associated with
    the reported chemical or physical property.

    For example, the reference may contain:

    (i) A URL identifying the original chemical database entry.
    (ii) A Digital Object Identifier associated with a scientific publication.
    (iii) A bibliographic reference associated with a chemical reference handbook.
    (iv) A textual identifier associated with an experimental dataset.

    While Provider identifies the information provider,
    Reference can identify a more specific source
    associated with the reported property value.

    This distinction allows multiple property values
    obtained from the same provider to retain their
    individual reference information.

    The record does not independently verify the
    existence, accuracy, or reliability of the
    supplied reference.


    The CatalogProperty record therefore represents
    a reported chemical property using the following
    collection of information:

    CatalogProperty = Kind + Value + Unit + Conditions + Provider + Reference

    This representation allows the numerical property
    value to be transported together with the contextual
    and source information required for its interpretation.

    Another component of the Compound Handbook can
    subsequently process this information and convert
    it into the appropriate Domain representation.
    */
    public sealed record CatalogProperty(ExperimentalPropertyKind Kind, double Value, string Unit, string Conditions, string Provider, string Reference);
}