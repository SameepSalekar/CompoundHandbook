/*
When a user enters a chemical formula into the Compound Handbook, the formula will
initially be received by the program as a string.

Although a person familiar with chemistry can interpret the information contained inside
the formulas, the computer initially sees them as sequences of characters.

Simply storing these sequences of characters would not provide the Compound Handbook
with an organized representation of the elemental composition of the chemical substance.

For example, consider the following chemical formula:

Al2(SO4)3

The numerical subscript following Al indicates that the formula contains two aluminum atoms.

The numerical subscript following the closing parenthesis indicates that the entire
group of atoms enclosed inside the parentheses must be counted three times.

Therefore:

Al = 2
S  = 1 x 3 = 3
O  = 4 x 3 = 12

The resulting elemental composition is:

(i)   Aluminum -> Count = 2
(ii)  Sulfur   -> Count = 3
(iii) Oxygen   -> Count = 12

The Compound Handbook must therefore interpret the chemical notation and convert it
into a structured representation that can be used by other parts of the program.

This process of analyzing a sequence of characters according to a predefined set
of grammatical rules is known as parsing.

This is why the ChemicalFormulaParser class is being created.
*/

/*
Chemical formulas can contain several different types of information that must be
interpreted by the ChemicalFormulaParser.

(i) ELEMENT SYMBOLS

A chemical element is represented using a standardized chemical symbol.

An element symbol begins with an uppercase letter and may be followed by a
lowercase letter.

For example:

H  -> Hydrogen
He -> Helium
C  -> Carbon
Ca -> Calcium
Cl -> Chlorine

The distinction between uppercase and lowercase letters is important.

For example, Co represents Cobalt, whereas CO represents a formula containing
Carbon and Oxygen.

The ChemicalFormulaParser must therefore identify the boundaries of each element
symbol before attempting to retrieve the corresponding Element object.


(ii) ELEMENT COUNTS

A numerical subscript following an element symbol represents the number of atoms
or units of that element represented by the chemical formula.

For example:

H2O

Hydrogen -> Count = 2
Oxygen   -> Count = 1

When no numerical subscript is explicitly provided, a count of 1 is implied.


(iii) PARENTHESIZED GROUPS

Parentheses can be used to represent a group of atoms whose elemental composition
must be multiplied by a numerical subscript following the closing parenthesis.

For example:

Ca(OH)2

The elemental composition of the group inside the parentheses is:

O = 1
H = 1

The multiplier following the closing parenthesis is 2.

Therefore:

Ca = 1
O  = 1 x 2 = 2
H  = 1 x 2 = 2

Chemical formulas may also contain parenthesized groups inside other parenthesized
groups.

This creates a hierarchical structure that can be interpreted using recursion.


(iv) DOT-SEPARATED FORMULA COMPONENTS

Some chemical formulas contain multiple components separated by a centered dot.

One common application of this notation is the representation of hydrates.

A hydrate is a substance in which water molecules are incorporated into the
structure of the material.

For example, Copper(II) Sulfate Pentahydrate can be represented as:

CuSO4·5H2O

The elemental composition of CuSO4 is:

Cu = 1
S  = 1
O  = 4

The elemental composition of one H2O molecule is:

H = 2
O = 1

The multiplier preceding H2O indicates that five water molecules are represented.

Therefore:

H = 2 x 5 = 10
O = 1 x 5 = 5

Combining the elemental compositions of the two components gives:

Cu = 1
S  = 1
O  = 4 + 5 = 9
H  = 10

The ChemicalFormulaParser supports both the centered dot '·' and the ordinary
period '.' as separators between formula components.

The parser combines the elemental compositions of these components into one
collection of total element counts.

However, this does not mean that the parser determines whether the substance
actually exists as a hydrate.


(v) OVERALL ELECTRICAL CHARGE

A chemical formula may also represent a positively or negatively charged
chemical species.

For example:

NH4+   -> Charge = +1
OH-    -> Charge = -1
SO4^2- -> Charge = -2
Ca^2+  -> Charge = +2

The ChemicalFormulaParser supports a trailing '+' or '-' for a charge whose
magnitude is 1.

When a charge magnitude greater than 1 needs to be explicitly represented,
the parser uses the caret character '^' to distinguish the charge magnitude
from an elemental count.

For example:

Fe^3+

The number 3 following the caret represents the magnitude of the overall
electrical charge rather than the number of iron atoms.

This distinction is necessary because a number appearing immediately after
an element symbol would otherwise be interpreted as an elemental count.

The parser therefore interprets Fe3+ as three iron atoms with an overall
charge of +1, whereas Fe^3+ represents one iron atom with a charge of +3.
*/

/*
The ChemicalFormulaParser uses an approach known as recursive descent parsing.

Recursive descent parsing is a parsing technique in which the different parts
of a grammatical structure are interpreted using methods that can call other
parsing methods or recursively call themselves.

The chemical formula is interpreted by moving through its characters from
left to right.

A position variable is maintained to identify the character that is currently
being examined.

Whenever a particular part of the formula has been successfully interpreted,
the position variable is advanced so that the parser can examine the next
part of the formula.

The following operations are used by the parser:

(i)   ReadGroup(): Reads a sequence of element symbols and parenthesized groups.
(ii)  ReadCount(): Reads a numerical count or multiplier.
(iii) ReadSuffix(): Reads the optional overall electrical charge appearing at the end of the formula.
(iv)  Take(): Determines whether the current character matches a particular character and advances the parsing position if a match is found.
(v)   Merge(): Combines two collections of elemental counts while applying a multiplier.
(vi)  Add(): Adds an elemental count to the accumulated count of that element.

The ReadGroup method is recursive because a parenthesized group may contain
another parenthesized group inside itself.

For example:

K4(ON(SO3)2)2

The parser must first interpret the innermost group, apply its multiplier,
and then combine its elemental composition with the composition of the
group containing it.

This process continues until the elemental composition of the entire
chemical formula has been determined.
*/

/*
The ChemicalFormulaParser does not independently store information about
the chemical elements.

For example, after extracting the symbol "Ca" from a chemical formula,
the parser still needs to retrieve the Element object representing Calcium.

This is why the ChemicalFormulaParser depends upon IElementRepository.

IElementRepository provides a common contract for retrieving Element objects
without requiring the parser to know where or how the elemental information
is stored.

The ChemicalFormulaParser can therefore focus on interpreting chemical
formulas while the implementation of IElementRepository handles the
retrieval of elemental information.

This is an example of separation of responsibilities.

The repository is supplied to the ChemicalFormulaParser when the parser
object is created.

Supplying a dependency to an object from outside of that object is a
technique known as Dependency Injection.
*/

/*
The ChemicalFormulaParser returns a FormulaParseResult object rather than
directly returning a ChemicalFormula object.

This is because the parsing operation may either succeed or fail.

If the parsing operation succeeds, the FormulaParseResult will contain
the ChemicalFormula object representing the parsed formula.

If the parsing operation fails, the FormulaParseResult will contain
information describing the error encountered during parsing.

For example, the following inputs can cause parsing failures:

(i)   An empty chemical formula.
(ii)  An unrecognized chemical element symbol.
(iii) A missing closing parenthesis.
(iv)  An elemental count of zero.
(v)   An incorrectly formatted charge suffix.
(vi)  An unsupported character.
(vii) An elemental count that exceeds the supported numerical range.

The parser determines the elemental composition and overall charge of
the supplied chemical formula.

However, successfully parsing a chemical formula does not necessarily
mean that the formula represents a chemically stable substance or a
substance that actually exists.

For example, the parser does not determine whether the bonding relationships,
oxidation states, or valencies implied by a particular formula are chemically
reasonable.

Similarly, the parser does not determine whether a formula is an empirical
formula, molecular formula, formula unit, or repeat-unit formula.

This is why the FormulaKind of a successfully parsed ChemicalFormula
is initially assigned FormulaKind.Unknown.
*/

// Provides CultureInfo and NumberStyles for culture-independent numerical parsing.
using System.Globalization;

// Provides access to the IElementRepository interface.
using CompoundHandbook.DataContracts;

// Provides access to Element, ElementCount, ChemicalFormula, and FormulaKind.
using CompoundHandbook.Domain;

namespace CompoundHandbook.Parsing
{
    /*
    The following class represents the chemical formula parser used by
    the Compound Handbook.

    The ChemicalFormulaParser class is using a primary constructor.

    A primary constructor allows the constructor parameters to be declared
    directly alongside the class declaration rather than requiring a
    separate constructor declaration inside the class.

    The primary constructor receives an IElementRepository object.

    The elementRepository parameter can be accessed by the instance
    members of the ChemicalFormulaParser class.

    This allows the parser to retrieve Element objects through the
    IElementRepository interface without directly creating a particular
    implementation of the repository.
    */
    public class ChemicalFormulaParser(IElementRepository elementRepository)
    {
        /*
        Defines the maximum supported length of a chemical formula.

        The datatype here is int.

        The 'const' keyword indicates that MaximumLength is a compile-time
        constant whose value cannot be changed.

        The 'public' access modifier allows other parts of the Compound
        Handbook to access this constant.

        For example, the user-interface layer could use this value when
        determining the maximum supported length of a formula input.

        Limiting the length of the input prevents the parser from processing
        excessively long chemical-formula strings.
        */
        public const int MaximumLength = 256;

        /*
        Defines the maximum supported depth of nested parenthesized groups.

        The ReadGroup method uses recursion to interpret parenthesized groups
        appearing inside other parenthesized groups.

        Without a restriction on the nesting depth, a sufficiently deeply
        nested formula could result in an excessive number of recursive
        method calls.

        The MaximumGroupDepth constant therefore restricts the supported
        nesting depth to 16 levels of parentheses.

        The 'private' access modifier indicates that this constant is intended
        to be used internally by the ChemicalFormulaParser class.
        */
        private const int MaximumGroupDepth = 16;

        /*
        The following method is responsible for parsing the chemical formula
        supplied to the Compound Handbook.

        The method receives the original chemical-formula text as a string
        and returns a FormulaParseResult object.

        The FormulaParseResult will indicate whether the parsing operation
        was successful and will contain either the resulting ChemicalFormula
        or information about the parsing failure.
        */
        public FormulaParseResult Parse(string text)
        {
            /*
            Before attempting to interpret the chemical formula, the parser
            must determine whether any meaningful input has been supplied.

            string.IsNullOrWhiteSpace() returns true if the supplied string:

            (i)   Is null.
            (ii)  Is an empty string.
            (iii) Contains only whitespace characters.

            If any of these conditions are satisfied, there is no chemical
            formula available for the parser to interpret.
            */
            if (string.IsNullOrWhiteSpace(text))
            {
                // Returns an unsuccessful parsing result with an error position of 0.
                return Failure(0, "Enter a chemical formula.");
            }

            /*
            Removes whitespace characters appearing at the beginning and
            end of the supplied chemical-formula text.

            For example:

            "   H2O   " becomes "H2O"

            The Trim method does not remove whitespace characters appearing
            inside the chemical formula itself.

            Since strings are immutable in C#, Trim returns a string
            representing the trimmed input rather than modifying the
            original string object.
            */
            text = text.Trim();

            /*
            Determines whether the length of the trimmed chemical formula
            exceeds the maximum supported input length.

            The Length property of a string returns the number of UTF-16
            code units contained inside that string.
            */
            if (text.Length > MaximumLength)
            {
                /*
                Returns an unsuccessful parsing result.

                The '$' preceding the string indicates that this is an
                interpolated string.

                String interpolation allows the value of MaximumLength
                to be inserted directly into the error message.
                */
                return Failure(MaximumLength, $"A formula can contain at most {MaximumLength} characters.");
            }

            /*
            Creates a Reader object responsible for interpreting the
            individual characters contained inside the chemical formula.

            The Reader receives:

            (i)  The trimmed chemical-formula text.
            (ii) The IElementRepository dependency.

            A separate Reader object is created for each parsing operation
            so that each operation maintains its own parsing position.
            */
            var reader = new Reader(text, elementRepository);

            /*
            The following try block contains the operations that can
            potentially encounter errors while parsing the formula.

            Instead of allowing the expected parsing exceptions to propagate
            to the calling component, the corresponding catch blocks convert
            those exceptions into unsuccessful FormulaParseResult objects.
            */
            try
            {
                /*
                Reads the first component of the chemical formula.

                The argument 0 represents the initial nesting depth because
                the parser has not yet entered a parenthesized group.

                ReadGroup returns a Dictionary<Element, int> containing
                the accumulated elemental composition of this component.

                For example, if the first component is CuSO4:

                Copper -> 1
                Sulfur -> 1
                Oxygen -> 4
                */
                var totals = reader.ReadGroup(0);

                /*
                Determines whether another formula component follows
                the component that has just been interpreted.

                The parser supports two separator characters:

                (i)  '·' -> Centered dot
                (ii) '.' -> Ordinary period

                The logical OR operator (||) uses short-circuit evaluation.

                If reader.Take('·') returns true, the second Take method
                is not evaluated.

                If reader.Take('·') returns false, the parser then attempts
                to consume an ordinary period.

                Whenever either separator is successfully consumed, the
                body of the while loop interprets the next formula component.
                */
                while (reader.Take('·') || reader.Take('.'))
                {
                    /*
                    Reads the numerical multiplier appearing immediately
                    after the separator.

                    For example:

                    CuSO4·5H2O

                    The multiplier of the second component is 5.

                    If no multiplier is explicitly provided, ReadCount
                    returns the implied multiplier of 1.
                    */
                    var multiplier = reader.ReadCount();

                    /*
                    Reads the elemental composition of the next component,
                    multiplies each elemental count by the supplied multiplier,
                    and merges the resulting counts into totals.

                    For CuSO4·5H2O:

                    Existing oxygen count = 4
                    Additional oxygen    = 1 x 5 = 5
                    Total oxygen count   = 4 + 5 = 9
                    */
                    reader.Merge(totals, reader.ReadGroup(0), multiplier);
                }

                /*
                After the elemental composition has been interpreted,
                the parser attempts to read the optional charge suffix.

                If no charge suffix is present, ReadSuffix returns 0.

                ReadSuffix also verifies that no unexpected characters
                remain after the formula has been interpreted.
                */
                var charge = reader.ReadSuffix();

                /*
                The totals dictionary currently represents the elemental
                composition using Element objects as keys and integer
                elemental counts as values.

                However, the ChemicalFormula class stores its elemental
                composition using a collection of ElementCount objects.

                The dictionary entries must therefore be converted into
                ElementCount objects.

                Select() is a LINQ method that projects each element of
                a sequence into another representation.

                The following lambda expression:

                item => new ElementCount(item.Key, item.Value)

                creates an ElementCount object using:

                (i)  item.Key   -> The Element object.
                (ii) item.Value -> The accumulated count of that element.

                ToArray() evaluates the projected sequence and stores
                the resulting ElementCount objects inside an array.
                */
                var counts = totals.Select(item => new ElementCount(item.Key, item.Value)).ToArray();

                /*
                Creates the ChemicalFormula object using:

                (i)   The trimmed original formula text.
                (ii)  FormulaKind.Unknown.
                (iii) The collection of ElementCount objects.
                (iv)  The overall electrical charge.

                FormulaKind.Unknown is used because the parser determines
                elemental composition but does not determine the particular
                chemical interpretation of the formula.

                A FormulaParseResult object is then created to indicate
                that the parsing operation was successful.

                The arguments supplied to FormulaParseResult are:

                (i)   true -> Indicates successful parsing.
                (ii)  The resulting ChemicalFormula object.
                (iii) [] -> An empty collection of parsing errors.

                The [] syntax is a C# collection expression whose target
                collection type is determined by the surrounding context.
                */
                return new FormulaParseResult(true, new ChemicalFormula(text, FormulaKind.Unknown, counts, charge), []);
            }

            /*
            A FormatException is thrown when the supplied chemical formula
            does not satisfy the formatting rules supported by the parser.

            The exception object is stored in the variable called error.

            The Message property of the exception contains information
            describing the particular formatting error.
            */
            catch (FormatException error)
            {
                /*
                Converts the exception into an unsuccessful parsing result.

                reader.Position represents the position reached by the
                Reader when the exception occurred.

                This position is relative to the trimmed chemical-formula
                text and does not necessarily identify the first character
                responsible for the error.
                */
                return Failure(reader.Position, error.Message);
            }

            /*
            An OverflowException can be thrown when the multiplication
            or addition of elemental counts produces a value that cannot
            be represented using the int datatype.

            For example, multiplying a sufficiently large elemental count
            by a sufficiently large group multiplier could exceed the
            maximum value supported by a signed 32-bit integer.
            */
            catch (OverflowException)
            {
                return Failure(reader.Position, "The total count of an element is too large.");
            }
        }

        /*
        The following method is a helper method used to create an
        unsuccessful FormulaParseResult object.

        The method receives:

        (i)  position -> The position associated with the parsing error.
        (ii) message  -> A description of the parsing error.

        The 'private' access modifier indicates that this method is
        intended to be used internally by ChemicalFormulaParser.

        The 'static' keyword indicates that the method belongs to the
        class itself rather than requiring a particular instance of
        ChemicalFormulaParser.

        This method can be static because it does not require access
        to any instance-specific state.
        */
        private static FormulaParseResult Failure(int position, string message)
        {
            /*
            The following statement uses a target-typed new expression.

            Since the return datatype of the method is FormulaParseResult,
            the compiler can determine which datatype must be instantiated
            without explicitly writing new FormulaParseResult(...).

            The arguments supplied to the FormulaParseResult constructor are:

            (i)   false -> Indicates that the parsing operation failed.
            (ii)  null! -> Indicates that no ChemicalFormula object was produced.
            (iii) A collection containing one FormulaParseError object.

            The '!' following null is known as the null-forgiving operator.

            The null-forgiving operator suppresses nullable-reference-type
            warnings associated with the expression.

            However, it does not convert null into a valid object and does
            not prevent a NullReferenceException if the value is later
            dereferenced.

            The calling component must therefore check whether the parsing
            operation succeeded before attempting to use the resulting
            ChemicalFormula object.
            */
            return new(false, null!, [new FormulaParseError(position, message)]);
        }

        /*
        The following Reader class is a nested class defined inside the
        ChemicalFormulaParser class.

        ChemicalFormulaParser is responsible for coordinating the overall
        parsing operation.

        Reader is responsible for maintaining the current parsing position
        and interpreting the individual components of the chemical formula.

        The 'private' access modifier prevents the Reader class from being
        directly accessed by unrelated classes outside ChemicalFormulaParser.

        The 'sealed' keyword prevents other classes from inheriting from Reader.

        The Reader class is also using a primary constructor.

        The primary constructor receives:

        (i)  text     -> The chemical-formula text being interpreted.
        (ii) elements -> The repository used to retrieve Element objects.
        */
        private sealed class Reader(string text, IElementRepository elements)
        {
            /*
            Property that stores the current parsing position inside
            the chemical-formula string.

            Strings in C# use zero-based indexing.

            For example, consider the string "H2O":

            Index 0 -> H
            Index 1 -> 2
            Index 2 -> O

            The Position property identifies the index of the next
            character that the Reader needs to examine.

            Since the datatype here is int and no initial value is
            explicitly assigned, the property is initially assigned
            the default integer value of 0.

            The public 'get' accessor allows the parsing position to
            be read from outside the Reader class.

            The private 'set' accessor restricts modification of the
            property to the Reader class itself.
            */
            public int Position { get; private set; }

            /*
            Property that returns the character located at the
            current parsing position.

            The datatype here is char because the property represents
            one UTF-16 code unit from the chemical-formula string.

            Unlike an automatically implemented property, this property
            contains an explicitly defined getter body.

            The value of Current is calculated whenever the property
            is accessed.
            */
            private char Current
            {
                get
                {
                    /*
                    The following statement uses the conditional operator.

                    condition ? valueIfTrue : valueIfFalse

                    If Position is less than the length of the string,
                    the character located at that index is returned.

                    Otherwise, the null character '\0' is returned.

                    The null character is being used as a sentinel value
                    to represent the absence of another character when
                    the Reader has reached the end of the input.

                    This prevents the parser from attempting to access
                    an index outside the boundaries of the string.
                    */
                    return Position < text.Length ? text[Position] : '\0';
                }
            }

            /*
            The following method determines whether the current character
            matches a particular character expected by the parser.

            The method receives the expected character as a char parameter
            and returns a Boolean value.

            If the current character matches the supplied character,
            the parsing position is advanced.

            If the current character does not match, the parsing position
            remains unchanged.

            This operation allows the parser to conditionally consume
            particular characters appearing inside the chemical formula.
            */
            public bool Take(char character)
            {
                /*
                If the current character does not match the expected
                character, the method returns false without consuming
                any character.
                */
                if (Current != character)
                {
                    return false;
                }

                /*
                Since the expected character has been found, advance
                Position by one so that the Reader can examine the
                next character.
                */
                Position++;

                // Indicates that the expected character was successfully consumed.
                return true;
            }

            /*
            The following method reads a sequence of element symbols
            and parenthesized groups from the chemical formula.

            The method returns a Dictionary<Element, int>.

            A Dictionary<TKey, TValue> is a .NET generic collection
            that associates keys with corresponding values.

            In this particular dictionary:

            TKey   = Element
            TValue = int

            Each Element object is associated with an integer representing
            the accumulated count of that element.

            For example, the elemental composition of H2SO4 can be
            represented as:

            Hydrogen -> 2
            Sulfur   -> 1
            Oxygen   -> 4

            The depth parameter represents the current nesting depth
            of parenthesized groups.

            This method is recursive because a parenthesized group may
            contain another parenthesized group inside itself.
            */
            public Dictionary<Element, int> ReadGroup(int depth)
            {
                /*
                Determines whether the current nesting depth exceeds
                the maximum supported nesting depth.

                The initial call to ReadGroup uses a depth of 0.

                Whenever another opening parenthesis is encountered,
                ReadGroup is recursively called using depth + 1.

                If the maximum supported depth is exceeded, a
                FormatException is thrown to terminate the parsing
                operation.
                */
                if (depth > MaximumGroupDepth)
                {
                    throw new FormatException($"Only {MaximumGroupDepth} nested groups are supported.");
                }

                /*
                Creates a new dictionary to store the elemental
                composition of the current group.

                Each recursive invocation of ReadGroup creates its
                own dictionary.

                This allows the elemental composition of an inner
                parenthesized group to be calculated independently
                before its multiplier is applied.
                */
                var counts = new Dictionary<Element, int>();

                /*
                Continues interpreting the current group until a character
                that does not begin an element symbol or a parenthesized
                group is encountered.

                The condition of the while loop is always true.

                The loop is terminated explicitly using the break statement
                when there are no more supported group components to read.
                */
                while (true)
                {
                    /*
                    Determines whether the current character is an
                    opening parenthesis.

                    If an opening parenthesis is found, Take consumes
                    the character and advances the parsing position.
                    */
                    if (Take('('))
                    {
                        /*
                        Recursively calls ReadGroup to determine the
                        elemental composition of the group appearing
                        inside the parentheses.

                        The nesting depth is increased by 1.

                        For example, consider:

                        Ca(OH)2

                        The recursive call will interpret OH and return:

                        Oxygen   -> 1
                        Hydrogen -> 1

                        The recursive call stops when it reaches the
                        closing parenthesis because that character does
                        not begin another element symbol or group.
                        */
                        var group = ReadGroup(depth + 1);

                        /*
                        After the inner group has been interpreted,
                        the parser expects a closing parenthesis.

                        The logical NOT operator (!) reverses the
                        Boolean value returned by Take.

                        If Take(')') returns false, the expected
                        closing parenthesis is missing.
                        */
                        if (!Take(')'))
                        {
                            throw new FormatException("Expected a closing parenthesis.");
                        }

                        /*
                        Reads the multiplier appearing after the closing
                        parenthesis and merges the elemental composition
                        of the inner group into the current dictionary.

                        For Ca(OH)2:

                        Inner group:
                        Oxygen   -> 1
                        Hydrogen -> 1

                        Group multiplier = 2

                        Counts added to the outer group:
                        Oxygen   -> 1 x 2 = 2
                        Hydrogen -> 1 x 2 = 2
                        */
                        Merge(counts, group, ReadCount());
                    }

                    /*
                    Determines whether the current character is an
                    uppercase English alphabetic character.

                    The following expression uses relational patterns
                    combined using the 'and' pattern:

                    Current is >= 'A' and <= 'Z'

                    The condition is satisfied when Current falls
                    within the character range from 'A' to 'Z'.

                    A standardized chemical element symbol begins
                    with an uppercase letter.
                    */
                    else if (Current is >= 'A' and <= 'Z')
                    {
                        /*
                        Stores the current position as the starting
                        index of the chemical element symbol.

                        The postfix increment operator (++) returns
                        the original value of Position before increasing
                        Position by one.

                        Therefore, start receives the index of the
                        uppercase letter while Position advances to
                        the next character.
                        */
                        int start = Position++;

                        /*
                        Determines whether the uppercase letter is
                        immediately followed by a lowercase letter.

                        For example:

                        C  -> Carbon
                        Ca -> Calcium
                        Cl -> Chlorine

                        If a lowercase letter is found, Position is
                        advanced again so that the entire two-character
                        element symbol can be extracted.

                        This parser supports element symbols consisting
                        of one uppercase letter optionally followed
                        by one lowercase letter.
                        */
                        if (Current is >= 'a' and <= 'z')
                        {
                            Position++;
                        }

                        /*
                        Extracts the chemical element symbol from
                        the original formula string.

                        The following expression uses the C# range operator:

                        text[start..Position]

                        The starting index is inclusive, whereas the
                        ending index is exclusive.

                        For example, consider the formula CaCl2.

                        If start = 0 and Position = 2:

                        text[0..2] returns "Ca".
                        */
                        var symbol = text[start..Position];

                        /*
                        Retrieves the Element object associated with
                        the extracted chemical symbol.

                        The actual retrieval of elemental information
                        is handled by the implementation of
                        IElementRepository.
                        */
                        var element = elements.FindBySymbol(symbol);

                        /*
                        FindBySymbol returns Element?, meaning that
                        the repository may return null if no matching
                        Element object is found.

                        If the extracted symbol is not recognized by
                        the repository, the parser cannot continue
                        interpreting that element.
                        */
                        if (element is null)
                        {
                            throw new FormatException($"Unknown element symbol '{symbol}'.");
                        }

                        /*
                        Reads the numerical count appearing immediately
                        after the chemical element symbol.

                        The resulting count is added to the accumulated
                        count of the corresponding Element object.

                        If no numerical count is explicitly provided,
                        ReadCount returns 1.
                        */
                        Add(counts, element, ReadCount());
                    }
                    else
                    {
                        /*
                        The current character does not begin an element
                        symbol or a parenthesized group.

                        Therefore, terminate the current group-reading
                        operation without consuming that character.

                        The character may represent:

                        (i)   A closing parenthesis.
                        (ii)  A dot separator.
                        (iii) A charge suffix.
                        (iv)  The end of the formula.
                        (v)   An unsupported character.

                        The interpretation or validation of that character
                        will be handled by the calling parsing operation.
                        */
                        break;
                    }
                }

                /*
                Determines whether the current group contains any
                recognized chemical elements.

                A group must contain at least one element.

                This prevents an empty formula component or an empty
                parenthesized group from being accepted.

                For example:

                Ca()2

                The group inside the parentheses does not contain
                any chemical elements and will therefore cause a
                FormatException.
                */
                if (counts.Count == 0)
                {
                    throw new FormatException("Expected an element symbol or parenthesized group.");
                }

                // Returns the accumulated elemental composition of the current group.
                return counts;
            }

            /*
            The following method reads a numerical count or multiplier
            appearing at the current parsing position.

            This method is used to interpret:

            (i)   Numerical counts following element symbols.
            (ii)  Multipliers following parenthesized groups.
            (iii) Multipliers following dot separators.
            (iv)  Charge magnitudes following a caret character.

            The return datatype is int.

            If no numerical characters are found, the method returns
            the implied value of 1.
            */
            public int ReadCount()
            {
                // Stores the starting index of the numerical sequence.
                int start = Position;

                /*
                Continues advancing the parsing position while the
                current character is an ASCII decimal digit.

                The relational pattern determines whether Current
                falls within the character range from '0' to '9'.

                For example, if the numerical sequence is "125",
                Position advances through all three digits.
                */
                while (Current is >= '0' and <= '9')
                {
                    Position++;
                }

                /*
                If the starting position and the current position
                are equal, no numerical characters were consumed.

                Chemical notation commonly omits an elemental count
                or group multiplier when its value is 1.

                Therefore, the method returns 1 when no explicit
                numerical value is provided.
                */
                if (start == Position)
                {
                    return 1;
                }

                /*
                Creates a read-only span representing the numerical
                characters extracted from the chemical-formula string.

                AsSpan(start, length) provides access to a particular
                region of the original string without requiring the
                creation of a separate substring object.

                The length of the numerical sequence is calculated as:

                Position - start

                Since text is a string, the resulting span is of the
                datatype ReadOnlySpan<char>.
                */
                var digits = text.AsSpan(start, Position - start);

                /*
                Attempts to convert the numerical character sequence
                into an integer using int.TryParse().

                Unlike int.Parse(), int.TryParse() reports whether
                the conversion succeeded without throwing a formatting
                or overflow exception for an invalid numerical value.

                NumberStyles.None specifies that the numerical sequence
                should not contain additional numerical formatting,
                such as signs, whitespace, or decimal separators.

                CultureInfo.InvariantCulture provides a culture-independent
                interpretation of the numerical characters.

                Chemical formulas should be interpreted consistently
                regardless of the regional settings of the computer
                running the Compound Handbook.

                The 'out int count' declaration allows TryParse to
                store the converted integer in the variable called count.

                The following condition identifies two possible problems:

                (i)  The numerical sequence could not be represented
                     using the int datatype.

                (ii) The resulting numerical value is less than or
                     equal to zero.

                Elemental counts and group multipliers must be positive
                whole numbers according to the grammar supported by
                this parser.
                */
                if (!int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out int count) || count <= 0)
                {
                    throw new FormatException("Counts and multipliers must be positive whole numbers.");
                }

                // Returns the successfully interpreted positive integer.
                return count;
            }

            /*
            The following method interprets the optional overall
            electrical charge appearing at the end of the chemical formula.

            The supported charge notation includes:

            NH4+   -> Charge = +1
            OH-    -> Charge = -1
            SO4^2- -> Charge = -2
            Fe^3+  -> Charge = +3

            If no charge suffix is present, the method returns 0.

            This method also verifies that the entire chemical-formula
            string has been consumed by the parser.
            */
            public int ReadSuffix()
            {
                /*
                Determines whether the current character is a caret.

                The caret is used to distinguish an explicitly provided
                charge magnitude from an elemental count.

                If the caret is found, Take consumes it and returns true.
                */
                bool caret = Take('^');

                /*
                Uses the conditional operator to determine the
                magnitude of the electrical charge.

                If a caret was found, ReadCount is called to interpret
                the numerical charge magnitude.

                If no numerical magnitude follows the caret, ReadCount
                returns the implied value of 1.

                If no caret was found, the supported charge magnitude
                is also assumed to be 1.
                */
                int magnitude = caret ? ReadCount() : 1;

                /*
                The following statement uses nested conditional operators
                to determine the signed electrical charge.

                (i)   If '+' is found, charge = magnitude.
                (ii)  Otherwise, if '-' is found, charge = -magnitude.
                (iii) If neither character is found, charge = 0.

                The unary minus operator converts the positive charge
                magnitude into a negative integer when a negative
                charge suffix is encountered.
                */
                int charge = Take('+') ? magnitude : Take('-') ? -magnitude : 0;

                /*
                If a caret was found, a positive or negative charge
                sign must also be present.

                For example:

                SO4^2

                The caret and numerical magnitude are present, but
                the formula does not specify whether the charge
                is positive or negative.

                Therefore, this notation is considered incomplete.
                */
                if (caret && charge == 0)
                {
                    throw new FormatException("A charge suffix must end with + or -.");
                }

                /*
                After interpreting the optional charge suffix,
                the parsing position should be equal to the length
                of the chemical-formula string.

                If these two values are not equal, at least one
                character remains that has not been interpreted.

                The remaining character may indicate unsupported
                chemical notation or incorrectly formatted input.

                The parser therefore throws a FormatException
                instead of silently ignoring the remaining characters.
                */
                if (Position != text.Length)
                {
                    throw new FormatException($"Unexpected character '{Current}'. Use parentheses for groups, · for hydrates, and ^2+ for a charge magnitude.");
                }

                // Returns the overall electrical charge of the parsed chemical formula.
                return charge;
            }

            /*
            The following method combines the elemental composition
            of one dictionary with the elemental composition of
            another dictionary.

            The method receives three parameters:

            (i)   target: The dictionary into which the elemental counts will be accumulated.
            (ii)  source: The dictionary containing the elemental counts that need to be added.
            (iii) multiplier: The numerical factor by which each elemental count inside source must be multiplied.

            This method is used when interpreting parenthesized
            groups and dot-separated formula components.

            For example:

            Al2(SO4)3

            Target dictionary:
            Aluminum -> 2

            Source dictionary:
            Sulfur -> 1
            Oxygen -> 4

            Multiplier = 3

            Resulting target dictionary:
            Aluminum -> 2
            Sulfur   -> 1 x 3 = 3
            Oxygen   -> 4 x 3 = 12

            The return datatype is void because the method modifies
            the supplied target dictionary directly rather than
            returning a new dictionary.
            */
            public void Merge(Dictionary<Element, int> target, Dictionary<Element, int> source, int multiplier)
            {
                /*
                Iterates through every key-value pair contained
                inside the source dictionary.

                The following syntax uses deconstruction:

                var (element, count)

                Instead of accessing each dictionary entry through
                its Key and Value properties, the entry is separated
                into two variables:

                (i)  element -> The Element object used as the key.
                (ii) count   -> The integer associated with that key.
                */
                foreach (var (element, count) in source)
                {
                    /*
                    Multiplies the elemental count by the supplied
                    multiplier and adds the resulting count to the
                    target dictionary.

                    The 'checked' keyword enables overflow checking
                    for the integer multiplication.

                    The maximum value that can be represented using
                    the signed 32-bit int datatype is:

                    2,147,483,647

                    If the multiplication produces a value outside
                    the supported range of the int datatype, an
                    OverflowException is thrown.

                    This prevents an excessively large elemental
                    count from silently wrapping around into an
                    incorrect integer value.
                    */
                    Add(target, element, checked(count * multiplier));
                }
            }

            /*
            The following helper method adds an elemental count
            to the accumulated count of a particular element.

            The method receives:

            (i)   counts  -> The dictionary storing the accumulated counts.
            (ii)  element -> The Element object whose count must be updated.
            (iii) count   -> The additional count of that element.

            A particular chemical element may appear multiple times
            inside the same chemical formula.

            For example, consider the following condensed formula:

            CH3COOH

            Carbon appears twice.
            Hydrogen appears in two separate parts of the formula.
            Oxygen also appears twice.

            Instead of creating separate dictionary entries for
            every occurrence, the parser accumulates the counts
            associated with the same Element key.

            The resulting elemental composition is:

            Carbon   -> 2
            Hydrogen -> 4
            Oxygen   -> 2

            The method is static because it does not require access
            to the current parsing position or any other instance-specific
            information belonging to the Reader object.
            */
            private static void Add(Dictionary<Element, int> counts, Element element, int count)
            {
                /*
                GetValueOrDefault(element) retrieves the existing
                integer value associated with the supplied Element key.

                If the dictionary does not contain a matching key,
                the default value of the int datatype is returned.

                The default value of int is 0.

                Therefore:

                New Count = Existing Count + Additional Count

                For example:

                Existing oxygen count   = 4
                Additional oxygen count = 5
                New oxygen count        = 9

                The 'checked' keyword enables overflow checking
                for the integer addition.

                If the resulting total exceeds the supported range
                of the int datatype, an OverflowException is thrown.

                The dictionary indexer:

                counts[element]

                is then used to store the resulting count.

                If the Element key already exists, its associated
                value is updated.

                If the Element key does not exist, a new key-value
                pair is added to the dictionary.
                */
                counts[element] = checked(counts.GetValueOrDefault(element) + count);
            }
        }
    }
}