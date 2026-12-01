/*
STRUCTURE DATA FILE (SDF)

Chemical structure information can be represented using various file formats
designed to store the atoms, chemical bonds, molecular connectivity, and
additional properties associated with chemical entities.

One such file format is the Structure Data File (SDF).

The SDF format extends the MDL Molfile format by allowing molecular structure
information to be stored alongside additional chemical data.

An SDF record can contain information such as:

(i) The name or title associated with the chemical structure.
(ii) The number of atoms contained inside the molecular structure.
(iii) The number of chemical bonds connecting those atoms.
(iv) The chemical element symbol associated with each atom.
(v) The spatial coordinates associated with individual atoms.
(vi) The formal charges associated with individual atoms.
(vii) The bond orders associated with individual chemical bonds.
(viii) Additional chemical properties associated with the molecular structure.

An SDF file can contain multiple molecular structure records.

Individual records are separated using the following delimiter:

$$$$

Although the SDF format provides a standardized representation of chemical
structure information, the Compound Handbook internally represents chemical
entities using its own Domain objects.

Therefore, the information contained inside an SDF record must be extracted
and converted into a representation understood by the Compound Handbook.

This is why the SdfChemicalRecord class is being created.
*/

/*
OPEN BABEL

Open Babel is an open-source chemical informatics toolkit designed to
process, convert, and manipulate chemical structure information.

Different chemical information systems may represent the same chemical
structure using different file formats and textual representations.

For example, the chemical structure of Ethanol can be represented using:

Molecular Formula: C2H6O
SMILES: CCO
InChI: InChI=1S/C2H6O/c1-2-3/h3H,2H2,1H3

The molecular structure can also be represented using a Molfile containing
explicit atom records and bond records.

Open Babel provides computational operations for converting between many
of these chemical information representations.

The current implementation uses Open Babel to perform three conversions
associated with the supplied SDF record:

(i) Generate a Molfile representation containing explicitly represented hydrogen atoms.
(ii) Generate a canonical SMILES representation of the chemical structure.
(iii) Generate an InChI representation of the chemical structure.

These conversions are performed by invoking the external Open Babel
executable through the ChemistryCommand class.

The SdfChemicalRecord class does not independently implement the algorithms
responsible for canonical SMILES generation, InChI generation, or the
addition of explicit hydrogen atoms.

Instead, it delegates these operations to Open Babel and processes the
resulting chemical information.
*/

/*
MDL MOLFILE V2000 FORMAT

The MDL Molfile format provides a structured textual representation of
molecular information.

Two commonly encountered versions of the Molfile format are V2000 and V3000.

The current implementation specifically processes the V2000 format.

A V2000 Molfile generally contains the following sections:

(i) A three-line header containing descriptive information associated with the molecular structure.
(ii) A counts line specifying the number of atoms and bonds contained inside the molecular structure.
(iii) An atom block containing individual records associated with the atoms.
(iv) A bond block containing individual records associated with the chemical bonds.
(v) A properties block containing additional molecular information.
(vi) An M  END line indicating the end of the Molfile connection table.

The V2000 format uses fixed-width textual fields for many of its values.

This means that particular pieces of chemical information occupy
predefined character positions inside their corresponding lines.

For example, the first three characters of the counts line represent
the number of atoms.

The subsequent three characters represent the number of bonds.

Similarly, the chemical element symbol, isotope mass difference, and
charge code associated with an atom occupy predefined character
positions inside an atom record.

The SdfChemicalRecord class extracts these values using their
corresponding starting positions and field lengths.

The extracted information is subsequently used to construct CatalogAtom
and CatalogBond objects.
*/

/*
EXPLICIT AND IMPLICIT HYDROGEN ATOMS

Chemical structure representations frequently omit certain hydrogen atoms
when their presence can be inferred from the bonding environment
associated with other atoms.

Such hydrogen atoms are referred to as implicit hydrogen atoms.

For example, the SMILES representation of Ethanol is:

CCO

Although this representation explicitly contains two carbon symbols and
one oxygen symbol, the corresponding neutral Ethanol molecule contains
six hydrogen atoms.

The hydrogen atoms can be inferred according to the bonding and valence
conventions associated with the SMILES representation.

However, certain computational operations performed by the Compound
Handbook depend upon hydrogen atoms being explicitly represented inside
the molecular graph.

An explicit hydrogen atom is represented as an individual atom having
its own identifier and corresponding chemical bonds.

For example, a molecular graph containing all the atoms of Ethanol
would contain:

Number of Carbon Atoms = 2
Number of Hydrogen Atoms = 6
Number of Oxygen Atoms = 1

Total Number of Atoms = 9

The current implementation requests that Open Babel add explicit
hydrogen atoms when generating the Molfile representation.

This is accomplished using the -h command-line option.

The resulting atom collection can then be used to calculate the molecular
formula by directly counting the occurrences of each chemical element.

The Parse method itself does not infer missing hydrogen atoms from
chemical valence.

Therefore, the accuracy of the generated molecular formula depends
upon the supplied Molfile containing the complete intended atom
representation.
*/

/*
FORMAL CHARGE

Formal charge is a bookkeeping quantity associated with an individual
atom inside a chemical structure.

The formal charge assigned to an atom can be calculated using:

Formal Charge = V - N - B/2

where:

V = Number of valence electrons associated with the neutral isolated atom.
N = Number of nonbonding electrons assigned to the atom.
B = Number of bonding electrons associated with the atom.

The overall charge associated with a molecular entity can be determined
by calculating the sum of the formal charges associated with its atoms.

For example, the Ammonium ion contains a nitrogen atom having a formal
charge of +1 and four hydrogen atoms having formal charges of zero.

Consequently:

Overall Charge = (+1) + 0 + 0 + 0 + 0
Overall Charge = +1

The V2000 Molfile format provides multiple mechanisms through which
atomic charge information can be represented.

One mechanism uses a numerical charge code contained inside an atom
record.

Another mechanism uses an M  CHG property record containing explicit
atomic charge assignments.

The current implementation initially determines the formal charge
associated with each atom from its atom-block charge code.

When an M  CHG property record is encountered, the corresponding
formal charge assignments are updated using the information contained
inside that property record.

The implementation does not independently calculate formal charges
from the valence electrons and chemical bonds associated with an atom.

Instead, it retrieves the formal charge information supplied by the
external molecular structure representation.
*/

/*
MOLECULAR CONNECTIVITY AND GRAPH TRAVERSAL

A molecular structure can be represented computationally using a graph.

Within a molecular graph:

(i) Individual atoms are represented as vertices.
(ii) Chemical bonds connecting the atoms are represented as edges.
(iii) Chemical bond orders provide additional information associated with those edges.

A connected graph is a graph in which every vertex can be reached from
every other vertex through a sequence of connected edges.

For example, the molecular graph associated with Ethanol is connected
because every atom belongs to the same connected molecular structure.

However, a chemical structure file may also contain multiple disconnected
components.

Such components may represent separate molecules, counterions, solvated
species, or other disconnected chemical fragments.

The current implementation restricts its supported recognition scope
to molecular structures containing a single connected component.

To determine whether the supplied molecular structure satisfies this
requirement, the implementation constructs an adjacency representation
of the molecular connectivity.

An adjacency representation associates each atom with the collection
of atoms directly connected to it through chemical bonds.

The implementation subsequently performs a Depth-First Search (DFS)
using a Stack and a HashSet.

The Stack maintains the collection of atoms that must still be examined.

The HashSet maintains the collection of atoms that have already been
reached during the traversal operation.

Starting from the first atom, the traversal follows the available
chemical bonds until no additional atoms can be reached.

If the number of reached atoms equals the total number of atoms contained
inside the molecular structure, the molecular graph is connected.

Otherwise, the supplied molecular structure contains at least one
disconnected component and is rejected by the current implementation.
*/

/*
HILL SYSTEM OF CHEMICAL FORMULA REPRESENTATION

A molecular formula communicates the number of atoms of each chemical
element contained inside a molecular entity.

However, the same elemental composition can be written using different
element orderings.

For example, the following textual representations communicate the same
elemental composition:

C2H6O
H6C2O
OC2H6

A standardized ordering convention helps provide consistent textual
representations of chemical formulas.

The Hill system establishes the following element-ordering conventions:

(i) If carbon is present, carbon is written first.
(ii) If carbon is present and hydrogen is also present, hydrogen is written immediately after carbon.
(iii) All remaining chemical elements are written in alphabetical order according to their chemical element symbols.
(iv) If carbon is absent, all chemical elements are written in alphabetical order according to their chemical element symbols.

For example:

Ethanol: C2H6O
Glucose: C6H12O6
Chloromethane: CH3Cl
Water: H2O
Ammonia: H3N
Sodium Chloride: ClNa

Certain conventional chemical formulas, such as NH3 and NaCl, use
orderings that differ from the Hill system.

The Hill system provides a standardized ordering convention rather
than requiring every conventional chemical formula to be written
according to that convention.

The current implementation groups the explicitly represented atoms
according to their chemical element symbols.

The resulting groups are ordered according to the Hill system.

The number of atoms associated with each chemical element is then
appended to its corresponding chemical element symbol.

When only one atom of a particular element is present, the numerical
count of one is omitted.

The implementation additionally appends the overall molecular charge
when the sum of the atomic formal charges is nonzero.

For example:

Neutral Ethanol: C2H6O
Ammonium Ion: H4N^1+
Hydroxide Ion: HO^1-
Sulfate Ion: O4S^2-

The caret-based charge suffix is an additional textual convention
used by the Compound Handbook.

The Hill system itself establishes the ordering of the chemical
elements rather than the particular charge suffix used here.
*/

/*
SUPPORTED CHEMICAL STRUCTURE RECOGNITION SCOPE

The V2000 Molfile format can represent chemical information that is
not currently supported by the SdfChemicalRecord implementation.

The current implementation establishes several restrictions associated
with the chemical structures that it accepts.

These restrictions include:

(i) The supplied Molfile must identify itself as a V2000 Molfile.
(ii) The molecular structure must contain between one and 160 explicitly represented atoms.
(iii) The molecular structure must contain no more than 48 non-hydrogen atoms.
(iv) The molecular structure must contain a single connected component.
(v) The supported bond orders are Single, Double, and Triple.
(vi) Chemical bonds must connect two different existing atoms.
(vii) Multiple bond records connecting the same pair of atoms are not permitted.
(viii) Nonzero isotope mass differences and M  ISO isotope property records are rejected.
(ix) Radical charge codes and M  RAD radical property records are rejected.
(x) Atom symbols must satisfy the supported uppercase and lowercase ASCII letter pattern.
(xi) A nonempty SMILES representation must be supplied.
(xii) The supplied InChI representation must begin with the prefix InChI=.

These restrictions establish the subset of molecular structure
information that the current implementation attempts to process.

However, they do not constitute comprehensive chemical validation.

For example, an atom symbol satisfying the required textual pattern
does not necessarily represent an existing chemical element.

Similarly, a molecular graph containing supported bond orders and valid
bond endpoints does not necessarily satisfy the chemical valence
requirements associated with its atoms.

Additional validation may therefore be required when converting the
resulting catalog records into Domain objects.

Furthermore, the current implementation does not extract atomic
coordinates or stereochemical information from the Molfile.

Consequently, certain information contained inside the original
chemical structure representation may not be preserved inside the
resulting CatalogAtom and CatalogBond collections.
*/

using System.Globalization;
using CompoundHandbook.Domain;
using CompoundHandbook.Infrastructure.ChemicalData;

namespace CompoundHandbook.Infrastructure.OCSR;

/*
The following SdfChemicalRecord class provides operations associated
with converting external molecular structure information into
ExternalChemicalEntityDto objects.

The class is declared as static.

A static class cannot be instantiated through ordinary object
construction and can contain only static members.

The operations provided by SdfChemicalRecord do not require
instance-specific information.

All information required to perform the conversion and parsing
operations is supplied through their corresponding method parameters.

The class provides three primary operations:

(i) ConvertAsync : Coordinates the external Open Babel conversions and constructs the resulting external chemical entity record.
(ii) Parse : Extracts atomic and bonding information from a V2000 Molfile and constructs an ExternalChemicalEntityDto object.
(iii) Number : Extracts and converts fixed-width numerical fields contained inside V2000 Molfile records.

The ConvertAsync and Parse methods are publicly accessible.

The Number method is a private helper method used internally during
Molfile parsing.
*/
public static class SdfChemicalRecord
{
    /*
    The following ConvertAsync method coordinates the conversion of
    an SDF record into the external chemical entity representation
    used by the Compound Handbook.

    The method receives six parameters:

    (i) sdf : Contains the textual molecular structure information associated with the supplied SDF record.
    (ii) directory : Specifies the directory in which the temporary molecular structure file will be created.
    (iii) openBabel : Specifies the Open Babel executable that will perform the external chemical format conversions.
    (iv) identifier : Specifies the identifier that will be assigned to the resulting external chemical entity record.
    (v) name : Specifies the name that will be assigned to the resulting external chemical entity record.
    (vi) cancellationToken : Allows the asynchronous file-writing and external process operations to respond to cancellation requests.

    The return datatype of the method is:

    Task<ExternalChemicalEntityDto>

    This represents an asynchronous operation that produces an
    ExternalChemicalEntityDto object when it completes successfully.

    The method uses the async keyword because certain operations,
    such as writing the molecular structure file and executing
    Open Babel, are performed asynchronously.

    The method delegates the actual extraction of molecular
    information to the Parse method after the required external
    chemical format conversions have been completed.
    */
    public static async Task<ExternalChemicalEntityDto> ConvertAsync(string sdf, string directory,
        string openBabel, string identifier, string name, CancellationToken cancellationToken)
    {
        /*
        Constructs the filesystem path associated with the temporary
        SDF file.

        The Path.Combine() method combines the supplied directory
        path with the filename:

        molecule.sdf

        For example, if the supplied directory is:

        C:/Chemistry/TemporaryRecognition

        the resulting path would identify the molecule.sdf file
        contained inside that directory.

        The resulting filesystem path is assigned to the variable
        named file.

        The current operation does not create the directory itself.

        Therefore, the supplied directory is expected to exist before
        the subsequent file-writing operation is performed.

        Since the filename is fixed, multiple conversion operations
        using the same directory could attempt to write into the
        same file.
        */
        var file = Path.Combine(directory, "molecule.sdf");

        /*
        Writes the supplied molecular structure information into
        the temporary SDF file.

        The TrimEnd() method removes trailing whitespace from
        the supplied sdf string.

        This can include trailing spaces, carriage returns,
        line-feed characters, and other whitespace characters.

        The following string:

        "\n$$$$\n"

        contains a line-feed character, the SDF record delimiter,
        and another line-feed character.

        Appending this string places an SDF record delimiter
        after the supplied molecular structure information.

        The resulting textual information is written into the
        temporary molecule.sdf file using WriteAllTextAsync().

        The method receives three arguments:

        (i) file : Specifies the filesystem location where the SDF information must be written.
        (ii) sdf.TrimEnd() + "\n$$$$\n" : Provides the textual molecular structure information followed by the SDF record delimiter.
        (iii) cancellationToken : Allows the asynchronous file-writing operation to respond to cancellation requests.

        The await keyword waits asynchronously for the
        file-writing operation to complete before the
        subsequent Open Babel conversions are initiated.

        If the specified file already exists, WriteAllTextAsync()
        replaces its existing contents.

        The current implementation assumes that the supplied
        sdf string does not already contain an unwanted
        trailing SDF record delimiter.

        TrimEnd() removes whitespace but does not remove
        existing dollar-sign characters.

        Therefore, if the supplied string already ends with
        $$$$, another delimiter will still be appended.
        */
        await File.WriteAllTextAsync(file, sdf.TrimEnd() + "\n$$$$\n", cancellationToken);

        /*
        Invokes Open Babel to generate a Molfile representation
        of the supplied molecular structure.

        ChemistryCommand.RunAsync() is responsible for starting
        the external executable, retrieving its textual output,
        and managing the associated process execution.

        The following command-line arguments are supplied
        to the Open Babel executable:

        (i) file : Specifies the input SDF file containing the molecular structure.
        (ii) "-omol" : Requests that Open Babel generate output using the Molfile format.
        (iii) "-h" : Requests that Open Babel add explicit hydrogen atoms to the chemical structure.

        Explicit hydrogen representation is particularly
        important because the Parse method calculates the
        molecular formula by counting the atoms contained
        inside the resulting Molfile.

        The await keyword waits asynchronously for the
        external conversion operation to complete.

        The textual Standard Output produced by Open Babel
        is assigned to the variable named mol.

        The subsequent Parse method expects this output
        to contain a V2000 Molfile.

        However, the "-omol" option requests the Molfile
        output format without explicitly specifying the
        V2000 version in this command.

        If Open Babel produces an unsupported Molfile
        version, the subsequent parsing operation rejects it.
        */
        var mol = await ChemistryCommand.RunAsync(openBabel, directory, cancellationToken, file, "-omol", "-h");

        /*
        Invokes Open Babel to generate a canonical SMILES
        representation of the supplied molecular structure.

        SMILES is an abbreviation for Simplified Molecular
        Input Line Entry System.

        SMILES provides a textual representation of molecular
        structures using chemical element symbols and
        additional notation associated with chemical bonds,
        branching, ring closures, and other structural
        characteristics.

        A particular molecular structure can often be
        represented using multiple valid SMILES strings.

        For example, Ethanol can be represented using:

        CCO

        or:

        OCC

        Both representations describe the same molecular
        connectivity.

        Canonical SMILES generation attempts to produce a
        consistent SMILES representation according to the
        canonicalization algorithm used by the chemical
        informatics toolkit.

        Canonical SMILES representations generated by
        different toolkits are not necessarily identical.

        The following command-line arguments are supplied
        to Open Babel:

        (i) file : Specifies the input SDF file containing the molecular structure.
        (ii) "-ocan" : Requests the canonical SMILES output format.
        (iii) "-xn" : Requests that the molecule name or title be omitted from the SMILES output.

        The textual output produced by Open Babel is
        assigned to the variable named smiles.

        This conversion reads the original SDF file rather
        than the hydrogen-expanded Molfile stored in the
        variable named mol.
        */
        var smiles = await ChemistryCommand.RunAsync(openBabel, directory, cancellationToken, file, "-ocan", "-xn");

        /*
        Invokes Open Babel to generate an InChI representation
        of the supplied molecular structure.

        InChI is an abbreviation for International Chemical
        Identifier.

        InChI provides a standardized textual representation
        of chemical structure information.

        An InChI representation can contain different layers
        associated with information such as:

        (i) Chemical composition.
        (ii) Atomic connectivity.
        (iii) Hydrogen atom information.
        (iv) Charge and protonation information.
        (v) Stereochemical information.
        (vi) Isotopic information.

        The particular layers present depend upon the
        chemical structure being represented and the InChI
        generation configuration.

        For example, the standard InChI representation
        associated with Ethanol is:

        InChI=1S/C2H6O/c1-2-3/h3H,2H2,1H3

        The following command-line arguments are supplied
        to Open Babel:

        (i) file : Specifies the input SDF file containing the molecular structure.
        (ii) "-oinchi" : Requests the InChI output format.

        The textual output produced by Open Babel is
        assigned to the variable named inchi.

        Since each external conversion is awaited before
        the next conversion is initiated, the three Open
        Babel conversions are performed sequentially
        rather than concurrently.

        Each ChemistryCommand.RunAsync() invocation has
        its own process-execution deadline.

        Therefore, the individual process deadlines do
        not establish a single shared deadline for the
        complete ConvertAsync operation.
        */
        var inchi = await ChemistryCommand.RunAsync(openBabel, directory, cancellationToken, file, "-oinchi");

        /*
        Invokes the Parse method to extract the molecular
        structure information contained inside the
        generated Molfile.

        Before the SMILES representation is supplied
        to Parse, the following operations are performed:

        (i) Trim() removes leading and trailing whitespace from the textual SMILES output.
        (ii) Split('\t') separates the textual output wherever a horizontal tab character occurs.
        (iii) [0] retrieves the first portion of the resulting string array.

        Some chemical format conversion tools may place
        a molecular structure representation and its
        associated title in separate tab-delimited fields.

        Retrieving the first field allows the implementation
        to retain the initial SMILES representation while
        discarding any subsequent tab-delimited information.

        However, this operation does not independently
        guarantee that the output contains exactly one
        SMILES representation.

        The Trim() operation associated with inchi removes
        leading and trailing whitespace from the generated
        InChI output.

        The Parse method receives five arguments:

        (i) mol : Contains the generated Molfile representation.
        (ii) identifier : Specifies the identifier associated with the resulting external chemical entity.
        (iii) name : Specifies the name associated with the resulting external chemical entity.
        (iv) smiles.Trim().Split('\t')[0] : Provides the processed SMILES representation.
        (v) inchi.Trim() : Provides the processed InChI representation.

        The resulting ExternalChemicalEntityDto object is
        returned as the successful result associated with
        the asynchronous ConvertAsync operation.

        The current method does not independently delete
        the temporary molecule.sdf file.

        Management and cleanup of the supplied directory
        remain the responsibility of the calling component.
        */
        return Parse(mol, identifier, name, smiles.Trim().Split('\t')[0], inchi.Trim());
    }

    /*
    The following Parse method extracts molecular structure
    information from a V2000 Molfile.

    The method receives five parameters:

    (i) mol : Contains the textual V2000 Molfile representation that must be processed.
    (ii) identifier : Specifies the identifier associated with the resulting external chemical entity.
    (iii) name : Specifies the name associated with the resulting external chemical entity.
    (iv) smiles : Contains the SMILES representation associated with the molecular structure.
    (v) inchi : Contains the InChI representation associated with the molecular structure.

    The method performs the following operations:

    (i) Examines the Molfile header and version information.
    (ii) Extracts the number of atoms and bonds from the counts line.
    (iii) Extracts chemical element symbols and formal charges from the atom block.
    (iv) Extracts molecular connectivity and bond orders from the bond block.
    (v) Processes supported additional atomic charge information.
    (vi) Determines whether the molecular structure contains a single connected component.
    (vii) Examines the structure against the supported recognition restrictions.
    (viii) Generates a molecular formula using the Hill element-ordering convention.
    (ix) Calculates the overall charge associated with the molecular structure.
    (x) Constructs the resulting ExternalChemicalEntityDto object.

    Unlike ConvertAsync, the Parse method does not perform
    asynchronous file or external process operations.

    It processes textual information that has already been
    supplied to the method.
    */
    public static ExternalChemicalEntityDto Parse(string mol, string identifier, string name, string smiles, string inchi)
    {
        /*
        MOLFILE LINE NORMALIZATION

        Text files created on different operating systems may
        use different character sequences to represent the
        termination of individual lines.

        For example:

        Windows Line Ending: \r\n
        Unix-like Line Ending: \n

        The following operation:

        mol.Replace("\r", "")

        removes carriage-return characters from the supplied
        Molfile string.

        Consequently, ordinary Windows-style line endings
        are converted into line-feed-only line endings.

        The subsequent Split('\n') operation separates the
        textual Molfile representation into individual lines.

        The resulting string array is assigned to the
        variable named lines.

        Each element of the array represents a line contained
        inside the normalized Molfile representation.

        Since C# arrays use zero-based indexing:

        lines[0] represents the first line.
        lines[1] represents the second line.
        lines[2] represents the third line.
        lines[3] represents the fourth line.

        The fourth line of a V2000 Molfile is expected to
        contain the counts information.

        The normalization operation supports ordinary LF
        and CRLF line endings.

        It does not correctly separate a file that uses
        carriage-return characters alone as line separators,
        because those characters are removed rather than
        converted into line-feed characters.
        */
        var lines = mol.Replace("\r", "").Split('\n');

        /*
        MOLFILE VERSION VALIDATION

        Determines whether the supplied textual information
        contains the minimum expected number of lines and
        identifies itself as a V2000 Molfile.

        The following condition:

        lines.Length < 5

        determines whether the supplied textual information
        contains fewer than five array elements.

        The following condition:

        !lines[3].EndsWith("V2000", StringComparison.Ordinal)

        determines whether the fourth line fails to end
        with the exact textual sequence V2000.

        StringComparison.Ordinal performs a case-sensitive
        ordinal comparison without applying culture-specific
        linguistic comparison rules.

        The logical OR operator combines these conditions.

        C# evaluates the logical OR operator using
        short-circuit evaluation.

        If lines.Length is less than five, the first
        condition evaluates to true and the second
        condition does not need to be evaluated.

        This prevents the implementation from attempting
        to access lines[3] when the supplied array does
        not contain enough elements.

        If either condition is satisfied, an
        InvalidDataException is thrown.

        The current implementation requires V2000 to
        occur at the exact end of the counts line.

        Therefore, a counts line containing trailing
        whitespace after V2000 may also be rejected.

        This operation examines the expected version
        marker but does not independently validate every
        field contained inside the counts line.
        */
        if (lines.Length < 5 || !lines[3].EndsWith("V2000", StringComparison.Ordinal))
        {
            throw new InvalidDataException("A V2000 molecule is required.");
        }

        /*
        ATOM AND BOND COUNTS

        The counts line associated with a V2000 Molfile
        contains fixed-width numerical fields describing
        the molecular structure.

        The first three characters represent the number
        of atoms.

        The subsequent three characters represent the
        number of bonds.

        The Number() helper method receives three arguments:

        (i) The string containing the fixed-width numerical field.
        (ii) The zero-based starting character position associated with the numerical field.
        (iii) The number of characters occupied by the numerical field.

        The following operation extracts the first
        three characters of the counts line and converts
        them into an integer.

        For example, a field containing "  9" represents
        a numerical atom count of nine.
        */
        int atomsCount = Number(lines[3], 0, 3);

        /*
        Extracts the three-character bond-count field
        beginning at character index 3.

        Since the atom-count field occupies character
        indices 0, 1, and 2, the bond-count field
        occupies character indices 3, 4, and 5.

        The resulting integer is assigned to the
        variable named bondsCount.
        */
        int bondsCount = Number(lines[3], 3, 3);

        /*
        Determines whether the extracted atom and bond
        counts satisfy the supported molecular structure
        size requirements.

        The following relational pattern:

        atomsCount is < 1 or > 160

        matches an atom count that is less than one
        or greater than 160.

        Consequently, the accepted atom-count range is:

        Minimum Atom Count = 1
        Maximum Atom Count = 160

        The following condition:

        bondsCount < 0

        rejects negative bond counts.

        A bond count of zero is permitted at this stage.

        This allows a structure containing a single atom
        and no chemical bonds to satisfy the count
        requirements.

        The following expression:

        4 + atomsCount + bondsCount

        represents the zero-based position immediately
        following the expected atom and bond blocks.

        The first four lines contain the three-line
        header and the counts line.

        The subsequent atomsCount lines contain the
        atom records.

        The subsequent bondsCount lines contain the
        bond records.

        The following condition:

        lines.Length <= 4 + atomsCount + bondsCount

        rejects a textual representation that does not
        contain at least one array element following
        the expected atom and bond records.

        For example, suppose:

        Number of Atoms = 9
        Number of Bonds = 8

        The atom and bond records occupy 17 lines
        following the first four header and counts lines.

        The first array index following those records
        is therefore:

        4 + 9 + 8 = 21

        The lines array must contain more than 21
        elements for the condition to be satisfied.

        However, this check does not independently
        establish that the subsequent line contains
        the required M  END termination marker.

        It only examines whether sufficient array
        elements exist.

        If any of the specified restrictions are
        violated, an InvalidDataException is thrown.
        */
        if (atomsCount is < 1 or > 160 || bondsCount < 0 || lines.Length <= 4 + atomsCount + bondsCount)
        {
            throw new InvalidDataException("The molecule is outside the supported size limits.");
        }

        /*
        ATOM BLOCK PROCESSING

        Constructs an array capable of storing the
        CatalogAtom objects associated with the supplied
        molecular structure.

        The length of the array is determined by the
        atom count extracted from the Molfile counts line.

        For example, if atomsCount is equal to nine,
        the array contains nine positions.

        Each position will subsequently be assigned a
        CatalogAtom object constructed from its
        corresponding Molfile atom record.
        */
        var atoms = new CatalogAtom[atomsCount];

        /*
        Iterates through the expected atom records
        contained inside the V2000 Molfile.

        The variable named i represents the zero-based
        array index associated with the atom currently
        being processed.

        The iteration begins with i equal to zero and
        continues until every position inside the atoms
        array has been assigned.
        */
        for (int i = 0; i < atoms.Length; i++)
        {
            /*
            Retrieves the Molfile line associated with
            the atom currently being processed.

            The atom block begins immediately after
            the counts line.

            Since the counts line occupies array
            index 3, the first atom record occupies
            array index 4.

            Consequently, the expression:

            4 + i

            identifies the line associated with the
            current atom.

            For example:

            i = 0 : Retrieve lines[4].
            i = 1 : Retrieve lines[5].
            i = 2 : Retrieve lines[6].

            The retrieved textual atom record is
            assigned to the variable named line.
            */
            string line = lines[4 + i];

            /*
            Extracts the chemical element symbol from
            the current V2000 atom record.

            A V2000 atom record contains coordinate
            information followed by a fixed-width
            field representing the atom symbol.

            The atom-symbol field occupies columns
            32 through 34 when using one-based
            character numbering.

            Since C# uses zero-based indexing, the
            corresponding starting index is 31.

            The following operation:

            line.Substring(31, 3)

            retrieves three characters beginning at
            character index 31.

            The subsequent Trim() operation removes
            leading and trailing whitespace from
            the extracted field.

            For example:

            "C  " becomes "C".
            "Cl " becomes "Cl".
            "Na " becomes "Na".

            The resulting chemical element symbol is
            assigned to the variable named symbol.

            The current implementation does not extract
            the X, Y, and Z coordinates contained
            inside the preceding coordinate fields.

            Therefore, the original atomic positioning
            information is not preserved by this parser.

            If the supplied atom record is too short
            to contain the expected field, Substring()
            may throw an ArgumentOutOfRangeException.
            */
            string symbol = line.Substring(31, 3).Trim();

            /*
            Extracts the isotope mass-difference field
            associated with the current atom record.

            The mass-difference field occupies columns
            35 and 36 of the V2000 atom record.

            Consequently, the corresponding zero-based
            starting index is 34 and the field length
            is two characters.

            A nonzero mass-difference value can represent
            an isotopic mass difference relative to
            the reference isotope associated with
            the specified element.

            The current implementation does not
            support nonzero isotope mass differences.

            The extracted integer is assigned to
            the variable named massDifference.

            Additional isotope information can also
            be represented through M  ISO property
            records, which are examined separately.
            */
            int massDifference = Number(line, 34, 2);

            /*
            Extracts the numerical charge code
            associated with the current atom record.

            The charge-code field occupies columns
            37 through 39 of a V2000 atom record.

            Consequently, the corresponding zero-based
            starting index is 36 and the field length
            is three characters.

            The V2000 charge-code convention uses
            the following numerical representations:

            (i) Charge Code 0 : No charge specified in the atom-block charge field.
            (ii) Charge Code 1 : Formal charge of +3.
            (iii) Charge Code 2 : Formal charge of +2.
            (iv) Charge Code 3 : Formal charge of +1.
            (v) Charge Code 4 : Doublet radical representation.
            (vi) Charge Code 5 : Formal charge of -1.
            (vii) Charge Code 6 : Formal charge of -2.
            (viii) Charge Code 7 : Formal charge of -3.

            The numerical charge code is not itself
            the formal charge associated with the atom.

            For example, a charge code of 3 represents
            a formal charge of +1 rather than +3.

            The extracted charge code is assigned to
            the variable named code.
            */
            int code = Number(line, 36, 3);

            /*
            ATOM RECORD VALIDATION

            Determines whether the extracted atomic
            information satisfies the supported
            representation requirements.

            The following condition:

            massDifference != 0

            rejects atom records containing nonzero
            isotope mass differences.

            The following pattern:

            code is < 0 or 4 or > 7

            rejects charge codes that are negative,
            equal to four, or greater than seven.

            Charge code four is specifically rejected
            because it represents a radical condition
            that is not supported by this implementation.

            The following pattern:

            symbol.Length is < 1 or > 2

            requires the extracted symbol to contain
            either one or two characters.

            The following condition:

            !char.IsAsciiLetterUpper(symbol[0])

            requires the first character to be an
            uppercase ASCII letter.

            The following condition:

            symbol.Length == 2 && !char.IsAsciiLetterLower(symbol[1])

            requires the second character, when present,
            to be a lowercase ASCII letter.

            For example:

            C : Satisfies the symbol pattern.
            O : Satisfies the symbol pattern.
            Cl : Satisfies the symbol pattern.
            Na : Satisfies the symbol pattern.
            CL : Does not satisfy the symbol pattern.
            cl : Does not satisfy the symbol pattern.
            * : Does not satisfy the symbol pattern.

            Short-circuit evaluation prevents the
            implementation from accessing symbol[0]
            when the symbol is empty.

            Similarly, the logical AND operator prevents
            symbol[1] from being examined unless the
            symbol contains exactly two characters.

            These conditions reject certain unsupported
            query-atom representations.

            However, the textual symbol pattern does
            not establish that the symbol corresponds
            to a recognized chemical element.

            For example, Xx satisfies the required
            uppercase and lowercase character pattern
            despite not being an official element symbol.

            Similarly, certain special Molfile atom
            symbols can satisfy the same textual pattern.

            Verification against the Compound Handbook's
            element repository is performed separately
            when the external record is mapped into
            Domain objects.

            If any of the specified conditions are
            satisfied, an InvalidDataException is thrown.
            */
            if (massDifference != 0 || code is < 0 or 4 or > 7 ||
                symbol.Length is < 1 or > 2 || !char.IsAsciiLetterUpper(symbol[0]) ||
                symbol.Length == 2 && !char.IsAsciiLetterLower(symbol[1]))
            {
                throw new InvalidDataException("Isotopes, radicals and query atoms are unsupported.");
            }

            /*
            Constructs the CatalogAtom object associated
            with the currently processed atom record.

            The constructor receives three arguments:

            (i) i + 1 : Provides the one-based identifier associated with the atom.
            (ii) symbol : Provides the chemical element symbol associated with the atom.
            (iii) code == 0 ? 0 : 4 - code : Converts the supported V2000 charge code into its corresponding formal charge.

            Although the atoms array uses zero-based
            indexing, the V2000 bond records identify
            atoms using one-based atom numbers.

            Consequently, the first CatalogAtom is
            assigned an identifier of one rather than zero.

            This preserves consistency between the
            atom identifiers and the atom numbers
            referenced by the subsequent bond records.

            The conditional expression associated with
            the formal charge performs the following
            operations:

            (i) Assign a formal charge of zero when the V2000 charge code is zero.
            (ii) Otherwise, calculate the formal charge by subtracting the charge code from four.

            For example:

            Charge Code = 1
            Formal Charge = 4 - 1 = +3

            Charge Code = 3
            Formal Charge = 4 - 3 = +1

            Charge Code = 5
            Formal Charge = 4 - 5 = -1

            Charge Code = 7
            Formal Charge = 4 - 7 = -3

            Charge code zero requires separate handling
            because substituting zero directly into
            the expression 4 - code would incorrectly
            produce a formal charge of +4.

            The resulting CatalogAtom object is assigned
            to the corresponding position inside the
            atoms array.

            The formal charge assigned here may
            subsequently be updated if an M  CHG
            property record specifies another charge
            for the same atom.
            */
            atoms[i] = new(i + 1, symbol, code == 0 ? 0 : 4 - code);
        }

        /*
        BOND BLOCK PROCESSING

        Constructs an array capable of storing the
        CatalogBond objects associated with the supplied
        molecular structure.

        The length of the array is determined by the
        bond count extracted from the Molfile counts line.

        Each position will subsequently contain a
        CatalogBond object describing the connectivity
        and bond order associated with an individual
        chemical bond.
        */
        var bonds = new CatalogBond[bondsCount];

        /*
        Constructs an adjacency representation of the
        molecular connectivity.

        The Enumerable.Range() method generates a
        sequence of consecutive integer values.

        The following expression:

        Enumerable.Range(0, atomsCount)

        generates atomsCount integer values beginning
        with zero.

        For example, if atomsCount is equal to four,
        the generated sequence contains:

        0, 1, 2, 3

        The subsequent Select() operation transforms
        each integer into a newly constructed List<int>.

        The underscore used as the lambda parameter
        indicates that the generated integer value
        is not needed during this transformation.

        Each invocation of the lambda expression
        constructs a separate List<int> object.

        The ToArray() operation evaluates the sequence
        and stores the resulting lists inside an array.

        Consequently, neighbors is an array containing
        one independent integer list for each atom.

        Each list will contain the zero-based indices
        associated with the atoms directly connected
        to its corresponding atom.

        For example, if atom index 0 is connected
        to atom indices 1 and 2, its adjacency list
        will contain the values 1 and 2.

        The adjacency representation will subsequently
        be used for two purposes:

        (i) Detecting duplicate chemical bond records connecting the same pair of atoms.
        (ii) Performing graph traversal to determine whether the molecular structure is connected.
        */
        var neighbors = Enumerable.Range(0, atomsCount).Select(_ => new List<int>()).ToArray();

        /*
        Iterates through the expected bond records
        contained inside the V2000 Molfile.

        The variable named i represents the zero-based
        index associated with the bond currently
        being processed.
        */
        for (int i = 0; i < bonds.Length; i++)
        {
            /*
            Retrieves the Molfile line associated with
            the currently processed chemical bond.

            The bond block begins immediately after
            the atom block.

            The first four lines contain the header
            and counts information.

            The subsequent atomsCount lines contain
            the atom records.

            Therefore, the expression:

            4 + atomsCount + i

            determines the array index associated
            with the current bond record.

            For example, if the molecular structure
            contains nine atoms, the first bond
            record is located at:

            4 + 9 + 0 = 13

            The retrieved bond record is assigned
            to the variable named line.
            */
            string line = lines[4 + atomsCount + i];

            /*
            Extracts the first atom number associated
            with the current chemical bond.

            The first three characters of a V2000
            bond record represent the first atom
            number.

            The extracted value uses the one-based
            atom-numbering convention associated
            with the Molfile format.
            */
            int a = Number(line, 0, 3);

            /*
            Extracts the second atom number associated
            with the current chemical bond.

            The subsequent three characters of the
            bond record represent the second atom
            number.

            Together, the variables a and b identify
            the two atoms connected by the current
            chemical bond.
            */
            int b = Number(line, 3, 3);

            /*
            Extracts and converts the numerical bond
            type associated with the current chemical
            bond.

            The bond-type field occupies the third
            three-character numerical field inside
            a V2000 bond record.

            Consequently, its zero-based starting
            index is six and its field length is three.

            The extracted numerical value is examined
            using a switch expression.

            The current implementation supports the
            following V2000 bond-type representations:

            (i) Bond Type 1 : A single chemical bond represented using BondOrder.Single.
            (ii) Bond Type 2 : A double chemical bond represented using BondOrder.Double.
            (iii) Bond Type 3 : A triple chemical bond represented using BondOrder.Triple.

            The underscore represents the default
            pattern associated with the switch
            expression.

            Any numerical bond type that does not
            match one of the supported values causes
            an InvalidDataException to be thrown.

            For example, the V2000 bond-type value
            of four represents an aromatic bond.

            Although the Compound Handbook contains
            a BondOrder.Aromatic enumeration value,
            this particular parser does not accept
            the V2000 aromatic bond-type representation.

            Aromatic molecular structures can still
            be accepted when their Molfile
            representations use supported alternating
            single and double bonds.

            The resulting BondOrder enumeration value
            is assigned to the variable named order.

            The current implementation does not extract
            the stereochemical bond information that
            may be contained in additional fields of
            the V2000 bond record.
            */
            var order = Number(line, 6, 3) switch
            {
                1 => BondOrder.Single,
                2 => BondOrder.Double,
                3 => BondOrder.Triple,
                _ => throw new InvalidDataException("Unsupported bond order.")
            };

            /*
            BOND ENDPOINT VALIDATION

            Determines whether the two atom numbers
            associated with the current chemical bond
            satisfy the supported connectivity
            requirements.

            The following conditions:

            a < 1 || a > atomsCount

            determine whether the first atom number
            falls outside the valid one-based atom
            numbering range.

            Similarly:

            b < 1 || b > atomsCount

            determine whether the second atom number
            falls outside that range.

            The following condition:

            a == b

            rejects a chemical bond that connects
            an atom to itself.

            Such a connection would be represented
            as a self-loop in graph terminology.

            The following condition:

            neighbors[a - 1].Contains(b - 1)

            determines whether the two atoms are
            already connected by a previously
            processed bond record.

            Since the atom numbers associated with
            the Molfile use one-based indexing,
            subtracting one converts them into
            the corresponding zero-based adjacency
            array indices.

            For example:

            Molfile Atom Number = 1
            Adjacency Array Index = 0

            Molfile Atom Number = 5
            Adjacency Array Index = 4

            Because the adjacency representation is
            updated in both directions, a duplicate
            connection can be detected regardless
            of the order in which its atom numbers
            are supplied.

            For example, if a previously processed
            bond connects atom 2 to atom 5, a
            subsequent bond connecting atom 5 to
            atom 2 is also rejected.

            A double or triple bond is represented
            by a single bond record having the
            corresponding bond order rather than
            multiple separate bond records connecting
            the same pair of atoms.

            The logical OR operator performs
            short-circuit evaluation.

            Therefore, the adjacency array is not
            accessed when an earlier condition
            has already identified an invalid
            atom number.

            If any of the specified connectivity
            restrictions are violated, an
            InvalidDataException is thrown.
            */
            if (a < 1 || a > atomsCount || b < 1 || b > atomsCount || a == b || neighbors[a - 1].Contains(b - 1))
            {
                throw new InvalidDataException("Invalid bond endpoints.");
            }

            /*
            Updates the adjacency list associated
            with the first atom.

            The value b - 1 represents the zero-based
            index associated with the second atom.

            Adding this value to neighbors[a - 1]
            records that the first atom is directly
            connected to the second atom.
            */
            neighbors[a - 1].Add(b - 1);

            /*
            Updates the adjacency list associated
            with the second atom.

            The value a - 1 represents the zero-based
            index associated with the first atom.

            Chemical connectivity is represented here
            using an undirected graph.

            Consequently, the adjacency information
            must be recorded in both directions.

            If atom A is connected to atom B, atom B
            must also be recognized as connected to
            atom A.

            These two adjacency-list updates establish
            that bidirectional connectivity.
            */
            neighbors[b - 1].Add(a - 1);

            /*
            Constructs the CatalogBond object associated
            with the currently processed bond record.

            The constructor receives four arguments:

            (i) i + 1 : Provides the one-based identifier associated with the chemical bond.
            (ii) a : Provides the identifier associated with the first connected atom.
            (iii) b : Provides the identifier associated with the second connected atom.
            (iv) order : Provides the BondOrder enumeration value associated with the chemical bond.

            The atom identifiers stored inside the
            CatalogBond object retain their original
            one-based numbering.

            Only the internal adjacency representation
            uses zero-based atom indices.

            This maintains consistency between the
            identifiers assigned to CatalogAtom
            objects and the atom identifiers referenced
            by CatalogBond objects.

            The resulting CatalogBond object is
            assigned to the corresponding position
            inside the bonds array.
            */
            bonds[i] = new(i + 1, a, b, order);
        }

        /*
        MOLFILE PROPERTIES BLOCK

        Examines the additional molecular property
        records contained after the atom and bond
        blocks of the V2000 Molfile.

        The following expression:

        lines.Skip(4 + atomsCount + bondsCount)

        skips the three-line header, counts line,
        atom records, and bond records.

        The resulting sequence begins at the first
        line immediately following the bond block.

        The subsequent TakeWhile() operation retrieves
        elements from that sequence while the supplied
        condition remains true.

        The condition:

        line != "M  END"

        allows property records to be examined until
        the exact M  END termination marker is
        encountered.

        The termination marker itself is not included
        in the resulting sequence.

        The foreach loop processes each line contained
        inside that sequence.

        If an exact M  END marker is not encountered,
        TakeWhile() continues processing the remaining
        lines until the sequence is exhausted.

        Consequently, this operation does not
        independently require the presence of a valid
        M  END termination marker.

        The current implementation recognizes only
        certain property-record types.

        Other property records are not interpreted
        by this loop.
        */
        foreach (var line in lines.Skip(4 + atomsCount + bondsCount).TakeWhile(line => line != "M  END"))
        {
            /*
            ISOTOPE AND RADICAL PROPERTY RECORDS

            Determines whether the current property
            record begins with either of the following
            identifiers:

            M  ISO
            M  RAD

            The M  ISO property record can specify
            isotopic mass information associated with
            individual atoms.

            For example, it can specify that a
            particular carbon atom represents
            Carbon-13 rather than an unspecified
            isotopic composition.

            The M  RAD property record can specify
            radical information associated with
            individual atoms.

            A radical species contains one or more
            unpaired electrons.

            The current implementation does not
            preserve isotopic mass information or
            radical-state information inside the
            CatalogAtom representation.

            Consequently, molecular structures
            containing either of these property
            record types are rejected.

            The implementation rejects the presence
            of these record prefixes without
            independently examining their individual
            property values.
            */
            if (line.StartsWith("M  ISO") || line.StartsWith("M  RAD"))
            {
                throw new InvalidDataException("Isotopes and radicals are unsupported.");
            }

            /*
            EXPLICIT ATOMIC CHARGE PROPERTY RECORDS

            Determines whether the current property
            record begins with the M  CHG identifier.

            An M  CHG record provides explicit formal
            charge assignments associated with
            particular atoms.

            For example:

            M  CHG  2   1   1   5  -1

            This property record contains two atomic
            charge assignments.

            Atom Number 1 has a formal charge of +1.

            Atom Number 5 has a formal charge of -1.

            These assignments can provide charge
            information independently of the charge
            codes contained inside the atom block.

            The current implementation updates the
            corresponding CatalogAtom objects when
            such charge property records are encountered.
            */
            if (line.StartsWith("M  CHG"))
            {
                /*
                Separates the textual charge property
                record into individual space-delimited
                fields.

                The Split() method uses the space
                character as the field separator.

                StringSplitOptions.RemoveEmptyEntries
                removes empty strings that would
                otherwise be produced by consecutive
                space characters.

                For example, the following record:

                M  CHG  2   1   1   5  -1

                produces the following array elements:

                parts[0] = "M"
                parts[1] = "CHG"
                parts[2] = "2"
                parts[3] = "1"
                parts[4] = "1"
                parts[5] = "5"
                parts[6] = "-1"

                The resulting string array is assigned
                to the variable named parts.

                This operation uses space characters
                specifically rather than treating every
                possible whitespace character as a
                field separator.
                */
                var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                /*
                Retrieves the number of atomic charge
                assignments contained inside the
                current M  CHG property record.

                The third element of the parts array
                contains the declared entry count.

                The int.Parse() method converts the
                textual numerical representation into
                an integer.

                CultureInfo.InvariantCulture establishes
                culture-independent numerical parsing.

                For the example property record,
                entries is assigned the value two.

                The current implementation does not
                explicitly validate whether the parts
                array contains enough elements to
                represent the declared number of
                charge assignments.
                */
                var entries = int.Parse(parts[2], CultureInfo.InvariantCulture);

                /*
                Iterates through the atomic charge
                assignments contained inside the
                current property record.

                Each assignment consists of two
                numerical fields:

                (i) The one-based atom number identifying the atom whose formal charge must be updated.
                (ii) The signed integer representing the formal charge associated with that atom.

                The variable named i identifies the
                charge assignment currently being
                processed.
                */
                for (int i = 0; i < entries; i++)
                {
                    /*
                    Extracts the atom number associated
                    with the current charge assignment.

                    The first charge assignment begins
                    at array index 3.

                    Each subsequent charge assignment
                    occupies two array positions.

                    Therefore, the expression:

                    3 + i * 2

                    identifies the array position
                    containing the atom number
                    associated with the current
                    charge assignment.

                    For example:

                    i = 0 : Retrieve parts[3].
                    i = 1 : Retrieve parts[5].
                    i = 2 : Retrieve parts[7].

                    The extracted textual atom number
                    is converted into an integer
                    using int.Parse().

                    Subtracting one converts the
                    one-based Molfile atom number
                    into the corresponding zero-based
                    atoms array index.

                    The resulting index is assigned
                    to the variable named atom.

                    Unlike the preceding bond endpoint
                    validation, this operation does not
                    explicitly verify whether the
                    resulting atom index falls within
                    the bounds of the atoms array.
                    */
                    int atom = int.Parse(parts[3 + i * 2], CultureInfo.InvariantCulture) - 1;

                    /*
                    Updates the formal charge associated
                    with the specified CatalogAtom.

                    The expression:

                    4 + i * 2

                    identifies the array position
                    containing the formal charge
                    associated with the current
                    charge assignment.

                    For example:

                    i = 0 : Retrieve parts[4].
                    i = 1 : Retrieve parts[6].
                    i = 2 : Retrieve parts[8].

                    The extracted textual charge is
                    converted into an integer using
                    culture-independent numerical parsing.

                    Unlike the atom-block charge code,
                    the numerical value contained inside
                    an M  CHG property record directly
                    represents the formal charge.

                    Therefore, the expression 4 - code
                    is not required here.

                    CatalogAtom is implemented as a
                    record class.

                    The C# with expression creates a
                    copy of the existing record while
                    allowing specified properties to
                    receive different values.

                    The following expression:

                    atoms[atom] with { FormalCharge = ... }

                    constructs a new CatalogAtom
                    representation containing the
                    existing atom identifier and
                    chemical element symbol but
                    with an updated FormalCharge value.

                    The resulting record is assigned
                    back into the corresponding
                    position inside the atoms array.

                    This replaces the previously
                    stored CatalogAtom reference.

                    If multiple processed property
                    records assign different charges
                    to the same atom, the last
                    processed assignment determines
                    the resulting formal charge.

                    The current implementation does
                    not explicitly validate the
                    permitted numerical range of the
                    formal charge supplied through
                    the M  CHG property record.

                    It also does not reset the
                    atom-block charges of atoms that
                    are not explicitly listed inside
                    an M  CHG record.
                    */
                    atoms[atom] = atoms[atom] with { FormalCharge = int.Parse(parts[4 + i * 2], CultureInfo.InvariantCulture) };
                }
            }
        }

        /*
        MOLECULAR GRAPH CONNECTIVITY VALIDATION

        Constructs a HashSet<int> that will maintain
        the zero-based indices associated with atoms
        reached during the graph traversal operation.

        A HashSet represents a collection in which
        duplicate values are not stored.

        This is useful when traversing molecular
        structures because an atom may be reachable
        through multiple chemical bonds.

        For example, molecular ring structures
        provide multiple possible traversal paths
        between certain atoms.

        Maintaining a collection of previously reached
        atoms prevents those atoms from being repeatedly
        expanded during the traversal operation.
        */
        var reached = new HashSet<int>();

        /*
        Constructs a Stack<int> that will maintain
        the atom indices awaiting examination.

        A Stack follows the Last-In, First-Out
        (LIFO) principle.

        This means that the most recently inserted
        element is the first element retrieved
        during a removal operation.

        The Stack provides the data structure
        required to perform an iterative
        Depth-First Search of the molecular graph.

        An iterative traversal uses an explicitly
        constructed Stack rather than relying upon
        recursive method calls.
        */
        var pending = new Stack<int>();

        /*
        Inserts the first atom index into the
        traversal Stack.

        The following operation:

        pending.Push(0)

        places the zero-based index of the first
        atom inside the Stack.

        The first atom provides the starting point
        associated with the connectivity examination.

        Since the preceding atom-count validation
        requires at least one atom, atom index zero
        is expected to exist.

        The traversal will attempt to reach every
        other atom by following the chemical
        connectivity stored inside the adjacency
        representation.
        */
        pending.Push(0);

        /*
        Repeatedly retrieves atom indices from the
        traversal Stack.

        The TryPop() method attempts to remove
        the element located at the top of the Stack.

        The method returns a Boolean value indicating
        whether an element was successfully retrieved.

        The following declaration:

        out int atom

        declares an integer variable through which
        the retrieved atom index is returned.

        If the Stack contains an element, TryPop()
        returns true and the retrieved atom index
        is assigned to the variable named atom.

        If the Stack is empty, TryPop() returns false.

        Consequently, the while loop continues until
        no additional atom indices remain inside
        the traversal Stack.
        */
        while (pending.TryPop(out int atom))
        {
            /*
            Attempts to add the currently retrieved
            atom index to the reached HashSet.

            The Add() method associated with HashSet
            returns a Boolean value indicating
            whether the supplied value was newly
            inserted into the collection.

            A value of true indicates that the atom
            has not previously been reached.

            A value of false indicates that the atom
            index is already contained inside the
            reached collection.

            Consequently, the body of the following
            if statement is executed only when the
            currently retrieved atom is encountered
            for the first time.

            This prevents the adjacency information
            associated with the same atom from
            being expanded repeatedly.

            Without this restriction, the traversal
            could repeatedly follow chemical bonds
            between previously examined atoms.
            */
            if (reached.Add(atom))
            {
                /*
                Iterates through the adjacency list
                associated with the currently
                examined atom.

                Each element of neighbors[atom]
                represents the zero-based index
                associated with an atom directly
                connected to the current atom
                through a chemical bond.

                The variable named neighbor
                represents the connected atom
                currently being processed.
                */
                foreach (int neighbor in neighbors[atom])
                {
                    /*
                    Inserts the connected atom
                    index into the traversal Stack.

                    The newly inserted atom will
                    subsequently be retrieved by
                    the TryPop() operation.

                    The current implementation
                    does not examine whether the
                    connected atom has already
                    been reached before inserting
                    it into the Stack.

                    Consequently, the same atom
                    index may be inserted into
                    the Stack multiple times.

                    However, the reached.Add()
                    operation ensures that its
                    adjacency list is expanded
                    only during the first
                    successful insertion into
                    the reached HashSet.

                    This allows the traversal
                    to process molecular ring
                    structures without entering
                    an infinite traversal cycle.
                    */
                    pending.Push(neighbor);
                }
            }
        }

        /*
        FINAL STRUCTURE SCOPE VALIDATION

        Determines whether the extracted molecular
        structure satisfies the remaining supported
        recognition requirements.

        The following condition:

        reached.Count != atomsCount

        compares the number of distinct atoms
        reached during the graph traversal with
        the total number of atoms extracted from
        the Molfile.

        If these values are equal, every atom
        belongs to the connected component
        containing the first atom.

        If these values differ, at least one atom
        belongs to a disconnected component.

        For example:

        Total Number of Atoms = 12
        Number of Reached Atoms = 9

        This indicates that three atoms could not
        be reached from the first atom through
        the available chemical bonds.

        Such a molecular structure is rejected
        by the current implementation.

        The following expression:

        atoms.Count(atom => atom.Symbol != "H")

        counts the atoms whose chemical element
        symbols are not equal to H.

        In this implementation, these atoms are
        treated as non-hydrogen or heavy atoms.

        The following condition:

        atoms.Count(atom => atom.Symbol != "H") > 48

        rejects molecular structures containing
        more than 48 non-hydrogen atoms.

        This restriction is separate from the
        previously established maximum total
        atom count of 160.

        Therefore, a molecular structure must
        satisfy both atom-count restrictions.

        The following condition:

        string.IsNullOrWhiteSpace(smiles)

        rejects a SMILES representation that is
        null, empty, or composed entirely of
        whitespace characters.

        However, this operation does not independently
        establish that the supplied SMILES string
        is chemically or syntactically valid.

        The following condition:

        !inchi.StartsWith("InChI=", StringComparison.Ordinal)

        requires the supplied InChI representation
        to begin with the exact case-sensitive
        textual prefix InChI=.

        However, the presence of this prefix does
        not independently establish that the
        complete InChI representation is valid.

        The logical OR operator combines the
        four validation conditions.

        Consequently, the molecular structure
        is rejected when any of the following
        conditions is satisfied:

        (i) The molecular graph contains multiple disconnected components.
        (ii) The molecular structure contains more than 48 non-hydrogen atoms.
        (iii) The supplied SMILES representation is null, empty, or composed entirely of whitespace.
        (iv) The supplied InChI representation does not begin with the required InChI= prefix.

        If any of these restrictions are violated,
        an InvalidDataException is thrown.

        The implementation does not independently
        compare the molecular connectivity described
        by the supplied SMILES and InChI representations
        against the extracted atom and bond records.
        */
        if (reached.Count != atomsCount || atoms.Count(atom => atom.Symbol != "H") > 48 ||
            string.IsNullOrWhiteSpace(smiles) || !inchi.StartsWith("InChI=", StringComparison.Ordinal))
        {
            throw new InvalidDataException("The structure is outside the supported recognition scope.");
        }

        /*
        MOLECULAR FORMULA GENERATION

        Determines whether the extracted molecular
        structure contains at least one carbon atom.

        The Any() method provided by LINQ examines
        whether at least one element of a collection
        satisfies the supplied condition.

        The following lambda expression:

        atom => atom.Symbol == "C"

        examines whether the chemical element symbol
        associated with an atom is equal to C.

        The resulting Boolean value is assigned to
        the variable named carbon.

        This value is subsequently used when applying
        the Hill system of chemical formula ordering.

        If carbon is present, carbon and hydrogen
        receive special ordering priorities.

        If carbon is absent, all chemical elements
        are ordered alphabetically according to
        their symbols.
        */
        bool carbon = atoms.Any(atom => atom.Symbol == "C");

        /*
        Groups the explicitly represented atoms
        according to their chemical element symbols.

        The GroupBy() method provided by LINQ
        constructs groups containing elements that
        share a common grouping key.

        The following lambda expression:

        atom => atom.Symbol

        specifies that the chemical element symbol
        associated with each atom must be used
        as its grouping key.

        For example, an explicitly represented
        Ethanol molecule contains:

        Two CatalogAtom objects having Symbol = "C".
        Six CatalogAtom objects having Symbol = "H".
        One CatalogAtom object having Symbol = "O".

        The GroupBy() operation therefore produces
        three groups.

        Carbon Group Count = 2
        Hydrogen Group Count = 6
        Oxygen Group Count = 1

        The Key property associated with each
        grouping object contains its corresponding
        chemical element symbol.

        The subsequent OrderBy() operation assigns
        an ordering priority to each element group.

        If the carbon variable is true, the
        following switch expression is evaluated:

        group.Key switch { "C" => 0, "H" => 1, _ => 2 }

        This assigns the following ordering priorities:

        (i) Carbon receives an ordering priority of zero.
        (ii) Hydrogen receives an ordering priority of one.
        (iii) All remaining chemical elements receive an ordering priority of two.

        Since OrderBy() performs ascending ordering,
        the carbon group appears first and the
        hydrogen group appears second when those
        groups are present.

        All remaining chemical element groups appear
        after the carbon and hydrogen groups.

        If the carbon variable is false, every
        chemical element group receives an ordering
        priority of two.

        The subsequent ThenBy() operation establishes
        a secondary ordering criterion.

        The following expression:

        group => group.Key

        specifies that groups sharing the same
        primary ordering priority must be ordered
        according to their chemical element symbols.

        StringComparer.Ordinal establishes an ordinal
        string comparison rather than a culture-specific
        linguistic comparison.

        For the supported chemical element symbol
        format, this provides the required alphabetical
        ordering associated with the Hill system.

        For example, consider a carbon-containing
        molecular structure having the following
        chemical element groups:

        Br, C, Cl, H, O

        The resulting ordering is:

        C, H, Br, Cl, O

        For a carbon-free molecular structure having
        the following chemical element groups:

        Na, O, H

        The resulting ordering is:

        H, Na, O

        The resulting ordered grouping sequence
        is assigned to the variable named counts.

        The counts variable contains the grouped
        atom collections rather than a collection
        of precomputed numerical element counts.

        The numerical count associated with each
        group will subsequently be obtained using
        the Count() method.
        */
        var counts = atoms.GroupBy(atom => atom.Symbol).OrderBy(group =>
            carbon ? group.Key switch { "C" => 0, "H" => 1, _ => 2 } : 2)
            .ThenBy(group => group.Key, StringComparer.Ordinal);

        /*
        Constructs the textual molecular formula
        associated with the extracted atom collection.

        The Select() operation transforms each
        ordered chemical element group into a
        textual formula component.

        The Key property associated with the group
        provides its chemical element symbol.

        The Count() method determines the number
        of atoms contained inside that group.

        The following conditional expression:

        group.Count() == 1 ? "" : group.Count().ToString(CultureInfo.InvariantCulture)

        determines whether a numerical atom count
        must be appended to the chemical element
        symbol.

        When the group contains exactly one atom,
        an empty string is appended.

        This follows the conventional chemical
        formula notation in which a numerical
        count of one is omitted.

        When the group contains more than one
        atom, its numerical count is converted
        into a textual representation.

        CultureInfo.InvariantCulture establishes
        culture-independent numerical formatting.

        For example:

        Carbon Group: Symbol = C, Count = 2
        Resulting Formula Component = C2

        Hydrogen Group: Symbol = H, Count = 6
        Resulting Formula Component = H6

        Oxygen Group: Symbol = O, Count = 1
        Resulting Formula Component = O

        The string.Concat() method combines the
        generated formula components without
        inserting any separator characters.

        For the Ethanol example, the resulting
        textual molecular formula is:

        C2H6O

        The resulting string is assigned to the
        variable named formula.

        Since the calculation counts explicitly
        represented atoms, it does not independently
        infer missing hydrogen atoms.

        It also does not reduce the elemental
        counts to their smallest whole-number ratio.

        Therefore, the operation generates the
        composition of the supplied molecular
        structure rather than its empirical formula.

        For example, a molecular structure containing
        six carbon atoms, twelve hydrogen atoms,
        and six oxygen atoms produces:

        C6H12O6

        It is not reduced to:

        CH2O
        */
        var formula = string.Concat(counts.Select(group => group.Key +
            (group.Count() == 1 ? "" : group.Count().ToString(CultureInfo.InvariantCulture))));

        /*
        OVERALL MOLECULAR CHARGE

        Calculates the overall formal charge
        associated with the extracted molecular
        structure.

        The Sum() method provided by LINQ
        calculates the sum of numerical values
        obtained from a collection.

        The following lambda expression:

        atom => atom.FormalCharge

        retrieves the formal charge associated
        with each CatalogAtom object.

        The Sum() operation adds those individual
        formal charge values together.

        For example, consider a molecular
        structure containing atoms having the
        following formal charges:

        Atom 1: +1
        Atom 2: 0
        Atom 3: -1
        Atom 4: 0

        Overall Charge = (+1) + 0 + (-1) + 0
        Overall Charge = 0

        Although individual atoms contain nonzero
        formal charges, the overall molecular
        entity is electrically neutral.

        Similarly, consider a molecular entity
        containing two atoms with formal charges
        of -1 and all remaining atoms having
        formal charges of zero.

        Overall Charge = (-1) + (-1)
        Overall Charge = -2

        The resulting signed integer is assigned
        to the variable named charge.

        The calculation uses the formal charges
        remaining after the preceding M  CHG
        property-record processing has completed.
        */
        int charge = atoms.Sum(atom => atom.FormalCharge);

        /*
        Determines whether the generated molecular
        formula requires an overall charge suffix.

        If charge is equal to zero, the molecular
        entity is electrically neutral according
        to the extracted formal charge information.

        In that situation, no charge suffix is
        appended to the molecular formula.

        If charge is nonzero, the molecular
        formula must communicate the magnitude
        and sign associated with the overall
        molecular charge.
        */
        if (charge != 0)
        {
            /*
            Constructs and appends the textual
            charge suffix associated with the
            molecular formula.

            The following operation:

            Math.Abs(charge)

            retrieves the absolute magnitude
            associated with the signed charge.

            For example:

            Math.Abs(+2) = 2
            Math.Abs(-2) = 2

            The following conditional expression:

            charge > 0 ? "+" : "-"

            determines the textual sign associated
            with the molecular charge.

            A positive charge produces the
            plus-sign character.

            A negative charge produces the
            minus-sign character.

            The interpolated string combines
            the following components:

            (i) The caret character indicating the beginning of the charge suffix.
            (ii) The absolute magnitude associated with the overall molecular charge.
            (iii) The plus or minus sign associated with the overall molecular charge.

            For example:

            Overall Charge = +1
            Resulting Charge Suffix = ^1+

            Overall Charge = -1
            Resulting Charge Suffix = ^1-

            Overall Charge = +3
            Resulting Charge Suffix = ^3+

            Overall Charge = -2
            Resulting Charge Suffix = ^2-

            The FormattableString.Invariant() method
            converts the interpolated representation
            into a string using invariant-culture
            formatting.

            The += operator appends the resulting
            charge suffix to the existing formula
            string.

            For example, if the generated elemental
            composition is O4S and the overall
            charge is -2, the resulting formula is:

            O4S^2-

            The charge suffix is compatible with
            the caret-based charge notation
            supported by the Compound Handbook's
            ChemicalFormulaParser.

            Unlike some conventional chemical
            notation systems, this implementation
            explicitly includes the charge magnitude
            even when that magnitude is one.
            */
            formula += FormattableString.Invariant($"^{Math.Abs(charge)}{(charge > 0 ? "+" : "-")}");
        }

        /*
        EXTERNAL CHEMICAL ENTITY RECORD CONSTRUCTION

        Constructs the ExternalChemicalEntityDto object
        representing the extracted molecular structure
        information.

        The following expression:

        new(identifier, name, formula, smiles, inchi)

        uses target-typed object creation.

        Since the declared return datatype of the
        Parse method is ExternalChemicalEntityDto,
        the compiler determines that an object of
        that datatype must be constructed.

        The positional record constructor receives
        five arguments:

        (i) identifier : Provides the external identifier associated with the chemical entity.
        (ii) name : Provides the name associated with the chemical entity.
        (iii) formula : Provides the molecular formula generated from the extracted atom collection and overall formal charge.
        (iv) smiles : Provides the SMILES representation supplied to the Parse method.
        (v) inchi : Provides the InChI representation supplied to the Parse method.

        The subsequent object initializer assigns
        two additional properties associated with
        ExternalChemicalEntityDto:

        (i) Atoms : Receives the array containing the extracted CatalogAtom objects.
        (ii) Bonds : Receives the array containing the extracted CatalogBond objects.

        Together, these collections describe the
        explicit atomic composition and chemical
        connectivity associated with the recognized
        molecular structure.

        The EntityKind property is not explicitly
        assigned by this object initializer.

        Consequently, it retains the default value
        associated with its CatalogEntityKind
        enumeration datatype.

        Since Molecule is the first member of the
        current CatalogEntityKind enumeration and
        has the implicit numerical value zero,
        that default value corresponds to
        CatalogEntityKind.Molecule.

        The SourceReference property is also not
        explicitly assigned and therefore retains
        its default null value.

        The Properties collection retains its
        default empty-array initialization.

        Although the original Molfile may contain
        additional molecular information, the
        current implementation does not preserve
        that information through these properties.

        The resulting ExternalChemicalEntityDto
        object can subsequently be supplied to
        IChemicalEntityMapper.

        The mapper can resolve the chemical
        element symbols through the element
        repository and construct the corresponding
        Molecule and MolecularGraph objects.

        The SdfChemicalRecord class therefore
        produces the external chemical data
        representation rather than directly
        constructing the final Domain entity.
        */
        return new(identifier, name, formula, smiles, inchi) { Atoms = atoms, Bonds = bonds };
    }

    /*
    FIXED-WIDTH NUMERICAL FIELD PARSING

    The following Number method provides a reusable
    operation for extracting numerical information
    from fixed-width V2000 Molfile fields.

    The method receives three parameters:

    (i) line : Contains the textual Molfile record from which the numerical field must be extracted.
    (ii) start : Specifies the zero-based starting character position associated with the numerical field.
    (iii) length : Specifies the number of characters occupied by the numerical field.

    The return datatype of the method is int.

    Therefore, the extracted textual numerical
    representation must be converted into a
    signed 32-bit integer before being returned.

    The method is declared as private because
    it is an internal parsing operation used
    by SdfChemicalRecord.

    The method is declared as static because
    all information required to perform the
    numerical extraction is supplied through
    its parameters.
    */
    private static int Number(string line, int start, int length)
    {
        /*
        The AsSpan() method constructs a read-only
        view over the specified portion of the
        supplied string.

        The start argument determines the
        beginning of the selected character region.

        The length argument determines the
        number of characters included inside
        that region.

        For example, suppose the supplied
        textual line begins with:

        "  9  8"

        The following operation:

        line.AsSpan(0, 3)

        selects the character region containing:

        "  9"

        Similarly:

        line.AsSpan(3, 3)

        selects the character region containing:

        "  8"

        Unlike constructing a separate substring,
        AsSpan() allows the selected character
        region to be examined without allocating
        a new string containing those characters.

        The selected character span is supplied
        to the int.Parse() method.

        The int.Parse() method converts the
        textual numerical representation into
        its corresponding integer value.

        The default integer parsing behavior
        accepts leading and trailing whitespace
        and an optional leading sign.

        This is useful because fixed-width
        Molfile numerical fields commonly
        contain space-padding characters.

        CultureInfo.InvariantCulture establishes
        culture-independent numerical parsing.

        For example:

        "  9" is converted into 9.
        "  8" is converted into 8.
        " -1" is converted into -1.

        The resulting integer is returned
        to the calling operation.

        If the specified character region falls
        outside the bounds of the supplied
        string, AsSpan() may throw an
        ArgumentOutOfRangeException.

        If the selected textual information
        cannot be interpreted as an integer,
        int.Parse() may throw a FormatException.

        If the numerical value exceeds the
        representable range of a signed
        32-bit integer, int.Parse() may throw
        an OverflowException.

        The current helper method does not
        convert these exceptions into an
        InvalidDataException.

        Therefore, malformed Molfile fields
        may produce exception types other
        than those explicitly thrown by
        the Parse method.
        */
        return int.Parse(line.AsSpan(start, length), CultureInfo.InvariantCulture);
    }
}