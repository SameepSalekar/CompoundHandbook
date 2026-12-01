/*
The Compound Handbook requires a mechanism through which chemical entities
obtained from persisted chemical information sources can be retrieved.

However, the representation of chemical information used by the persistence
layer may differ from the representation used internally by the Domain layer.

The ExternalChemicalEntityDto record represents chemical information obtained
from an external chemical database or chemical catalog.

Other components of the Compound Handbook, however, operate primarily upon
ChemicalEntity objects belonging to the Domain layer.

Therefore, the Compound Handbook requires a component capable of searching
the available chemical records and converting the matching records into
their corresponding Domain representations.

This is why the DatabaseChemicalEntityRepository class is being created.

DatabaseChemicalEntityRepository provides the Compound Handbook with a
concrete implementation of the IChemicalEntityRepository interface.

The repository works with ExternalChemicalEntityDto objects rather than
allowing persistence-specific records to flow directly into the Domain layer.

When a chemical entity is requested, the repository searches the available
records and uses IChemicalEntityMapper to convert the matching records
into ChemicalEntity objects.

The current implementation receives a collection of previously obtained
chemical records.

Although the class is named DatabaseChemicalEntityRepository, it does not
directly establish a database connection, execute SQL queries, or retrieve
records from a database management system.

The loading of persisted chemical information must be performed before
the supplied collection of records is passed to this repository.
*/

/*
REPOSITORY DESIGN PATTERN

The Repository Design Pattern provides an abstraction through which other
components of an application can retrieve objects belonging to its Domain
layer without needing to know how the underlying information is stored.

For example, a component of the Compound Handbook may need to retrieve
a chemical entity using its chemical name.

That component should not necessarily need to know whether the chemical
information was originally obtained from:

(i) A relational database.
(ii) A locally stored JSON file.
(iii) An external chemical information provider.
(iv) An in-memory chemical catalog.

The IChemicalEntityRepository interface defines the retrieval operations
that an implementation of a chemical entity repository must provide.

DatabaseChemicalEntityRepository provides a particular implementation
of those operations using a supplied collection of ExternalChemicalEntityDto
objects.

The current implementation provides the following retrieval capabilities:

(i) Retrieving a chemical entity using its external identifier.
(ii) Retrieving chemical entities using a specified type of chemical identifier.
(iii) Retrieving chemical entities using their elemental composition and overall charge.

Chemical entity searches may return multiple results because certain
chemical identifiers do not necessarily identify a single chemical entity.

For example, Ethanol and Dimethyl Ether both have the molecular formula
C2H6O despite having different molecular connectivity.

Ethanol: CH3CH2OH
Dimethyl Ether: CH3OCH3

A repository searching for chemical entities using the molecular formula
C2H6O should therefore be capable of returning multiple matching entities.

The repository does not independently determine which matching entity
the user intended to retrieve.
*/

/*
CHEMICAL FORMULA INDEXING

A chemical formula provides information concerning the elemental
composition associated with a chemical substance.

However, equivalent elemental compositions can sometimes be represented
using different textual arrangements.

For example:

C2H6O
H6C2O
OC2H6
CH3CH2OH

Although these textual representations differ, each describes the
following elemental composition:

Carbon: 2
Hydrogen: 6
Oxygen: 1

A direct comparison between the original strings would not necessarily
recognize that these representations contain equivalent elemental counts.

Therefore, DatabaseChemicalEntityRepository constructs a formula index
using the parsed elemental composition and overall charge associated
with each chemical formula.

An index is a data structure that organizes information according to
a particular search key so that matching information can be retrieved
without repeatedly examining every available record.

The formula index implemented inside this repository uses a dictionary.

Each dictionary key represents a particular elemental composition and
overall charge.

Each dictionary value represents a collection of external chemical
entity records having that composition and charge.

The elemental composition is represented using the atomic numbers
associated with the chemical elements rather than the original
ordering of their textual symbols.

For example, consider the molecular formula C2H6O.

Hydrogen has an atomic number of 1.
Carbon has an atomic number of 6.
Oxygen has an atomic number of 8.

After arranging the elements according to increasing atomic number,
the composition can be represented as:

1:6,6:2,8:1

The first number in each pair represents the atomic number associated
with the chemical element.

The second number represents the number of atoms associated with
that chemical element.

The overall charge is included before the elemental composition.

Since Ethanol and Dimethyl Ether are neutral molecules, their
corresponding formula key is:

0|1:6,6:2,8:1

Both chemical entities can therefore be associated with the same
dictionary key despite having different molecular structures.

Including the overall charge is important because chemical species
having identical elemental compositions may have different charges.

For example:

Neutral Sodium Atom: 0|11:1
Sodium Ion: 1|11:1

Although both species contain one sodium atom, their overall charges
are different.

Consequently, they are associated with different formula keys.

The formula index distinguishes chemical entities according to their
elemental counts and overall charge.

It does not distinguish chemical entities according to their molecular
connectivity, stereochemistry, isotopic composition, or physical phase.

It also does not include the FormulaKind associated with the
ChemicalFormula object.

Furthermore, the current implementation compares the actual elemental
counts rather than reducing them to their simplest whole-number ratio.

For example:

CH2O and C6H12O6 have the same empirical elemental ratio.

However, they produce different formula keys because their actual
elemental counts are different.
*/

/*
CHEMICAL DATA CONSISTENCY VALIDATION

An external chemical entity record may contain multiple representations
of the same chemical substance.

For example, a record representing Ethanol may contain:

Chemical Formula: C2H6O
SMILES: CCO
InChI: InChI=1S/C2H6O/c1-2-3/h3H,2H2,1H3

The record may also contain explicit atomic and chemical bond records
describing the molecular connectivity associated with Ethanol.

Ideally, these different representations should describe the same
chemical substance.

However, an external chemical catalog may contain incomplete,
inconsistent, or incorrectly entered chemical information.

For example, consider a chemical record having the following
textual molecular formula:

C2H6O

Suppose the explicit molecular graph associated with that record
instead contains:

Carbon: 2
Hydrogen: 4
Oxygen: 1

The molecular formula generated from that graph would be C2H4O
rather than C2H6O.

Such a discrepancy indicates that the supplied textual formula
and molecular graph do not describe the same elemental composition.

DatabaseChemicalEntityRepository performs a consistency check during
its construction to identify certain discrepancies of this kind.

The validation process performs the following operations:

(i) Parses the textual chemical formula supplied by the external chemical catalog.
(ii) Constructs a composition-based formula key from the parsed chemical formula.
(iii) Converts the external chemical entity record into its corresponding Domain representation.
(iv) Generates a molecular formula from the molecular graph when the mapped entity is a Molecule containing at least one atom.
(v) Constructs a formula key from the generated molecular formula.
(vi) Compares the two formula keys to determine whether their elemental compositions and overall charges agree.

If the formula cannot be parsed, or if the molecular graph and
the parsed formula produce different formula keys, the repository
throws an InvalidDataException.

However, agreement between the two formula keys does not establish
that every structural representation associated with the chemical
entity is correct.

For example, Ethanol and Dimethyl Ether have identical elemental
compositions and overall charges.

A molecular graph representing Dimethyl Ether could therefore
produce the same formula key as a textual formula associated
with Ethanol.

The implemented validation establishes consistency of elemental
composition and overall charge rather than complete chemical identity.

The SMILES and InChI representations are not independently parsed
or compared during this validation process.
*/

/*
DEPENDENCY INJECTION

The DatabaseChemicalEntityRepository receives the information and
dependencies required to perform its operations through its constructor.

This approach is referred to as constructor-based dependency injection.

The repository receives the following dependencies and input data:

(i) IReadOnlyCollection<ExternalChemicalEntityDto> : Provides the collection of external chemical entity records.
(ii) IChemicalEntityMapper : Provides the operation required to convert external chemical entity records into Domain objects.
(iii) ChemicalFormulaParser : Provides the operation required to parse textual chemical formulas.
(iv) IMolecularFormulaGenerator : Provides the operation required to generate chemical formulas from molecular graphs.

The repository does not independently construct these dependencies.

Instead, the required objects are supplied by the component responsible
for constructing the DatabaseChemicalEntityRepository.

This separates the repository's retrieval responsibilities from the
implementation details associated with chemical entity mapping,
chemical formula parsing, and molecular formula generation.

The repository depends upon interfaces for chemical entity mapping
and molecular formula generation.

However, it depends directly upon the concrete ChemicalFormulaParser
class for chemical formula parsing.
*/

/*
LINQ AND COLLECTION-BASED SEARCHING

LINQ is an abbreviation for Language Integrated Query.

LINQ provides operations that allow collections of information to
be searched, filtered, transformed, and organized.

The current repository implementation uses LINQ operations such as:

(i) FirstOrDefault() : Retrieves the first element satisfying a specified condition or returns the default value when no matching element exists.
(ii) Where() : Filters a collection according to a specified condition.
(iii) Select() : Transforms each element of a collection into another representation.
(iv) OrderBy() : Arranges elements according to a specified ordering criterion.
(v) ToList() : Evaluates a sequence and stores its resulting elements inside a List.
(vi) ToArray() : Evaluates a sequence and stores its resulting elements inside an array.

The repository uses these operations to search the supplied external
chemical records and convert matching records into ChemicalEntity
objects.

Unlike the formula-based search, which uses a dictionary index,
the identifier-based searches examine the supplied collection
of records directly.
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CompoundHandbook.DataContracts;
using CompoundHandbook.Domain;

namespace CompoundHandbook.Infrastructure.ChemicalData
{
    /*
    The following DatabaseChemicalEntityRepository class implements
    the IChemicalEntityRepository interface.

    IChemicalEntityRepository defines the contract associated with
    components responsible for retrieving chemical entities.

    DatabaseChemicalEntityRepository provides a particular implementation
    of that contract using a collection of externally represented
    chemical entity records.

    The 'public' access modifier allows the class to be accessed
    by other components of the Compound Handbook.

    The 'sealed' keyword prevents other classes from inheriting
    from DatabaseChemicalEntityRepository.
    */
    public sealed class DatabaseChemicalEntityRepository : IChemicalEntityRepository
    {
        /*
        Stores the collection of external chemical entity records
        supplied to the repository.

        The datatype associated with this field is:

        IReadOnlyCollection<ExternalChemicalEntityDto>

        Each element contained inside the collection represents
        the external representation of an individual chemical entity.

        The repository retains these records as DTOs rather than
        permanently storing their mapped Domain representations.

        Although records are mapped into Domain objects during
        constructor-based consistency validation, those generated
        Domain objects are not retained by this repository.

        When a matching chemical entity is subsequently requested,
        the corresponding DTO is mapped into a Domain object again.

        IReadOnlyCollection provides access to the elements contained
        inside the collection and the number of elements associated
        with that collection.

        It does not expose operations for adding or removing elements.

        However, IReadOnlyCollection does not independently guarantee
        that the underlying collection is immutable.

        If the original collection is mutable and another component
        retains access to it, that component may still be capable
        of modifying its contents.

        The 'private' access modifier restricts direct access to
        this field to the DatabaseChemicalEntityRepository class.

        The 'readonly' keyword allows the field reference to be
        assigned during initialization or inside the constructor.

        It prevents the field reference from being reassigned
        through ordinary operations after construction.
        */
        private readonly IReadOnlyCollection<ExternalChemicalEntityDto> records;

        /*
        Stores the chemical entity mapper supplied to the repository.

        The datatype associated with this field is IChemicalEntityMapper.

        The mapper provides the operation required to convert an
        ExternalChemicalEntityDto object into its corresponding
        ChemicalEntity representation.

        The repository uses the mapper during two different operations:

        (i) During repository construction, when validating the consistency of molecular graphs and textual chemical formulas.
        (ii) During chemical entity retrieval, when converting matching external records into Domain objects.

        By depending upon IChemicalEntityMapper, the repository
        does not need to contain the implementation details
        associated with constructing Molecule, IonicSolid,
        NetworkCovalentSolid, Metal, or Polymer objects.

        Those responsibilities belong to the supplied chemical
        entity mapper implementation.

        The 'readonly' keyword prevents the mapper reference
        from being reassigned after repository construction.
        */
        private readonly IChemicalEntityMapper chemicalEntityMapper;

        /*
        Stores the composition-based index associated with the
        chemical formulas supplied by the external chemical catalog.

        The datatype associated with this field is:

        Dictionary<string, List<ExternalChemicalEntityDto>>

        A Dictionary is a generic collection that associates
        individual keys with their corresponding values.

        The first generic datatype, string, represents the
        datatype associated with each dictionary key.

        The second generic datatype, List<ExternalChemicalEntityDto>,
        represents the datatype associated with each dictionary value.

        Each dictionary key represents the elemental composition
        and overall charge associated with a chemical formula.

        Each dictionary value contains the external chemical
        entity records having the corresponding composition
        and charge.

        For example, the following formula key:

        0|1:6,6:2,8:1

        may be associated with records representing:

        (i) Ethanol.
        (ii) Dimethyl Ether.

        A List is used as the dictionary value because multiple
        chemical entities may have identical elemental compositions
        and overall charges.

        Using a dictionary allows the repository to retrieve the
        collection associated with a particular formula key
        without performing a sequential search through every
        external chemical entity record.

        Dictionary lookup generally has an average time complexity
        of O(1) with respect to the number of indexed keys,
        assuming an appropriate hash distribution.

        This does not include the computational cost associated
        with generating the formula key or mapping the matching
        records into Domain objects.

        The following expression:

        new()

        uses target-typed object creation.

        The compiler determines the datatype of the object
        being constructed from the declared datatype of
        the formulaIndex field.

        Consequently, an initially empty dictionary is constructed.

        Although the formulaIndex field is declared as readonly,
        the Dictionary object itself remains mutable.

        Therefore, entries can still be added to the dictionary
        during repository construction.

        The readonly modifier prevents reassignment of the
        dictionary reference rather than preventing modification
        of the dictionary's contents.
        */
        private readonly Dictionary<string, List<ExternalChemicalEntityDto>> formulaIndex = new();

        /*
        The following constructor initializes the
        DatabaseChemicalEntityRepository object.

        The constructor receives four parameters:

        (i) records : The collection of external chemical entity records that will be searched by the repository.
        (ii) chemicalEntityMapper : The component responsible for converting external chemical entity records into Domain objects.
        (iii) parser : The ChemicalFormulaParser responsible for parsing textual chemical formulas.
        (iv) formulaGenerator : The component responsible for generating chemical formulas from molecular graphs.

        The parser parameter uses the fully qualified datatype name:

        CompoundHandbook.Parsing.ChemicalFormulaParser

        Similarly, the formulaGenerator parameter uses the
        fully qualified datatype name:

        CompoundHandbook.Calculations.IMolecularFormulaGenerator

        Using fully qualified datatype names allows these types
        to be referenced without importing their corresponding
        namespaces through additional using directives.

        The constructor performs more than simply assigning
        the supplied dependencies to the repository.

        It also performs the initial validation and indexing
        of the supplied external chemical entity records.

        This means that the formula index is constructed before
        the repository becomes available for ordinary retrieval
        operations.

        If an invalid or inconsistent chemical record is
        encountered during this process, an exception is thrown
        and repository construction does not complete successfully.

        The current constructor does not explicitly perform
        null-reference validation on its supplied parameters.
        */
        public DatabaseChemicalEntityRepository(IReadOnlyCollection<ExternalChemicalEntityDto> records, IChemicalEntityMapper chemicalEntityMapper, CompoundHandbook.Parsing.ChemicalFormulaParser parser, CompoundHandbook.Calculations.IMolecularFormulaGenerator formulaGenerator)
        {
            /*
            Assigns the supplied collection of external chemical
            entity records to the records field associated with
            the repository.

            The 'this' keyword refers to the current instance
            of DatabaseChemicalEntityRepository.

            Since the constructor parameter and the field
            have the same name, the this keyword distinguishes
            the field from the constructor parameter.

            The collection reference is assigned directly.

            The constructor does not construct an independent
            copy of the supplied collection.
            */
            this.records = records;

            /*
            Assigns the supplied IChemicalEntityMapper
            implementation to the chemicalEntityMapper field.

            This allows the repository to use the supplied
            mapper during subsequent chemical entity retrieval
            operations.

            Unlike the chemicalEntityMapper parameter, the
            parser and formulaGenerator parameters are not
            assigned to corresponding fields.

            They are used during constructor-based validation
            and formula-index construction.
            */
            this.chemicalEntityMapper = chemicalEntityMapper;

            /*
            Iterates through every ExternalChemicalEntityDto
            object contained inside the supplied records collection.

            Each external chemical entity record must be
            processed to determine the formula key under
            which it should be indexed.

            During this process, the repository also performs
            the implemented chemical data consistency checks.
            */
            foreach (var record in records)
            {
                /*
                Passes the textual chemical formula associated
                with the current external chemical entity record
                to the ChemicalFormulaParser.

                The Parse() method examines the supplied
                textual representation and attempts to
                construct a ChemicalFormula object.

                For example, consider the following formula:

                Ca(OH)2

                A successful parsing operation can determine
                the following elemental composition:

                Calcium: 1
                Oxygen: 2
                Hydrogen: 2

                The resulting ChemicalFormula object also
                contains the overall charge associated with
                the parsed chemical formula.

                The Parse() method returns a FormulaParseResult
                object representing the outcome of the
                parsing operation.

                The resulting object is assigned to the
                variable named parsed.
                */
                var parsed = parser.Parse(record.FormulaText);

                /*
                Determines whether the chemical formula
                parsing operation completed successfully.

                The Success property associated with the
                FormulaParseResult indicates whether the
                supplied chemical formula was successfully
                parsed.

                The logical NOT operator:

                !

                reverses the Boolean value associated with
                the Success property.

                Therefore, the following condition is
                satisfied when the parsing operation fails:

                !parsed.Success

                A failed parsing operation indicates that
                the repository cannot construct the required
                composition-based formula key from the
                supplied textual formula.

                Consequently, an InvalidDataException is thrown.

                InvalidDataException represents an exception
                associated with information that cannot be
                processed because it is invalid for the
                intended operation.

                The exception message includes the external
                identifier associated with the problematic
                chemical entity record.

                This allows the record responsible for the
                failed parsing operation to be identified.

                For example:

                Invalid formula for catalog record 12345.

                The exception terminates repository construction.

                The current implementation does not skip
                the invalid record and continue processing
                the remaining chemical records.

                Furthermore, the detailed parsing errors
                contained inside the FormulaParseResult
                are not included in this exception message.
                */
                if (!parsed.Success)
                {
                    throw new InvalidDataException($"Invalid formula for catalog record {record.ExternalId}.");
                }

                /*
                Constructs the composition-based formula key
                associated with the successfully parsed
                ChemicalFormula object.

                The FormulaKey() method declared below
                constructs a textual key using the overall
                charge and elemental counts associated with
                the supplied ChemicalFormula.

                For example:

                Original Formula: H2O

                Overall Charge: 0

                Hydrogen Atomic Number: 1
                Hydrogen Count: 2

                Oxygen Atomic Number: 8
                Oxygen Count: 1

                Formula Key: 0|1:2,8:1

                The resulting key is assigned to the variable
                named key.

                This key will be used both for the molecular
                graph consistency check and for inserting
                the current record into the formula index.
                */
                var key = FormulaKey(parsed.Formula);

                /*
                Determines whether the elemental composition
                and overall charge associated with the
                molecular graph agree with the information
                obtained from the parsed textual formula.

                The following expression:

                chemicalEntityMapper.Map(record)

                converts the current ExternalChemicalEntityDto
                into its corresponding ChemicalEntity
                representation.

                The following pattern:

                is Molecule molecule

                determines whether the returned ChemicalEntity
                object is an instance of the Molecule class.

                If the returned object is a Molecule, the
                pattern variable named molecule provides
                access to its MolecularGraph.

                The following condition:

                molecule.Graph.Atoms.Count > 0

                determines whether the molecular graph contains
                at least one explicitly represented atom.

                This prevents the formula generator from being
                invoked for an empty molecular graph.

                If both conditions are satisfied, the following
                operation is performed:

                formulaGenerator.Generate(molecule.Graph)

                The molecular formula generator examines
                the supplied MolecularGraph and produces
                a ChemicalFormula object representing the
                composition obtained from that graph.

                The generated ChemicalFormula is passed to
                the FormulaKey() method.

                The resulting formula key is then compared
                with the key obtained from the original
                textual chemical formula.

                The following conditions must all be satisfied
                for an inconsistency exception to be thrown:

                (i) The mapped ChemicalEntity object is an instance of Molecule.
                (ii) The MolecularGraph associated with the Molecule contains at least one atom.
                (iii) The formula key generated from the MolecularGraph differs from the formula key obtained from the parsed textual formula.

                The logical AND operators use short-circuit
                evaluation.

                Consequently, the molecular graph is only
                accessed when the mapped chemical entity
                is a Molecule.

                Similarly, the molecular formula generator
                is only invoked when that molecular graph
                contains at least one atom.

                For example, suppose an external chemical
                record contains:

                FormulaText = "C2H6O"

                Formula Key = 0|1:6,6:2,8:1

                However, suppose the supplied molecular graph
                contains the following elemental composition:

                Carbon: 2
                Hydrogen: 4
                Oxygen: 1

                Assuming the graph has an overall charge of
                zero, the generated formula key would be:

                0|1:4,6:2,8:1

                Since the two formula keys differ, an
                InvalidDataException is thrown.

                The exception indicates that the textual
                formula and molecular graph disagree in
                elemental composition or overall charge.

                The current implementation does not attempt
                to determine which representation is correct.

                It also does not modify either representation
                to resolve the inconsistency.

                If the mapped chemical entity is an IonicSolid,
                NetworkCovalentSolid, Metal, or Polymer rather
                than a Molecule, this molecular graph
                consistency check is not performed.

                Similarly, if the mapped Molecule contains
                an empty MolecularGraph, this check is skipped.

                However, the mapper is still invoked for
                every record that reaches this condition,
                regardless of its CatalogEntityKind.

                The Domain object produced by the mapper
                during this operation is not retained inside
                the repository.

                Any exceptions thrown by the mapper or the
                molecular formula generator are not caught
                by the current constructor.
                */
                if (chemicalEntityMapper.Map(record) is Molecule molecule && molecule.Graph.Atoms.Count > 0 && FormulaKey(formulaGenerator.Generate(molecule.Graph)) != key)
                {
                    throw new InvalidDataException($"The graph and formula disagree for catalog record {record.ExternalId}.");
                }

                /*
                Determines whether the formula index already
                contains an entry associated with the
                formula key of the current chemical record.

                The TryGetValue() method associated with
                Dictionary attempts to retrieve the value
                associated with a supplied dictionary key.

                The method returns a Boolean value indicating
                whether the supplied key exists inside
                the dictionary.

                If the key exists, its corresponding value
                is assigned to the output parameter.

                The following declaration:

                out var matchingRecords

                declares a variable that receives the
                dictionary value associated with the
                supplied formula key.

                The compiler determines that the datatype
                associated with matchingRecords is:

                List<ExternalChemicalEntityDto>

                The logical NOT operator reverses the
                Boolean result returned by TryGetValue().

                Consequently, the body of the if statement
                is executed only when the formula index
                does not already contain the supplied key.

                For example, suppose Ethanol is the first
                chemical entity encountered having the
                following formula key:

                0|1:6,6:2,8:1

                Since the formula index does not yet contain
                this key, a new collection must be created
                to store the chemical records associated
                with that composition and charge.
                */
                if (!formulaIndex.TryGetValue(key, out var matchingRecords))
                {
                    /*
                    Constructs an initially empty collection
                    of ExternalChemicalEntityDto objects.

                    The following expression:

                    []

                    is a C# collection expression.

                    Since matchingRecords has the datatype
                    List<ExternalChemicalEntityDto>, the
                    collection expression constructs an
                    empty List of that datatype.

                    This collection will store the external
                    chemical entity records associated with
                    the newly encountered formula key.
                    */
                    matchingRecords = [];

                    /*
                    Adds a new entry to the formulaIndex
                    dictionary.

                    The Add() method receives two arguments:

                    (i) key : The composition-based formula key associated with the current chemical entity record.
                    (ii) matchingRecords : The newly constructed List that will store records having that formula key.

                    The dictionary now contains an entry
                    associated with the current elemental
                    composition and overall charge.

                    At this point, the List associated with
                    the newly inserted key is still empty.

                    The current chemical record will be
                    added to that List by the operation
                    located below the if statement.
                    */
                    formulaIndex.Add(key, matchingRecords);
                }

                /*
                Adds the current ExternalChemicalEntityDto
                object to the collection associated with
                its formula key.

                This operation is performed regardless of
                whether the corresponding collection was
                newly constructed or retrieved from an
                existing dictionary entry.

                For example, suppose the repository first
                processes a record representing Ethanol.

                Its formula key is:

                0|1:6,6:2,8:1

                Since this is the first occurrence of the
                formula key, a new List is constructed
                and the Ethanol record is added to it.

                Suppose the repository subsequently processes
                a record representing Dimethyl Ether.

                Dimethyl Ether produces the same formula key.

                Therefore, TryGetValue() retrieves the
                existing List associated with that key.

                The Dimethyl Ether record is then added
                to the same List.

                The formula index consequently associates
                the following records with that key:

                Formula Key: 0|1:6,6:2,8:1

                Matching Records: { Ethanol, Dimethyl Ether }

                The Add() operation modifies the List object
                referenced by matchingRecords.

                Since the dictionary contains a reference
                to the same List object, the newly added
                record also becomes accessible through
                the corresponding dictionary entry.

                The current implementation does not remove
                duplicate chemical records from the List.

                If duplicate records are present inside
                the original records collection, they may
                also appear inside the formula index.
                */
                matchingRecords.Add(record);
            }
        }

        /*
        The following FindById method retrieves a chemical entity
        using its external identifier.

        The method receives a string parameter named id.

        This parameter represents the external identifier
        associated with the chemical entity that needs to
        be retrieved.

        For example, if the external chemical catalog uses
        PubChem Compound Identifiers, the supplied identifier
        may be:

        id = "702"

        PubChem CID 702 corresponds to Ethanol.

        The return datatype of the method is ChemicalEntity?.

        The '?' indicates that the method can return either
        a ChemicalEntity reference or null.

        If a matching external chemical entity record is
        found, that record is converted into its corresponding
        Domain representation using the chemical entity mapper.

        If no matching record is found, the method returns null.

        The current implementation returns the first matching
        chemical entity rather than returning a collection
        of every record having the supplied external identifier.

        This operation does not independently enforce the
        uniqueness of external identifiers.
        */
        public ChemicalEntity? FindById(string id)
        {
            /*
            Searches the records collection for the first
            ExternalChemicalEntityDto object whose ExternalId
            matches the supplied identifier.

            The FirstOrDefault() method is provided by LINQ.

            It examines the elements contained inside a
            sequence and returns the first element satisfying
            the supplied filtering condition.

            If no element satisfies the condition, the method
            returns the default value associated with the
            element datatype.

            Since ExternalChemicalEntityDto is a reference
            type, its default value is null.

            The following lambda expression defines the
            condition used to identify a matching record:

            candidate => string.Equals(candidate.ExternalId, id, StringComparison.OrdinalIgnoreCase)

            The variable named candidate represents the
            external chemical entity record currently
            being examined.

            The string.Equals() method compares the
            ExternalId associated with the current record
            against the supplied id parameter.

            StringComparison.OrdinalIgnoreCase specifies
            a culture-independent ordinal comparison
            that ignores differences in letter casing.

            For example:

            "ABC123" and "abc123" are considered equal.

            "ABC123" and "ABC124" are not considered equal.

            This comparison does not remove whitespace
            or perform chemical identifier normalization.

            The matching record, if one exists, is assigned
            to the variable named record.

            Since the method searches the supplied records
            collection directly, the worst-case search
            complexity is O(N), where N represents the
            number of external chemical entity records.
            */
            var record = records.FirstOrDefault(candidate => string.Equals(candidate.ExternalId, id, StringComparison.OrdinalIgnoreCase));

            /*
            Determines whether the preceding search
            successfully retrieved a matching record.

            The following expression uses the conditional
            operator:

            record == null ? null : chemicalEntityMapper.Map(record)

            If record is null, the method returns null.

            Otherwise, the Map() method associated with
            IChemicalEntityMapper is invoked to convert
            the matching external chemical entity record
            into its corresponding Domain representation.

            The resulting ChemicalEntity object is then
            returned to the calling component.

            The repository therefore returns a Domain
            object rather than exposing the persistence-
            oriented ExternalChemicalEntityDto directly.
            */
            return record == null ? null : chemicalEntityMapper.Map(record);
        }

        /*
        The following FindByIdentifier method retrieves chemical
        entities using a specified ChemicalIdentifier object.

        A ChemicalIdentifier associates a particular type of
        chemical identifier with its corresponding textual value.

        For example:

        ChemicalIdentifier(ChemicalIdentifierType.CommonName, "Water")

        ChemicalIdentifier(ChemicalIdentifierType.Formula, "H2O")

        ChemicalIdentifier(ChemicalIdentifierType.Smiles, "O")

        Each of these ChemicalIdentifier objects provides
        identification information associated with Water.

        However, the meaning of the textual value depends
        upon the ChemicalIdentifierType associated with
        that value.

        The repository must therefore determine which
        property of the external chemical entity records
        should be searched.

        The method receives a ChemicalIdentifier object
        through the parameter named identifier.

        The return datatype is:

        IReadOnlyCollection<ChemicalEntity>

        Unlike FindById(), which returns only the first
        matching chemical entity, FindByIdentifier() can
        return multiple matching chemical entities.

        This is important because chemical names and
        chemical formulas do not necessarily identify
        a unique chemical substance.

        If no matching chemical entities are found,
        an empty collection is returned.
        */
        public IReadOnlyCollection<ChemicalEntity> FindByIdentifier(ChemicalIdentifier identifier)
        {
            /*
            Determines which property of the external
            chemical entity records must be searched
            according to the supplied ChemicalIdentifierType.

            The following switch expression examines
            the Type property associated with the
            supplied ChemicalIdentifier object.

            Each switch arm returns a sequence of
            ExternalChemicalEntityDto objects satisfying
            the corresponding identifier-search condition.

            The resulting sequence is assigned to the
            variable named matchingRecords.

            The datatype associated with matchingRecords is:

            IEnumerable<ExternalChemicalEntityDto>

            IEnumerable represents a sequence of elements
            that can be enumerated.

            The Where() operations used inside the switch
            expression employ deferred execution.

            This means that the filtering operations are
            generally not performed when the sequence
            is initially assigned to matchingRecords.

            Instead, the filtering operations are performed
            when the sequence is subsequently enumerated.

            The sequence is evaluated later when the
            matching records are mapped and collected
            using ToList().
            */
            IEnumerable<ExternalChemicalEntityDto> matchingRecords = identifier.Type switch
            {
                /*
                Handles searches based upon an external
                database identifier.

                The ExternalId property associated with
                each external chemical entity record is
                compared against the Value property of
                the supplied ChemicalIdentifier.

                StringComparison.OrdinalIgnoreCase specifies
                that differences in letter casing are ignored.

                Unlike FindById(), which retrieves the
                first matching record, this Where() operation
                retains every record having a matching
                external identifier.
                */
                ChemicalIdentifierType.ExternalDatabaseId => records.Where(record => string.Equals(record.ExternalId, identifier.Value, StringComparison.OrdinalIgnoreCase)),

                /*
                Handles searches based upon a common
                chemical name.

                For example:

                Water
                Ethanol
                Acetic Acid

                The Name property associated with each
                external chemical entity record is compared
                against the supplied identifier value.

                Differences in letter casing are ignored.

                For example:

                "Ethanol" and "ethanol" are considered equal.

                The current implementation performs a
                complete textual comparison.

                It does not perform partial-name searching,
                synonym resolution, approximate matching,
                or chemical nomenclature interpretation.
                */
                ChemicalIdentifierType.CommonName => records.Where(record => string.Equals(record.Name, identifier.Value, StringComparison.OrdinalIgnoreCase)),

                /*
                Handles searches based upon a systematic
                chemical name.

                For example:

                Ethanoic Acid
                Propan-2-ol

                The ExternalChemicalEntityDto does not
                contain a separate property dedicated to
                systematic chemical names.

                Therefore, both CommonName and SystematicName
                searches examine the same Name property
                associated with the external chemical
                entity records.

                This means that the current implementation
                does not independently distinguish common
                names from systematic names during searching.

                For example, if a catalog record stores:

                Name = "Acetic Acid"

                A search for the systematic name
                "Ethanoic Acid" will not match that record
                merely because both names describe the
                same chemical substance.

                The supplied textual value must match
                the Name property according to the
                implemented string comparison.
                */
                ChemicalIdentifierType.SystematicName => records.Where(record => string.Equals(record.Name, identifier.Value, StringComparison.OrdinalIgnoreCase)),

                /*
                Handles searches based upon the textual
                representation of a chemical formula.

                The FormulaText property associated with
                each external chemical entity record is
                compared directly against the supplied
                identifier value.

                Unlike FindByFormula(), this operation
                does not parse the chemical formula or
                compare its elemental composition.

                For example:

                C2H6O
                H6C2O
                CH3CH2OH

                These textual representations describe
                equivalent elemental compositions.

                However, the current string comparison
                does not recognize them as equivalent
                because their textual arrangements differ.

                The current implementation also uses
                StringComparison.OrdinalIgnoreCase.

                This means that differences in the letter
                casing of chemical element symbols are ignored.

                However, chemical element symbols are
                chemically case-sensitive.

                For example:

                CO represents Carbon Monoxide.

                Co represents Cobalt.

                Although these textual representations
                describe different chemical compositions,
                the implemented case-insensitive comparison
                considers them equal.

                Therefore, this operation represents a
                case-insensitive textual formula search
                rather than a chemically normalized
                formula comparison.

                Composition-based chemical formula searching
                is performed separately through FindByFormula().
                */
                ChemicalIdentifierType.Formula => records.Where(record => string.Equals(record.FormulaText, identifier.Value, StringComparison.OrdinalIgnoreCase)),

                /*
                Handles searches based upon a SMILES
                representation.

                SMILES is an abbreviation for Simplified
                Molecular Input Line Entry System.

                SMILES uses textual symbols to represent
                chemical atoms, bonds, branching, ring
                closures, and other structural information.

                Unlike ordinary chemical names, letter
                casing can carry structural significance
                inside a SMILES representation.

                For example:

                C represents an aliphatic carbon atom
                in ordinary SMILES notation.

                c represents an aromatic carbon atom.

                Therefore, ignoring differences in letter
                casing could incorrectly treat structurally
                different SMILES representations as equivalent.

                StringComparison.Ordinal performs a
                case-sensitive, culture-independent
                ordinal string comparison.

                The current implementation requires the
                supplied SMILES representation to match
                the stored Smiles property textually.

                It does not canonicalize or independently
                parse either SMILES representation.

                For example:

                CCO
                OCC

                Both SMILES representations can describe
                Ethanol.

                However, they are not identical strings
                and therefore do not match under the
                implemented comparison.
                */
                ChemicalIdentifierType.Smiles => records.Where(record => string.Equals(record.Smiles, identifier.Value, StringComparison.Ordinal)),

                /*
                Handles searches based upon an InChI
                representation.

                InChI is an abbreviation for International
                Chemical Identifier.

                An InChI representation can contain
                multiple layers describing chemical
                composition, atomic connectivity,
                hydrogen connectivity, charge,
                stereochemistry, and isotopic information.

                The InChI property associated with each
                external chemical entity record is compared
                against the supplied identifier value.

                StringComparison.Ordinal preserves the
                letter casing associated with the
                supplied and stored InChI representations.

                The comparison is based upon the complete
                textual representation.

                The current implementation does not
                independently parse the InChI layers,
                normalize different InChI representations,
                or determine structural equivalence.
                */
                ChemicalIdentifierType.InChI => records.Where(record => string.Equals(record.InChI, identifier.Value, StringComparison.Ordinal)),

                /*
                Handles searches based upon an InChIKey.

                An InChIKey is a fixed-length hashed
                representation derived from an InChI.

                It provides a compact identifier that is
                useful for chemical database indexing
                and searching.

                An InChIKey is not the same textual
                representation as an InChI.

                The ExternalChemicalEntityDto does not
                contain a separate InChIKey property.

                Furthermore, the current repository does
                not contain an operation responsible for
                generating an InChIKey from the stored
                InChI representation.

                Consequently, this type of identifier
                search is not supported by the current
                implementation.

                Enumerable.Empty<ExternalChemicalEntityDto>()
                returns an empty sequence of external
                chemical entity records.

                The calling component will therefore
                receive an empty collection of matching
                chemical entities.
                */
                ChemicalIdentifierType.InChIKey => Enumerable.Empty<ExternalChemicalEntityDto>(),

                /*
                Handles ChemicalIdentifierType values that
                are not explicitly supported by the
                preceding switch arms.

                The underscore represents the discard
                pattern associated with the switch
                expression.

                It matches any enumeration value that
                has not already been handled.

                An empty sequence of ExternalChemicalEntityDto
                objects is returned.

                Therefore, unsupported identifier types
                produce an empty search result rather
                than causing the switch expression to
                throw an exception.

                The current implementation does not
                distinguish an unsupported identifier
                search from a supported identifier
                search that found no matching records.
                */
                _ => Enumerable.Empty<ExternalChemicalEntityDto>()
            };

            /*
            Converts every matching external chemical
            entity record into its corresponding Domain
            representation.

            The Select() method provided by LINQ performs
            a transformation on each element contained
            inside the matchingRecords sequence.

            The following lambda expression defines the
            transformation:

            record => chemicalEntityMapper.Map(record)

            Each ExternalChemicalEntityDto object is passed
            to the Map() method associated with the supplied
            chemical entity mapper.

            The resulting sequence contains ChemicalEntity
            objects rather than ExternalChemicalEntityDto
            objects.

            The ToList() method evaluates the resulting
            sequence and stores its elements inside a
            List<ChemicalEntity>.

            This also causes the deferred filtering
            operations associated with the preceding
            Where() expressions to be evaluated.

            The resulting List is returned through the
            IReadOnlyCollection<ChemicalEntity> interface.

            If no matching records exist, the resulting
            List is empty.

            Returning the collection through IReadOnlyCollection
            prevents ordinary callers from directly using
            the List's modification operations through
            the declared return type.

            However, it does not make the underlying List
            object inherently immutable.
            */
            return matchingRecords.Select(record => chemicalEntityMapper.Map(record)).ToList();
        }

        /*
        The following FindByFormula method retrieves chemical
        entities according to their elemental composition
        and overall charge.

        The method receives a ChemicalFormula object through
        the parameter named formula.

        Unlike a textual chemical formula, a ChemicalFormula
        object contains structured information associated
        with the chemical composition.

        This includes the collection of ElementCount objects
        and the overall charge associated with the formula.

        For example, the following textual representations:

        C2H6O
        H6C2O
        CH3CH2OH

        can produce ChemicalFormula objects having equivalent
        elemental counts and overall charges.

        The FormulaKey() method converts those structured
        representations into the same composition-based
        formula key.

        Consequently, FindByFormula() can retrieve matching
        chemical entities even when their original textual
        chemical formulas are arranged differently.

        The method returns an IReadOnlyCollection<ChemicalEntity>.

        Multiple chemical entities may be returned because
        different molecular structures can have identical
        elemental compositions and overall charges.

        For example, a search using the molecular formula
        C2H6O may retrieve records representing both Ethanol
        and Dimethyl Ether.

        The current implementation does not distinguish
        between constitutional isomers or stereoisomers
        during formula-based searching.
        */
        public IReadOnlyCollection<ChemicalEntity> FindByFormula(ChemicalFormula formula)
        {
            /*
            Constructs the formula key associated with
            the supplied ChemicalFormula object and
            attempts to retrieve the corresponding
            collection from the formulaIndex dictionary.

            The following operation:

            FormulaKey(formula)

            constructs the composition-based key using
            the elemental counts and overall charge
            associated with the supplied chemical formula.

            The TryGetValue() method attempts to retrieve
            the List of ExternalChemicalEntityDto objects
            associated with that key.

            If the key exists, the corresponding List
            is assigned to the output variable named matches.

            The following expression uses the conditional
            operator:

            condition ? valueWhenTrue : valueWhenFalse

            If TryGetValue() returns true, the following
            operation is performed:

            matches.Select(chemicalEntityMapper.Map).ToArray()

            The Select() method converts each matching
            external chemical entity record into its
            corresponding Domain representation.

            Unlike the lambda expression used inside
            FindByIdentifier(), this operation supplies
            chemicalEntityMapper.Map directly as a
            method group.

            The compiler converts the method group into
            a compatible delegate that can be invoked
            for each element of the matches collection.

            Conceptually, this performs the same mapping
            operation as:

            matches.Select(record => chemicalEntityMapper.Map(record))

            The ToArray() method evaluates the resulting
            sequence and stores the ChemicalEntity
            objects inside an array.

            If TryGetValue() returns false, the empty
            collection expression is used instead.

            Therefore, the method returns either:

            (i) A collection of ChemicalEntity objects having the requested elemental composition and overall charge.
            (ii) An empty collection when the requested formula key does not exist inside the formula index.

            Unlike the identifier-based search methods,
            FindByFormula() does not perform a sequential
            search through every stored chemical record.

            It retrieves the matching records through
            the formula index constructed during
            repository initialization.
            */
            return formulaIndex.TryGetValue(FormulaKey(formula), out var matches) ? matches.Select(chemicalEntityMapper.Map).ToArray() : [];
        }

        /*
        The following FormulaKey method constructs a textual
        key representing the elemental composition and
        overall charge associated with a ChemicalFormula.

        The method receives a ChemicalFormula object
        through the parameter named formula.

        The return datatype is string.

        The resulting string is used as the dictionary
        key associated with the formulaIndex collection.

        The 'private' access modifier restricts access
        to this method to the DatabaseChemicalEntityRepository
        class.

        The 'static' keyword indicates that the method
        does not require an instance of the repository.

        All information required to construct the formula
        key is supplied through the ChemicalFormula parameter.

        The method is used during three different operations:

        (i) Constructing the formula key associated with a parsed catalog formula.
        (ii) Constructing the formula key associated with a formula generated from a molecular graph.
        (iii) Constructing the formula key associated with a formula supplied during a search.

        Using the same method during all three operations
        ensures that the formula keys are constructed
        according to the same representation.

        The general structure of the resulting key is:

        OverallCharge|AtomicNumber:Count,AtomicNumber:Count

        For example, consider the following chemical formula:

        NH4+

        The overall charge associated with the Ammonium ion
        is +1.

        The elemental composition is:

        Hydrogen: 4
        Nitrogen: 1

        Hydrogen has an atomic number of 1.

        Nitrogen has an atomic number of 7.

        The resulting formula key is:

        1|1:4,7:1

        Now consider the Sulfate ion:

        SO4^2-

        The overall charge associated with the Sulfate ion
        is -2.

        The elemental composition is:

        Oxygen: 4
        Sulfur: 1

        Oxygen has an atomic number of 8.

        Sulfur has an atomic number of 16.

        The resulting formula key is:

        -2|8:4,16:1

        Sorting the elements according to their atomic
        numbers ensures that the resulting formula key
        does not depend upon the original ordering of
        the elements inside the ChemicalFormula.

        The method assumes that the ElementCounts
        collection already represents the consolidated
        elemental composition of the chemical formula.

        It does not independently combine multiple
        ElementCount objects associated with the same
        chemical element.

        It also does not independently validate whether
        the supplied elemental counts are positive or
        chemically meaningful.
        */
        private static string FormulaKey(ChemicalFormula formula)
        {
            /*
            Constructs and returns the formula key associated
            with the supplied ChemicalFormula.

            The first portion of the expression retrieves
            the overall charge associated with the formula:

            formula.Charge

            The charge is followed by the separator:

            |

            This separator distinguishes the overall charge
            from the elemental composition associated
            with the formula.


            ORDERING THE ELEMENTAL COMPOSITION

            The following operation:

            formula.ElementCounts.OrderBy(count => count.Element.AtomicNumber)

            retrieves the ElementCount objects associated
            with the supplied chemical formula and arranges
            them according to increasing atomic number.

            Each ElementCount object associates an Element
            object with its corresponding elemental count.

            The following lambda expression determines
            the ordering criterion:

            count => count.Element.AtomicNumber

            For example, consider the formula C2H6O.

            The elemental information may initially be
            represented in the following order:

            Carbon: Atomic Number 6, Count 2
            Hydrogen: Atomic Number 1, Count 6
            Oxygen: Atomic Number 8, Count 1

            After applying OrderBy(), the elements are
            arranged as follows:

            Hydrogen: Atomic Number 1, Count 6
            Carbon: Atomic Number 6, Count 2
            Oxygen: Atomic Number 8, Count 1

            Consequently, the formula key is independent
            of the original ordering of these elements.


            REPRESENTING THE ELEMENTAL COUNTS

            The following Select() operation:

            Select(count => $"{count.Element.AtomicNumber}:{count.Count}")

            transforms each ElementCount object into a
            string containing its atomic number and
            corresponding elemental count.

            String interpolation is used to insert the
            numerical values into the resulting string.

            For the elemental composition associated
            with C2H6O, the resulting strings are:

            "1:6"
            "6:2"
            "8:1"

            The colon separates the atomic number
            associated with a chemical element from
            the corresponding elemental count.


            COMBINING THE ELEMENTAL COUNTS

            The string.Join() method combines the
            generated elemental composition strings
            using a comma as the separator.

            The resulting elemental composition
            representation is:

            1:6,6:2,8:1

            Finally, the overall charge and the vertical
            bar separator are concatenated with the
            elemental composition representation.

            For a neutral chemical entity having the
            molecular formula C2H6O, the resulting
            formula key is:

            0|1:6,6:2,8:1

            This string can subsequently be used to
            insert records into the formula index or
            retrieve records from that index.

            The method does not include the OriginalText
            or FormulaKind properties associated with
            the ChemicalFormula.

            Consequently, two ChemicalFormula objects
            having different textual representations
            or different FormulaKind values can produce
            identical formula keys when their elemental
            counts and overall charges are identical.

            The method also does not reduce the elemental
            counts to their simplest whole-number ratio.

            Therefore, an empirical formula and a molecular
            formula having different actual elemental
            counts produce different formula keys.

            The numerical values are converted into strings
            without explicitly specifying an invariant
            culture.

            Consequently, the numerical formatting used
            when constructing the formula key can depend
            upon the current culture.
            */
            return formula.Charge + "|" + string.Join(",", formula.ElementCounts.OrderBy(count => count.Element.AtomicNumber).Select(count => $"{count.Element.AtomicNumber}:{count.Count}"));
        }
    }
}