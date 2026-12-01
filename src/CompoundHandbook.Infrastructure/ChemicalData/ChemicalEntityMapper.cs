/*
Chemical information obtained from an external chemical information source
may be represented differently from the chemical information used internally
by the Compound Handbook.

The ExternalChemicalEntityDto record represents chemical information in a
format suitable for transferring information from an external chemical
database or chemical catalog into the Compound Handbook.

However, the other components of the Compound Handbook operate primarily
upon objects belonging to the Domain layer.

For example, an ExternalChemicalEntityDto may represent a molecule using
separate collections of CatalogAtom and CatalogBond objects.

A Molecule object belonging to the Domain layer, however, represents its
molecular connectivity using a MolecularGraph containing Atom and Bond
objects.

Similarly, an external chemical catalog may identify a chemical element
using its textual chemical element symbol, whereas an Atom object belonging
to the Domain layer contains a reference to an Element object.

Therefore, the information contained inside an ExternalChemicalEntityDto
must be converted into the corresponding Domain representation before
it can be used by other components of the Compound Handbook.

This is why the ChemicalEntityMapper class is being created.

The ChemicalEntityMapper is responsible for converting an externally
represented chemical entity into an appropriate ChemicalEntity object
belonging to the Domain layer.
*/

/*
OBJECT MAPPING

Object mapping is the process of transferring and transforming information
from one object representation into another object representation.

The source object and the destination object may represent the same
underlying concept while organizing their information differently.

For example, consider an atomic record obtained from an external chemical
catalog:

CatalogAtom(1, "O", 0)

The CatalogAtom contains the following information:

(i) The identifier associated with the individual atom.
(ii) The chemical element symbol associated with the atom.
(iii) The formal charge associated with the atom.

However, the Atom class belonging to the Domain layer requires an Element
object rather than merely the textual chemical element symbol.

Consequently, the mapping operation must retrieve the Element object
associated with the symbol "O" before constructing the corresponding
Atom object.

The IElementRepository interface provides the operation required to
retrieve an Element object using its chemical element symbol.

Once the Element object has been retrieved, the corresponding Atom
object can be constructed using the atom identifier, the Element
object, and the formal charge.

The ChemicalEntityMapper therefore performs more than simply copying
property values between objects.

It also performs certain transformations required to convert the
external representation into the corresponding Domain representation.

The responsibilities of the current ChemicalEntityMapper implementation include:

(i) Validating the presence of the external chemical entity record.
(ii) Validating the presence of an external identifier and a chemical name.
(iii) Constructing ChemicalIdentifier objects from the available external identification information.
(iv) Determining which type of ChemicalEntity object must be constructed according to CatalogEntityKind.
(v) Retrieving Element objects corresponding to the chemical element symbols supplied by the external catalog.
(vi) Constructing Atom and Bond objects from the supplied CatalogAtom and CatalogBond records.
(vii) Constructing a MolecularGraph when the chemical entity is represented as a molecule.
(viii) Preserving the source reference associated with the external chemical entity.
(ix) Preserving the protein classification supplied by the external chemical catalog.

The current implementation does not convert the CatalogProperty records
contained inside ExternalChemicalEntityDto.Properties into Domain property
objects.

It also does not independently parse the supplied chemical formula,
SMILES notation, or InChI representation to construct the molecular graph.

Instead, molecular connectivity is constructed directly from the explicit
atomic and chemical bond records supplied by the external chemical catalog.
*/

/*
DEPENDENCY INJECTION

The ChemicalEntityMapper requires access to chemical element information
when constructing Atom objects belonging to the Domain layer.

However, the ChemicalEntityMapper does not need to know how the chemical
element information is stored or retrieved.

For example, the chemical element information could be obtained from:

(i) An in-memory collection of Element objects.
(ii) A locally stored chemical element dataset.
(iii) A relational database containing chemical element information.
(iv) Another implementation of the IElementRepository interface.

Instead of constructing a particular element repository internally,
the ChemicalEntityMapper receives an IElementRepository implementation
through its constructor.

This approach is referred to as constructor-based dependency injection.

Dependency injection allows an object to receive the dependencies required
to perform its operations rather than constructing those dependencies
internally.

Consequently, ChemicalEntityMapper depends upon the contract defined by
IElementRepository rather than depending directly upon a particular
element repository implementation.

This allows different implementations of IElementRepository to be supplied
without requiring changes to the chemical entity mapping algorithm.

It also allows a controlled repository implementation to be supplied
when testing the ChemicalEntityMapper.
*/

using System;
using System.Collections.Generic;
using CompoundHandbook.Domain;
using CompoundHandbook.DataContracts;

namespace CompoundHandbook.Infrastructure.ChemicalData
{
    /*
    The following ChemicalEntityMapper class implements the
    IChemicalEntityMapper interface.

    IChemicalEntityMapper defines the contract associated with components
    responsible for converting external chemical entity representations
    into ChemicalEntity objects belonging to the Domain layer.

    ChemicalEntityMapper provides a particular implementation of that
    mapping contract.

    The 'public' access modifier allows the class to be accessed by
    other components of the Compound Handbook.

    The 'sealed' keyword prevents other classes from inheriting from
    ChemicalEntityMapper.

    The following declaration uses a primary constructor:

    ChemicalEntityMapper(IElementRepository elements)

    A primary constructor allows constructor parameters to be declared
    directly alongside the name of the class.

    The parameter named elements represents an object implementing
    the IElementRepository interface.

    Because the parameter is referenced inside the Map method, the
    compiler preserves the supplied repository reference so that it
    remains available to subsequent method invocations.

    The primary constructor parameter does not automatically become
    a public property of the ChemicalEntityMapper class.

    The supplied repository will be used to retrieve the Element
    objects required during the construction of molecular structures.
    */
    public sealed class ChemicalEntityMapper(IElementRepository elements) : IChemicalEntityMapper
    {
        /*
        The following Map method converts an ExternalChemicalEntityDto
        object into a ChemicalEntity object belonging to the Domain layer.

        The method receives an ExternalChemicalEntityDto object through
        the parameter named dto.

        The supplied DTO contains the external identification information,
        entity classification, atomic records, chemical bond records,
        source information, and potentially reported chemical properties.

        The return datatype of the method is ChemicalEntity.

        ChemicalEntity is the abstract base class associated with the
        different types of chemical entities supported by the Domain layer.

        Returning ChemicalEntity allows the method to return objects
        belonging to different classes derived from ChemicalEntity.

        Depending upon the CatalogEntityKind associated with the supplied
        DTO, the current implementation can construct:

        (i) A Molecule object.
        (ii) An IonicSolid object.
        (iii) A NetworkCovalentSolid object.
        (iv) A Metal object.
        (v) A Polymer object.
        (vi) A Molecule object whose IsProtein property is set to true.

        This allows the calling component to perform the mapping operation
        without needing to construct each particular type of chemical
        entity itself.
        */
        public ChemicalEntity Map(ExternalChemicalEntityDto dto)
        {
            /*
            Determines whether the supplied ExternalChemicalEntityDto
            reference is null.

            ArgumentNullException.ThrowIfNull() is a method provided
            by the .NET framework that throws an ArgumentNullException
            when its supplied argument is null.

            Although the dto parameter is declared using a non-nullable
            reference type, non-nullable reference-type annotations do
            not independently prevent null references from being supplied
            at runtime.

            This operation therefore provides an explicit runtime check
            before any properties associated with the DTO are accessed.
            */
            ArgumentNullException.ThrowIfNull(dto);

            /*
            Determines whether the supplied chemical entity record
            contains the minimum identification information required
            by the mapping operation.

            The following information must be present:

            (i) An external identifier associated with the chemical entity.
            (ii) A name associated with the chemical entity.

            The string.IsNullOrWhiteSpace() method returns true when
            the supplied string satisfies any of the following conditions:

            (i) The string reference is null.
            (ii) The string contains no characters.
            (iii) The string consists exclusively of whitespace characters.

            The logical OR operator indicates that the validation
            fails if either the ExternalId or the Name property does
            not contain the required information.

            If either property fails the validation, an ArgumentException
            is thrown.

            The nameof(dto) expression produces the string "dto",
            identifying the method parameter associated with the
            invalid argument.

            This validation establishes that the chemical entity has
            an identifier and a name.

            However, it does not independently verify whether the
            identifier exists inside the external database or whether
            the supplied chemical name is scientifically correct.

            It also does not remove leading or trailing whitespace
            from otherwise nonempty strings.
            */
            if (string.IsNullOrWhiteSpace(dto.ExternalId) || string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new ArgumentException("Chemical record must contain an ID and a name.", nameof(dto));
            }

            /*
            Constructs a collection of ChemicalIdentifier objects
            associated with the chemical entity.

            A chemical substance can be identified using different
            types of chemical identification information.

            For example, Water may be associated with:

            Common Name: Water
            Chemical Formula: H2O
            PubChem Compound Identifier: 962
            SMILES: O
            InChI: InChI=1S/H2O/h1H2

            Each ChemicalIdentifier object associates a particular
            type of chemical identifier with its corresponding
            textual value.

            The List<ChemicalIdentifier> collection allows additional
            ChemicalIdentifier objects to be added as the available
            identification information is examined.

            The collection initializer initially constructs two
            ChemicalIdentifier objects:

            (i) A ChemicalIdentifier having the type ExternalDatabaseId and the value supplied by dto.ExternalId.
            (ii) A ChemicalIdentifier having the type CommonName and the value supplied by dto.Name.

            These two identifiers are constructed unconditionally
            because the preceding validation has already established
            that their corresponding textual values are present.

            The current implementation categorizes the supplied Name
            as a CommonName.

            It does not independently determine whether the name
            supplied by the external chemical catalog is actually
            a common name, a systematic name, or another type of
            chemical name.
            */
            var identifiers = new List<ChemicalIdentifier>
            {
                new ChemicalIdentifier(ChemicalIdentifierType.ExternalDatabaseId, dto.ExternalId),
                new ChemicalIdentifier(ChemicalIdentifierType.CommonName, dto.Name)
            };

            /*
            Determines whether the external chemical entity record
            contains a nonempty textual chemical formula.

            Unlike the external identifier and chemical name, the
            chemical formula is not required by the current mapping
            operation.

            If FormulaText contains a nonempty value, an additional
            ChemicalIdentifier object is constructed.

            ChemicalIdentifierType.Formula identifies the supplied
            textual value as a chemical formula.

            For example, if the supplied chemical entity represents
            Calcium Hydroxide:

            dto.FormulaText = "Ca(OH)2"

            The corresponding identifier is constructed as:

            ChemicalIdentifier(ChemicalIdentifierType.Formula, "Ca(OH)2")

            The Add() method appends the newly constructed identifier
            to the identifiers collection.

            The chemical formula is preserved in its textual form.

            This operation does not invoke a chemical formula parser,
            construct a ChemicalFormula object, calculate elemental
            composition, or determine the FormulaKind associated
            with the supplied chemical formula.
            */
            if (!string.IsNullOrWhiteSpace(dto.FormulaText))
            {
                identifiers.Add(new ChemicalIdentifier(ChemicalIdentifierType.Formula, dto.FormulaText));
            }

            /*
            Determines whether the external chemical entity record
            contains a nonempty SMILES representation.

            SMILES is an abbreviation for Simplified Molecular Input
            Line Entry System.

            SMILES provides a textual representation of chemical
            structures that can describe atoms, chemical bonds,
            branching, ring closures, and other structural information.

            For example:

            Ethanol: CCO
            Dimethyl Ether: COC
            Carbon Dioxide: O=C=O
            Benzene: c1ccccc1

            If a nonempty SMILES representation has been supplied,
            a ChemicalIdentifier object having the type Smiles
            is constructed and added to the identifiers collection.

            This allows the original SMILES representation to be
            retained as identification information associated with
            the resulting ChemicalEntity object.

            However, the supplied SMILES representation is not parsed
            or validated by this operation.

            The MolecularGraph constructed later inside this method
            is obtained from the explicit CatalogAtom and CatalogBond
            records rather than from the SMILES representation.
            */
            if (!string.IsNullOrWhiteSpace(dto.Smiles))
            {
                identifiers.Add(new ChemicalIdentifier(ChemicalIdentifierType.Smiles,dto.Smiles));
            }

            /*
            Determines whether the external chemical entity record
            contains a nonempty InChI representation.

            InChI is an abbreviation for International Chemical
            Identifier.

            InChI is a standardized textual representation of
            chemical information derived from chemical structures.

            Depending upon the chemical substance, an InChI
            representation can contain information associated with:

            (i) Chemical composition.
            (ii) Atomic connectivity.
            (iii) Hydrogen connectivity.
            (iv) Charge and protonation.
            (v) Stereochemistry.
            (vi) Isotopic composition.

            For example, the Standard InChI associated with Water is:

            InChI=1S/H2O/h1H2

            If a nonempty InChI representation has been supplied,
            a ChemicalIdentifier object having the type InChI
            is constructed and added to the identifiers collection.

            The supplied InChI representation is retained as
            identification information.

            The mapping operation does not independently generate
            an InChI, validate its contents, or determine whether
            it describes the same chemical structure as the
            supplied SMILES and atomic connectivity information.
            */
            if (!string.IsNullOrWhiteSpace(dto.InChI))
            {
                identifiers.Add(new ChemicalIdentifier(ChemicalIdentifierType.InChI, dto.InChI));
            }

            /*
            Determines which type of ChemicalEntity object must
            be constructed according to the EntityKind property
            associated with the supplied ExternalChemicalEntityDto.

            Not every chemical substance can be appropriately
            represented as an individual molecule.

            For example:

            Sodium Chloride consists of an extended ionic lattice.

            Diamond consists of an extended network of covalently
            bonded carbon atoms.

            Metallic Copper consists of an extended metallic
            structure.

            Polyethylene consists of macromolecular chains formed
            from repeating structural units.

            These chemical substances require representations
            that distinguish them from ordinary discrete molecules.

            The switch statement examines the CatalogEntityKind
            enumeration value supplied by the external chemical
            catalog.

            Each explicitly handled case constructs the corresponding
            type of ChemicalEntity object.

            The mapping operation relies upon the EntityKind value
            supplied by the external catalog.

            It does not independently determine the chemical entity
            type by examining the supplied chemical formula, atomic
            composition, or chemical connectivity.

            Each handled case contains a return statement.

            Consequently, once the corresponding ChemicalEntity
            object has been constructed, the Map method terminates
            without performing the molecular graph construction
            operations located below the switch statement.
            */
            switch (dto.EntityKind)
            {
                /*
                Handles chemical entities classified as ionic solids.

                An ionic solid consists of positively charged ions
                and negatively charged ions arranged within an
                extended solid structure and held together primarily
                through electrostatic interactions.

                For example:

                Sodium Chloride: NaCl
                Magnesium Oxide: MgO
                Calcium Fluoride: CaF2

                The chemical formula associated with an ionic solid
                generally represents the stoichiometric ratio of
                the constituent ions rather than the composition
                of an individual discrete molecule.

                The IonicSolid constructor receives the following information:

                (i) The external identifier associated with the chemical entity.
                (ii) The name associated with the chemical entity.
                (iii) The collection of ChemicalIdentifier objects constructed earlier.

                The object initializer assigns the SourceReference
                property using the source information supplied
                by the external chemical catalog.

                The resulting IonicSolid object is returned as
                a ChemicalEntity reference.

                The current mapping operation does not construct
                an ionic lattice or determine the spatial arrangement
                of the constituent ions.
                */
                case CatalogEntityKind.IonicSolid:
                    return new IonicSolid(dto.ExternalId, dto.Name, identifiers) { SourceReference = dto.SourceReference };

                /*
                Handles chemical entities classified as network
                covalent solids.

                A network covalent solid consists of atoms connected
                through covalent bonds forming an extended structural
                network.

                Examples include Diamond and crystalline Silicon
                Dioxide.

                Unlike an ordinary discrete molecule, the covalent
                connectivity associated with a network covalent
                solid extends throughout the material.

                A NetworkCovalentSolid object is constructed using
                the external identifier, chemical name, and the
                previously constructed chemical identifiers.

                The source reference associated with the external
                chemical entity is also preserved.

                The current mapping operation does not construct
                the extended covalent network, crystal lattice,
                or atomic coordinates associated with the solid.
                */
                case CatalogEntityKind.NetworkCovalentSolid:
                    return new NetworkCovalentSolid(dto.ExternalId, dto.Name, identifiers) { SourceReference = dto.SourceReference };

                /*
                Handles chemical entities classified as metals.

                Metallic solids are commonly described using
                metallic bonding, in which valence electrons
                can be delocalized throughout an extended
                arrangement of atomic cores.

                Examples of metallic elements include:

                Copper: Cu
                Aluminum: Al
                Iron: Fe
                Silver: Ag

                A Metal object is constructed using the external
                identifier, chemical name, and the collection
                of ChemicalIdentifier objects.

                The SourceReference property preserves the
                source information associated with the supplied
                external chemical entity.

                The current mapping operation does not determine
                the metallic crystal structure, electronic band
                structure, or other physical characteristics
                associated with the metal.
                */
                case CatalogEntityKind.Metal:
                    return new Metal(dto.ExternalId, dto.Name, identifiers) { SourceReference = dto.SourceReference };

                /*
                Handles chemical entities classified as polymers.

                A polymer is a substance composed of macromolecules
                containing multiple constitutional units.

                Many polymers contain repeating structural units
                connected through covalent bonds.

                For example, Polyethylene can be represented using
                the following repeating structural unit:

                [-CH2-CH2-]n

                The variable n represents the number of repeating
                units associated with a particular polymer chain.

                A polymeric substance may contain chains having
                different molecular masses and different numbers
                of repeating units.

                A Polymer object is constructed using the external
                identifier, chemical name, and the collection
                of ChemicalIdentifier objects.

                The source reference associated with the external
                chemical entity is preserved through the object
                initializer.

                The current mapping operation does not construct
                individual polymer chains, determine the degree
                of polymerization, or calculate molecular mass
                distributions.
                */
                case CatalogEntityKind.Polymer:
                    return new Polymer(dto.ExternalId, dto.Name, identifiers) { SourceReference = dto.SourceReference };
            }

            /*
            MOLECULAR GRAPH CONSTRUCTION

            If the EntityKind property does not correspond to
            one of the explicitly handled cases inside the
            preceding switch statement, execution continues
            with the molecular graph construction operations.

            For the currently defined CatalogEntityKind values,
            this is the intended execution path for:

            (i) CatalogEntityKind.Molecule
            (ii) CatalogEntityKind.Protein

            Proteins are represented by Molecule objects in
            this implementation, with the IsProtein property
            distinguishing protein records from ordinary
            molecular records.

            The switch statement does not contain a default case.

            Consequently, an unrecognized CatalogEntityKind
            enumeration value would also reach this section
            of the mapping operation.

            The current implementation does not explicitly reject
            such unrecognized enumeration values.

            A MolecularGraph represents the connectivity associated
            with a molecular structure.

            In this graph representation:

            (i) Each Atom object corresponds to a vertex of the molecular graph.
            (ii) Each Bond object corresponds to an edge connecting two vertices.
            (iii) Each atom is associated with an Element object and a formal charge.
            (iv) Each chemical bond is associated with two atom identifiers and a BondOrder value.

            An initially empty MolecularGraph object is constructed.

            The atomic and chemical bond records supplied by
            the external chemical catalog will subsequently
            be converted into their corresponding Domain objects
            and added to this graph.
            */
            var graph = new MolecularGraph();

            /*
            ATOMIC RECORD MAPPING

            Iterates through the CatalogAtom objects contained
            inside the Atoms collection associated with the
            supplied ExternalChemicalEntityDto.

            Each CatalogAtom contains three pieces of information:

            (i) Id : The identifier associated with the individual atom inside the catalog representation.
            (ii) Symbol : The textual chemical element symbol associated with the atom.
            (iii) FormalCharge : The formal charge associated with the atom.

            However, the Atom class belonging to the Domain
            layer requires an Element object instead of a
            textual chemical element symbol.

            Therefore, each CatalogAtom must be converted into
            an Atom object by retrieving the corresponding
            Element object from the supplied element repository.

            The following loop performs this conversion for
            every atomic record supplied by the external
            chemical catalog.
            */
            foreach (var atom in dto.Atoms)
            {
                /*
                Retrieves the Element object associated with
                the chemical element symbol contained inside
                the current CatalogAtom object.

                The FindBySymbol() method is defined by the
                IElementRepository interface.

                For example, if the current CatalogAtom contains:

                Id = 1
                Symbol = "O"
                FormalCharge = 0

                The following operation:

                elements.FindBySymbol("O")

                attempts to retrieve the Element object associated
                with Oxygen.

                The retrieved Element object can contain information
                such as its atomic number, chemical element symbol,
                name, and standard atomic weight.

                The FindBySymbol() method returns an Element?
                reference.

                Therefore, the method may return null when no
                corresponding Element object is found.

                The null-coalescing operator:

                ??

                evaluates its right-hand operand only when its
                left-hand operand evaluates to null.

                In this implementation, the right-hand operand
                is a throw expression.

                Consequently, if FindBySymbol() returns null,
                an ArgumentException is thrown instead of
                constructing an Atom object using an unavailable
                Element reference.

                The exception message includes the unrecognized
                chemical element symbol and the external identifier
                associated with the chemical entity record.

                For example:

                Unknown atom symbol 'Xx' in record 12345.

                Including the external identifier allows the
                problematic atomic record to be associated with
                its corresponding chemical entity.

                If the repository successfully retrieves an
                Element object, that object is assigned to
                the variable named element.

                The ChemicalEntityMapper does not independently
                maintain a collection of chemical elements.

                It relies upon the supplied IElementRepository
                implementation to resolve chemical element symbols.
                */
                var element = elements.FindBySymbol(atom.Symbol) ?? throw new ArgumentException($"Unknown atom symbol '{atom.Symbol}' in record {dto.ExternalId}.");

                /*
                Constructs an Atom object belonging to the
                Domain layer using the information obtained
                from the current CatalogAtom.

                The Atom constructor receives three arguments:

                (i) atom.Id : Preserves the identifier associated with the individual atom inside the external catalog representation.
                (ii) element : Supplies the Element object retrieved from the element repository.
                (iii) atom.FormalCharge : Preserves the formal charge supplied by the external chemical catalog.

                Preserving the original atom identifier is
                particularly important because the CatalogBond
                records reference atoms using those identifiers.

                For example, consider the following atomic
                records associated with Water:

                CatalogAtom(1, "O", 0)
                CatalogAtom(2, "H", 0)
                CatalogAtom(3, "H", 0)

                The corresponding Domain Atom objects are
                constructed using the same atom identifiers.

                Therefore, the chemical bond records referencing
                atoms 1, 2, and 3 can subsequently be converted
                without requiring the atom identifiers to be
                reassigned.

                The formal charge is transferred directly from
                the CatalogAtom object.

                It is not independently calculated from the
                chemical element, valence electrons, or chemical
                bonds associated with the atom.

                The AddAtom() method adds the newly constructed
                Atom object to the MolecularGraph.

                Any additional validation performed during atom
                insertion depends upon the implementation of
                MolecularGraph.AddAtom().
                */
                graph.AddAtom(new Atom(atom.Id, element, atom.FormalCharge));
            }

            /*
            CHEMICAL BOND RECORD MAPPING

            After the atomic records have been converted into
            Atom objects, the chemical bond records can be
            converted into Bond objects.

            The ordering of these operations is important
            because chemical bonds reference the identifiers
            associated with their connected atoms.

            By constructing the atoms first, the corresponding
            vertices can already exist inside the MolecularGraph
            when its edges are subsequently added.

            Each CatalogBond contains four pieces of information:

            (i) Id : The identifier associated with the chemical bond.
            (ii) Atom1Id : The identifier associated with the first atom connected by the chemical bond.
            (iii) Atom2Id : The identifier associated with the second atom connected by the chemical bond.
            (iv) Order : The BondOrder associated with the chemical bond.

            For example, consider the following atomic records
            associated with Water:

            CatalogAtom(1, "O", 0)
            CatalogAtom(2, "H", 0)
            CatalogAtom(3, "H", 0)

            The corresponding chemical bond records may be
            represented as:

            CatalogBond(1, 1, 2, BondOrder.Single)
            CatalogBond(2, 1, 3, BondOrder.Single)

            The first chemical bond connects the oxygen atom
            having an ID of 1 to the hydrogen atom having
            an ID of 2.

            The second chemical bond connects the oxygen atom
            having an ID of 1 to the hydrogen atom having
            an ID of 3.

            The following loop converts every CatalogBond
            object supplied by the external chemical catalog
            into its corresponding Domain Bond object.
            */
            foreach (var bond in dto.Bonds)
            {
                /*
                Constructs a Bond object belonging to the
                Domain layer.

                The Bond constructor receives the following arguments:

                (i) bond.Id : Preserves the identifier associated with the chemical bond.
                (ii) bond.Atom1Id : Preserves the identifier associated with the first connected atom.
                (iii) bond.Atom2Id : Preserves the identifier associated with the second connected atom.
                (iv) bond.Order : Preserves the bond order supplied by the external chemical catalog.

                Unlike CatalogAtom, which stores the chemical
                element as a textual symbol, CatalogBond already
                uses the BondOrder enumeration belonging to
                the Domain layer.

                Therefore, no additional bond-order conversion
                is required by the current mapping operation.

                For example:

                CatalogBond(1, 1, 2, BondOrder.Double)

                can be converted into:

                Bond(1, 1, 2, BondOrder.Double)

                Both objects describe a double bond connecting
                the atoms having identifiers 1 and 2.

                The AddBond() method adds the newly constructed
                Bond object to the MolecularGraph.

                The ChemicalEntityMapper does not explicitly
                verify that the two referenced atom identifiers
                exist inside the graph before invoking AddBond().

                Any validation associated with nonexistent atom
                identifiers, duplicate bonds, or other graph
                consistency requirements depends upon the
                implementation of MolecularGraph.AddBond()
                and the Bond constructor.

                The mapping operation also does not independently
                determine whether the supplied bond order is
                chemically appropriate for the connected atoms.
                */
                graph.AddBond(new Bond(bond.Id, bond.Atom1Id, bond.Atom2Id, bond.Order));   
            }

            /*
            MOLECULE CONSTRUCTION

            After the supplied atomic and chemical bond records
            have been converted into their corresponding Domain
            objects, the MolecularGraph can be associated with
            a Molecule object.

            The Molecule constructor receives four arguments:

            (i) dto.ExternalId : The identifier associated with the chemical entity inside the external information source.
            (ii) dto.Name : The name associated with the chemical entity.
            (iii) identifiers : The collection of ChemicalIdentifier objects constructed earlier.
            (iv) graph : The MolecularGraph constructed from the supplied atomic and chemical bond records.

            The external identifier is used directly as the
            identifier supplied to the Molecule constructor.

            The mapping operation does not generate a separate
            internal identifier or combine the external identifier
            with an identifier associated with its information
            provider.

            Consequently, if different chemical information
            providers use identical external identifiers, the
            mapping operation does not independently distinguish
            those identifiers.

            The object initializer following the constructor
            invocation assigns additional properties associated
            with the resulting Molecule object.


            PROTEIN CLASSIFICATION

            Proteins are biological macromolecules composed of
            amino acid residues connected primarily through
            peptide bonds.

            Although proteins are macromolecules and biological
            polymers, the current Domain representation allows
            a protein to be represented using a Molecule object.

            The IsProtein property distinguishes a Molecule
            object representing a protein from an ordinary
            molecular record.

            The following Boolean expression:

            dto.EntityKind == CatalogEntityKind.Protein

            returns true when the external chemical catalog
            has classified the chemical entity as a Protein.

            Otherwise, the expression returns false.

            The resulting Boolean value is assigned to the
            IsProtein property associated with the newly
            constructed Molecule object.

            This operation does not independently examine the
            MolecularGraph for peptide bonds, amino acid residues,
            protein sequences, or other structural characteristics
            associated with proteins.

            It preserves the protein classification supplied
            by the external chemical catalog.


            SOURCE REFERENCE

            The SourceReference property is assigned using
            the corresponding SourceReference property
            associated with the ExternalChemicalEntityDto.

            This allows the resulting Molecule object to
            retain information concerning the origin of
            the external chemical entity record.

            If the external chemical catalog does not supply
            a source reference, the resulting SourceReference
            property can remain null.


            The constructed Molecule object is returned as
            a ChemicalEntity reference.

            This is possible because Molecule inherits from
            the ChemicalEntity base class.

            The resulting object retains the chemical
            identification information, molecular connectivity,
            protein classification, and source reference
            supplied through the mapping operation.

            However, the mapping operation does not independently
            compare the constructed MolecularGraph against the
            supplied chemical formula, SMILES notation, or
            InChI representation.

            Furthermore, if the supplied DTO contains no atomic
            or chemical bond records, the preceding loops do
            not populate the MolecularGraph.

            The current mapping method does not explicitly
            reject an empty molecular graph.

            Whether such a graph can be associated with a
            Molecule object depends upon any validation
            implemented by the corresponding Domain classes.
            */
            return new Molecule(dto.ExternalId, dto.Name, identifiers, graph)
            {
                IsProtein = dto.EntityKind == CatalogEntityKind.Protein,
                SourceReference = dto.SourceReference
            };
        }
    }
}