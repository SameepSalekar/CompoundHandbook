/*
Certain chemical information processing operations performed by the Compound
Handbook may require the use of external computational chemistry tools.

For example, Optical Chemical Structure Recognition (OCSR) involves converting
an image containing a chemical structure into a machine-readable representation
of that chemical structure.

An external OCSR tool may accept an image as its input and produce a textual
chemical structure representation, such as SMILES, as its output.

Other external chemical information processing tools may perform operations
such as:

(i) Converting chemical structures between different chemical file formats.
(ii) Generating standardized chemical identifiers from molecular structures.
(iii) Processing molecular connectivity and chemical structure information.
(iv) Recognizing chemical structures contained inside images.
(v) Performing chemical structure normalization or computational chemistry operations.

These external tools may exist as independently executable programs rather
than as libraries that can be invoked directly through C# method calls.

Therefore, the Compound Handbook requires a mechanism through which an
external executable program can be started, supplied with command-line
arguments, and monitored until its execution has been completed.

This is why the ChemistryCommand class is being created.

ChemistryCommand provides a reusable mechanism for executing external
chemical information processing tools and retrieving their textual output.

The class is responsible for managing the execution of the external program
rather than performing the chemical information processing operation itself.
*/

/*
OPERATING SYSTEM PROCESSES

A process represents an executing instance of a program managed by the
operating system.

When an external executable is started by the Compound Handbook, the
operating system creates a separate process associated with that executable.

The external process can perform its computational operations independently
of the process associated with the Compound Handbook.

For example, an external chemical structure recognition program may receive
the location of an image through a command-line argument.

The external program processes the image and may produce a textual
representation of the recognized chemical structure.

The Compound Handbook must therefore establish a mechanism through which
information produced by the external process can be retrieved.

Operating system processes commonly have access to three standard
communication streams:

(i) Standard Input (stdin) : Allows information to be supplied to the process through its standard input stream.
(ii) Standard Output (stdout) : Allows the process to produce ordinary textual or computational output.
(iii) Standard Error (stderr) : Allows the process to produce diagnostic information, warnings, and error messages.

Standard Output and Standard Error are separate communication streams.

For example, an external chemical structure recognition program may produce
the following information through its Standard Output stream:

CCO

This textual representation corresponds to the SMILES notation associated
with Ethanol.

The same external program may produce diagnostic information through its
Standard Error stream without including that information inside the
recognized chemical structure representation.

The ChemistryCommand class redirects both Standard Output and Standard
Error so that the external process can communicate through streams
accessible to the Compound Handbook.

However, the current implementation only retains the textual information
produced through Standard Output.

Information produced through Standard Error is consumed and discarded.
*/

/*
ASYNCHRONOUS PROCESS EXECUTION

External chemical information processing tools may require a considerable
amount of time to complete their computational operations.

For example, recognizing a chemical structure contained inside an image
may involve image preprocessing, machine-learning inference, chemical
structure reconstruction, and generation of a textual representation.

If the Compound Handbook synchronously waited for the external process
to complete every operation, the calling thread could remain blocked
throughout the execution of the external program.

Asynchronous programming allows certain operations to be performed without
requiring the calling thread to remain blocked while waiting for their
completion.

The ChemistryCommand class uses the asynchronous programming capabilities
provided by C# and the .NET framework.

The current implementation asynchronously performs operations such as:

(i) Reading textual information produced through the Standard Output stream.
(ii) Consuming information produced through the Standard Error stream.
(iii) Waiting for the external process to terminate.

The async and await keywords allow these asynchronous operations to be
expressed using a sequential programming structure.

However, asynchronous programming does not necessarily mean that every
operation is performed on a separate thread.

It also does not independently make the external computational chemistry
tool execute its chemical processing operations more quickly.

Its primary purpose in this implementation is to avoid synchronously
blocking the calling thread while waiting for supported asynchronous
process and stream operations.
*/

/*
PROCESS EXECUTION LIMITS

An external computational chemistry tool may fail to terminate within
a reasonable amount of time.

For example, an external process may encounter an unexpected computational
condition, become unresponsive, or require considerably more processing
time than anticipated.

An external process may also produce an unexpectedly large amount of
textual information through its Standard Output stream.

Without appropriate execution limits, such behavior could interfere with
the operation of the Compound Handbook.

The current ChemistryCommand implementation establishes the following
execution controls:

(i) A cancellation deadline of 30 seconds for the asynchronous stream-reading and process-waiting operations.
(ii) A maximum accumulated Standard Output length of 2,097,152 UTF-16 code units.
(iii) An environment variable requesting two OpenMP threads from compatible external programs.
(iv) A cleanup operation that attempts to terminate a process that remains active when execution leaves the protected section.

These controls are intended to reduce the likelihood that an external
chemical information processing tool will indefinitely occupy computing
resources or produce an excessively large accumulated textual result.

However, these controls do not constitute a complete operating system
sandbox or a comprehensive resource-management system.

The cancellation deadline does not necessarily impose an absolute
30-second upper limit on the complete RunAsync operation because
process termination and cleanup may require additional time.

Similarly, the Standard Output length restriction limits the accumulated
textual representation rather than imposing a complete memory limit
upon the external process.

The OpenMP environment variable is a configuration request rather than
an operating system-enforced restriction on the total number of threads
that the external program can create.
*/

using System.Diagnostics;
using System.Text;

namespace CompoundHandbook.Infrastructure.OCSR;

/*
The following ChemistryCommand class provides operations associated with
the execution of external chemical information processing programs.

The 'public' access modifier allows the class to be accessed by other
components of the Compound Handbook.

The 'static' keyword indicates that the class cannot be instantiated.

A static class contains static members that can be accessed directly
through the name of the class.

For example:

ChemistryCommand.RunAsync(...)

The ChemistryCommand class does not maintain instance-specific information
associated with an external chemical information processing tool.

Instead, the information required to execute a particular external
program is supplied through the parameters of the RunAsync method.

Each invocation of RunAsync constructs its own ProcessStartInfo object,
Process object, cancellation source, and output buffer.
*/
public static class ChemistryCommand
{
    /*
    The following RunAsync method starts an external executable program,
    supplies the required command-line arguments, and asynchronously
    retrieves the textual information produced by that program.

    The method receives four parameters:

    (i) executable : Represents the executable program that must be started.
    (ii) directory : Represents the working directory associated with the execution of the external program.
    (iii) cancellationToken : Represents a cancellation token supplied by the component requesting the operation.
    (iv) arguments : Represents the collection of command-line arguments that must be supplied to the external executable.

    The executable parameter is represented using the string datatype.

    It may contain the name or path of an executable program, depending
    upon how the executable is located by the operating system.

    The directory parameter is also represented using the string datatype.

    It specifies the working directory associated with the external
    process.

    The working directory provides the directory context from which
    the external process can resolve certain relative file paths.

    The cancellationToken parameter is represented using the
    CancellationToken datatype.

    A CancellationToken allows the calling component to communicate
    a cancellation request to an operation.

    For example, a component responsible for recognizing a chemical
    structure may request cancellation when the user no longer wishes
    to continue the recognition operation.

    The arguments parameter is declared using the params keyword.

    The params keyword allows a variable number of string arguments
    to be supplied when invoking the method.

    For example, a hypothetical chemical structure recognition tool
    may be invoked as follows:

    ChemistryCommand.RunAsync(
        "recognizer.exe",
        "C:/ChemistryTools",
        cancellationToken,
        "--input",
        "molecule.png"
    );

    In this example, the arguments array contains two elements:

    arguments[0] = "--input"
    arguments[1] = "molecule.png"

    The particular command-line arguments required by an external
    program depend upon the command-line interface implemented by
    that program.

    The ChemistryCommand class does not independently determine
    which command-line arguments are chemically or computationally
    appropriate for the supplied executable.


    RETURN DATATYPE

    The return datatype of the method is:

    Task<string>

    A Task represents an asynchronous operation that may not have
    completed when the method initially returns control to its caller.

    Task<string> represents an asynchronous operation that produces
    a string value when it completes successfully.

    In this implementation, the resulting string contains the textual
    information collected from the Standard Output stream associated
    with the external process.

    The async keyword allows the method to use the await keyword
    when performing asynchronous operations.

    A calling component can retrieve the resulting textual information
    by awaiting the Task returned by RunAsync.

    If an exception occurs during process execution, output retrieval,
    cancellation, or cleanup, the asynchronous operation may instead
    complete in a faulted or canceled state.
    */
    public static async Task<string> RunAsync(string executable, string directory,
        CancellationToken cancellationToken, params string[] arguments)
    {
        /*
        Constructs a ProcessStartInfo object containing the configuration
        information required to start the external executable program.

        ProcessStartInfo is a class provided by the System.Diagnostics
        namespace of the .NET framework.

        A ProcessStartInfo object describes how an external process
        should be started.

        Constructing a ProcessStartInfo object does not independently
        start the external process.

        The executable parameter is supplied to the ProcessStartInfo
        constructor to identify the executable program that must
        subsequently be started.

        The object initializer assigns additional configuration
        properties associated with the external process.
        */
        var start = new ProcessStartInfo(executable)
        {
            /*
            Assigns the working directory associated with the
            external process.

            The supplied directory provides the working-directory
            context under which the external executable will run.

            For example, suppose the working directory is:

            C:/ChemistryTools

            If the external program attempts to access a relative
            file path such as:

            molecule.png

            That relative path will generally be resolved using
            the working directory associated with the process.

            The WorkingDirectory property does not restrict the
            external process to accessing files contained inside
            that directory.

            It also does not necessarily determine where the
            executable itself is located when UseShellExecute
            is set to false.
            */
            WorkingDirectory = directory,

            /*
            Determines whether the operating system shell should
            be used to start the external process.

            Setting UseShellExecute to false instructs the
            Process API to start the executable without using
            the operating system shell to launch it.

            This configuration is required when redirecting
            the Standard Output and Standard Error streams
            through ProcessStartInfo.

            Starting the executable without shell execution
            also avoids automatically interpreting the supplied
            arguments as commands belonging to a command shell.

            However, this does not independently establish that
            the executable or its arguments are safe.

            The executable may still perform operations according
            to its own command-line interpretation and the
            operating system permissions available to it.
            */
            UseShellExecute = false,

            /*
            Redirects the Standard Output stream associated
            with the external process.

            Setting RedirectStandardOutput to true allows the
            Compound Handbook to retrieve the textual information
            produced by the external executable through the
            StandardOutput property of the Process object.

            For example, an external chemical structure recognition
            tool may produce the following SMILES representation:

            CC(=O)O

            The redirected Standard Output stream allows that
            textual information to be retrieved programmatically
            rather than merely displayed through a console.
            */
            RedirectStandardOutput = true,

            /*
            Redirects the Standard Error stream associated
            with the external process.

            External executable programs may produce diagnostic
            information, warning messages, and error messages
            through Standard Error.

            Redirecting this stream allows the Compound Handbook
            to consume the information produced through it.

            The current implementation consumes this information
            without retaining it.

            Consequently, diagnostic information produced through
            Standard Error will not become part of the string
            returned by RunAsync.
            */
            RedirectStandardError = true,

            /*
            Requests that the external process be started
            without creating a new console window.

            This configuration is useful when an external
            command-line tool is being invoked as an internal
            computational component of an application.

            For example, a graphical application may need
            to execute an external chemical structure recognition
            program without displaying an additional console
            window to the user.

            The effect of CreateNoWindow depends upon the
            operating system and the type of executable being
            started.

            This property does not guarantee that an external
            program cannot create its own graphical windows.
            */
            CreateNoWindow = true
        };

        /*
        OPENMP THREAD CONFIGURATION

        OpenMP is an application programming interface used to
        implement shared-memory parallel programming.

        Certain computational chemistry tools, numerical
        libraries, and machine-learning libraries may use
        OpenMP to perform computational operations using
        multiple threads.

        The number of threads used by an OpenMP-enabled
        program can influence its computational performance
        and consumption of processing resources.

        An external program using a large number of computational
        threads may compete with other components of the
        Compound Handbook for available CPU resources.

        The OMP_NUM_THREADS environment variable is used by
        compatible OpenMP implementations to configure the
        requested number of threads for parallel regions.

        The following operation assigns the textual value "2"
        to the OMP_NUM_THREADS environment variable associated
        with the external process.

        The Environment property of ProcessStartInfo provides
        access to the environment variables that will be
        supplied to the newly created process.

        Assigning this environment variable through the
        ProcessStartInfo object configures the environment
        of the external process rather than directly modifying
        the environment of the currently executing Compound
        Handbook process.

        An external program that recognizes OMP_NUM_THREADS
        may use this value when determining the number of
        threads associated with its OpenMP parallel regions.

        However, the external program may override or ignore
        this configuration.

        Furthermore, the program may create additional threads
        using other parallel programming libraries or operating
        system mechanisms.

        Therefore, this operation does not guarantee that the
        external process will use a maximum of two threads.
        */
        start.Environment["OMP_NUM_THREADS"] = "2";

        /*
        COMMAND-LINE ARGUMENT CONFIGURATION

        Iterates through the collection of command-line arguments
        supplied to the RunAsync method.

        Each argument represents an individual textual value
        that must be supplied to the external executable.

        For example:

        arguments[0] = "--input"
        arguments[1] = "C:/Chemical Images/molecule.png"

        The ArgumentList property associated with ProcessStartInfo
        allows command-line arguments to be supplied individually.

        This is different from manually constructing a single
        command-line string containing every argument.

        Manually concatenating command-line arguments can introduce
        problems when individual arguments contain whitespace,
        quotation marks, or other characters requiring special
        handling.

        By adding the arguments individually to ArgumentList,
        the Process API can perform the argument escaping and
        construction required by the applicable operating system.

        This also avoids manually combining the supplied
        arguments into a shell command.

        However, ArgumentList does not independently validate
        the meaning or safety of the supplied arguments.

        The external executable remains responsible for
        interpreting its command-line arguments.
        */
        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        /*
        EXTERNAL PROCESS CREATION

        Starts the external executable using the configuration
        information contained inside the ProcessStartInfo object.

        The Process.Start() method attempts to create an operating
        system process according to the supplied configuration.

        If the process is successfully started and a Process
        object is returned, that object provides access to
        information and operations associated with the external
        process.

        These include:

        (i) Accessing the redirected Standard Output stream.
        (ii) Accessing the redirected Standard Error stream.
        (iii) Determining whether the process has terminated.
        (iv) Retrieving the exit code associated with the terminated process.
        (v) Requesting termination of the process.

        The null-coalescing operator:

        ??

        evaluates its right-hand operand only when its
        left-hand operand evaluates to null.

        In this implementation, the right-hand operand is
        a throw expression.

        Consequently, if Process.Start() returns null, an
        IOException is thrown with the specified message.

        However, Process.Start() may also directly throw
        exceptions when the executable cannot be started.

        For example, an exception may occur if the executable
        cannot be located or if the application does not
        have the permissions required to execute it.

        Such exceptions are not converted into the IOException
        declared in the null-coalescing expression.

        The 'using var' declaration ensures that the Process
        object is disposed when execution leaves its enclosing
        scope.

        Disposing the Process object releases resources
        associated with the .NET Process wrapper.

        However, disposing a Process object does not
        independently guarantee that the external operating
        system process will be terminated.

        Explicit process termination is handled separately
        inside the finally block declared below.
        */
        using var process = Process.Start(start) ?? throw new IOException("The chemistry tool could not start.");

        /*
        LINKED CANCELLATION TOKEN SOURCE

        Constructs a CancellationTokenSource that is linked
        to the cancellation token supplied by the calling
        component.

        A CancellationTokenSource provides a mechanism through
        which cancellation can be requested for operations
        observing its associated CancellationToken.

        A linked CancellationTokenSource allows cancellation
        requests associated with another CancellationToken
        to propagate to its own CancellationToken.

        The following operation:

        CancellationTokenSource.CreateLinkedTokenSource(cancellationToken)

        constructs a CancellationTokenSource whose token
        becomes canceled when the supplied cancellationToken
        is canceled.

        The resulting CancellationTokenSource is assigned
        to the variable named deadline.

        This allows the ChemistryCommand class to combine
        cancellation requested by the calling component
        with an internally established execution deadline.

        The 'using var' declaration ensures that the linked
        CancellationTokenSource is disposed when execution
        leaves its enclosing scope.

        Disposing the CancellationTokenSource releases
        resources associated with its cancellation
        registrations and timer.

        Disposal does not itself request cancellation.
        */
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

        /*
        EXECUTION DEADLINE

        Configures the linked CancellationTokenSource to
        request cancellation after 30 seconds.

        The TimeSpan.FromSeconds() method constructs a
        TimeSpan value representing the supplied number
        of seconds.

        The following expression:

        TimeSpan.FromSeconds(30)

        represents a time interval of 30 seconds.

        The CancelAfter() method schedules a cancellation
        request after the specified time interval.

        Consequently, the CancellationToken associated
        with deadline can become canceled under either
        of the following circumstances:

        (i) The calling component requests cancellation through the original cancellationToken.
        (ii) The internally established 30-second cancellation interval expires.

        The asynchronous stream-reading and process-waiting
        operations performed below receive deadline.Token
        as their cancellation token.

        This allows those operations to respond to either
        source of cancellation.

        However, cancellation of a CancellationToken does
        not independently terminate an external operating
        system process.

        It requests cancellation of the asynchronous
        operations observing that token.

        The external process is explicitly terminated,
        when necessary, by the cleanup logic contained
        inside the finally block.

        The 30-second interval begins when CancelAfter()
        is invoked rather than when RunAsync is initially
        invoked.

        Therefore, process startup and subsequent cleanup
        are not necessarily included inside a strict
        30-second execution limit.
        */
        deadline.CancelAfter(TimeSpan.FromSeconds(30));

        /*
        ASYNCHRONOUS STANDARD ERROR CONSUMPTION

        Redirected process communication streams commonly
        use operating system pipes to transfer information
        between the external process and the application
        responsible for starting it.

        These pipes have a limited buffering capacity.

        If an external process continuously writes information
        to a redirected stream that is not being consumed,
        the corresponding pipe buffer may eventually become
        full.

        Once the pipe buffer becomes full, further writing
        operations performed by the external process may
        become blocked until some of the buffered information
        has been consumed.

        For example, suppose the Compound Handbook waits for
        the external process to complete while the external
        process attempts to write a large amount of diagnostic
        information through Standard Error.

        If the Standard Error stream is not being consumed,
        the external process may become blocked while attempting
        to write additional diagnostic information.

        The Compound Handbook may then continue waiting for
        the external process to terminate while the external
        process continues waiting for its diagnostic output
        to be consumed.

        Such a condition can result in a process communication
        deadlock.

        Therefore, Standard Error must be consumed while
        the Standard Output stream is being processed.

        The StandardError property associated with the
        Process object provides access to the redirected
        Standard Error stream through a StreamReader.

        The BaseStream property provides access to the
        underlying byte-oriented stream associated with
        that StreamReader.

        The CopyToAsync() method asynchronously copies
        information from the source stream into a
        destination stream.

        In this implementation, the destination stream is:

        Stream.Null

        Stream.Null represents a stream that accepts
        written information without retaining it.

        Consequently, the information produced through
        Standard Error is consumed and discarded rather
        than accumulated inside a string or written
        into a file.

        This allows the external process to continue
        producing diagnostic information without requiring
        the Compound Handbook to retain that information.

        The deadline.Token parameter allows the asynchronous
        copying operation to respond to cancellation requests.

        The Task returned by CopyToAsync() is assigned
        to the variable named errors.

        Despite its name, the errors variable does not
        contain the textual error messages produced by
        the external process.

        It represents the asynchronous operation responsible
        for consuming the Standard Error stream.

        The operation is initiated without immediately
        awaiting its completion.

        This allows Standard Error consumption to proceed
        concurrently with the Standard Output reading
        operations performed below.

        The Task will be awaited later to ensure that
        the Standard Error consumption operation has
        completed successfully before returning the
        accumulated Standard Output.
        */
        var errors = process.StandardError.BaseStream.CopyToAsync(Stream.Null, deadline.Token);

        /*
        The following try-finally structure protects the
        primary output retrieval and process-waiting
        operations.

        The try block contains the operations responsible
        for collecting the Standard Output produced by
        the external executable.

        The finally block contains the cleanup operations
        responsible for attempting to terminate the external
        process if it remains active.

        A finally block is executed when control leaves
        its associated try block under ordinary execution,
        return statements, or exception propagation.

        Therefore, the process cleanup operation can be
        performed even if an exception occurs during
        output retrieval or process execution.

        The current implementation does not contain a
        catch block associated with this outer try block.

        Consequently, exceptions originating inside the
        try block are not generally handled or suppressed
        by this structure.

        They propagate to the calling component after
        the finally block has been executed, provided
        that cleanup itself does not throw another exception.
        */
        try
        {
            /*
            Constructs an initially empty StringBuilder object
            for accumulating the textual information produced
            through the Standard Output stream.

            Strings are immutable objects in C#.

            Once a string has been constructed, its existing
            character contents cannot be modified.

            Repeatedly concatenating additional textual
            information to a string may therefore require
            the construction of additional string objects.

            This can introduce unnecessary memory allocation
            and copying operations when a considerable
            amount of textual information must be accumulated.

            StringBuilder provides a mutable representation
            designed for constructing and modifying textual
            information incrementally.

            The Append() method associated with StringBuilder
            allows additional characters to be appended to
            its existing contents.

            The accumulated textual information can
            subsequently be converted into a string using
            the ToString() method.

            This is useful because the external process
            may produce its Standard Output incrementally
            rather than supplying its complete textual
            output through a single reading operation.
            */
            var output = new StringBuilder();

            /*
            Constructs an array capable of temporarily
            storing characters retrieved from the Standard
            Output stream.

            The datatype associated with this array is:

            char[]

            The array contains 4096 elements.

            Each element of a char array represents one
            UTF-16 code unit in C#.

            This distinction is important because certain
            Unicode characters require two UTF-16 code
            units to represent a single Unicode code point.

            The buffer therefore has a capacity of 4096
            UTF-16 code units rather than necessarily
            representing 4096 complete Unicode characters.

            Since a char occupies two bytes in .NET, the
            character storage associated with the buffer
            occupies 8192 bytes, excluding array-object
            overhead.

            The buffer is reused throughout the Standard
            Output reading operation.

            Instead of constructing a new array during
            every reading operation, the external output
            is repeatedly read into the same temporary
            character buffer.

            The retrieved portion of the buffer is then
            appended to the StringBuilder.
            */
            var buffer = new char[4096];

            /*
            Declares an integer variable that will store
            the number of UTF-16 code units retrieved
            during an individual Standard Output reading
            operation.

            The external process is not required to
            produce enough textual information to
            completely fill the buffer during every
            reading operation.

            For example, although the buffer has a
            capacity of 4096 code units, an individual
            reading operation may retrieve only 200
            code units.

            The read variable allows the subsequent
            operations to distinguish the newly retrieved
            portion of the buffer from the remaining
            buffer contents.
            */
            int read;

            /*
            ASYNCHRONOUS STANDARD OUTPUT READING

            Repeatedly retrieves textual information from
            the Standard Output stream associated with
            the external process.

            The StandardOutput property provides access
            to the redirected Standard Output stream
            through a StreamReader.

            A StreamReader converts the underlying byte
            representation of textual information into
            UTF-16 code units that can be processed
            through C# character and string operations.

            The ReadAsync() method asynchronously retrieves
            textual information from the StreamReader.

            The following operation:

            process.StandardOutput.ReadAsync(buffer, deadline.Token)

            attempts to retrieve textual information
            from the Standard Output stream and store
            that information inside the supplied buffer.

            The buffer can be implicitly converted into
            the Memory<char> representation required by
            the corresponding asynchronous reading overload.

            The deadline.Token parameter allows the
            reading operation to respond to cancellation
            requests.

            The await keyword asynchronously waits for
            the reading operation to complete.

            Once the reading operation completes, the
            number of retrieved UTF-16 code units is
            assigned to the variable named read.

            The assignment operation is performed inside
            the condition associated with the while loop.

            The condition then determines whether the
            number of retrieved code units is different
            from zero.

            For example:

            First Reading Operation: read = 4096
            Second Reading Operation: read = 4096
            Third Reading Operation: read = 150
            Fourth Reading Operation: read = 0

            The first three reading operations produce
            textual information that must be processed
            inside the loop.

            The fourth reading operation returns zero,
            indicating that the end of the stream has
            been reached.

            Consequently, the while loop terminates.

            Reaching the end of Standard Output does
            not necessarily establish that the external
            process has terminated.

            A process may close its Standard Output
            stream before completing its remaining
            computational operations.

            Therefore, the external process is separately
            awaited after the output-reading loop has
            terminated.
            */
            while ((read = await process.StandardOutput.ReadAsync(buffer, deadline.Token)) != 0)
            {
                /*
                STANDARD OUTPUT LENGTH VALIDATION

                Determines whether appending the newly
                retrieved textual information would cause
                the accumulated output to exceed the
                permitted length.

                The Length property associated with
                StringBuilder represents the number of
                UTF-16 code units currently contained
                inside the StringBuilder.

                The read variable represents the number
                of additional code units retrieved during
                the current reading operation.

                Therefore, the following expression:

                output.Length + read

                represents the accumulated output length
                that would result if the newly retrieved
                information were appended.

                The maximum permitted output length is
                represented by the following expression:

                2 * 1024 * 1024

                Evaluating this expression produces:

                Maximum Output Length = 2,097,152

                The resulting value represents a maximum
                of 2,097,152 UTF-16 code units.

                It does not represent a strict maximum
                output size of two megabytes.

                Since each UTF-16 code unit occupies
                two bytes, the corresponding raw character
                storage can require approximately four
                mebibytes.

                Additional memory may also be required
                by the StringBuilder, the character
                buffer, and the final string constructed
                from the accumulated output.

                For example, suppose the StringBuilder
                currently contains 2,095,000 code units
                and the latest reading operation retrieves
                another 4096 code units.

                Current Output Length = 2,095,000

                Newly Retrieved Length = 4096

                Resulting Output Length = 2,099,096

                Since the resulting output length would
                exceed 2,097,152, the condition evaluates
                to true.

                An InvalidDataException is then thrown.

                The exception prevents the newly retrieved
                information from being appended to the
                StringBuilder.

                The exception also causes execution to
                leave the try block, after which the
                finally block performs its process
                cleanup operation.

                This restriction limits the amount of
                textual information accumulated through
                Standard Output.

                It does not impose an equivalent restriction
                upon Standard Error because that stream
                is consumed and discarded separately.

                It also does not impose a memory limit
                upon the external process itself.
                */
                if (output.Length + read > 2 * 1024 * 1024)
                {
                    throw new InvalidDataException("Chemistry tool output exceeded its limit.");
                }

                /*
                Appends the newly retrieved textual
                information to the StringBuilder.

                The following Append() overload receives
                three arguments:

                (i) buffer : The character array containing the newly retrieved textual information.
                (ii) 0 : The starting index inside the character array from which information must be copied.
                (iii) read : The number of UTF-16 code units that must be appended to the StringBuilder.

                The starting index is zero because the
                ReadAsync() operation stores the retrieved
                information beginning at the first position
                of the supplied buffer.

                The number of appended code units is
                determined by the read variable rather
                than by the complete length of the buffer.

                For example, suppose the buffer has a
                capacity of 4096 code units but the
                current reading operation retrieves only
                200 code units.

                The following operation:

                output.Append(buffer, 0, 200)

                appends only the first 200 code units
                contained inside the buffer.

                This prevents unused buffer positions
                or information remaining from previous
                reading operations from being incorrectly
                appended to the accumulated output.

                Repeating this operation allows the
                StringBuilder to accumulate the textual
                information produced by the external
                process in its original stream order.
                */
                output.Append(buffer, 0, read);
            }

            /*
            ASYNCHRONOUS PROCESS TERMINATION WAITING

            Asynchronously waits for the external process
            to terminate.

            Although the preceding while loop has reached
            the end of the Standard Output stream, the
            external process may still be performing
            additional operations.

            The WaitForExitAsync() method associated with
            the Process class provides an asynchronous
            operation that completes when the associated
            external process has terminated.

            The deadline.Token parameter allows the
            waiting operation to respond to cancellation
            requests originating from either the calling
            component or the internally established
            cancellation deadline.

            The await keyword allows the method to wait
            for process termination without synchronously
            blocking the calling thread throughout that
            waiting operation.

            Once the waiting operation completes successfully,
            the external process has terminated.

            However, cancellation of WaitForExitAsync()
            does not independently terminate the external
            process.

            If cancellation occurs while the process is
            still active, the cleanup logic inside the
            finally block attempts to terminate it.
            */
            await process.WaitForExitAsync(deadline.Token);

            /*
            STANDARD ERROR CONSUMPTION COMPLETION

            Asynchronously waits for the previously initiated
            Standard Error consumption operation to complete.

            Earlier inside RunAsync, the following operation
            initiated asynchronous consumption of the
            Standard Error stream:

            process.StandardError.BaseStream.CopyToAsync(Stream.Null, deadline.Token)

            The Task representing that operation was
            assigned to the variable named errors.

            Since the Task was not immediately awaited,
            Standard Error consumption could proceed
            concurrently with Standard Output reading.

            The following await expression ensures that
            the Standard Error consumption operation
            completes successfully before RunAsync
            continues with its final result validation.

            If the Standard Error consumption operation
            encounters an exception or responds to a
            cancellation request, awaiting the Task
            allows that condition to propagate through
            RunAsync.

            The current implementation does not retain
            the information produced through Standard
            Error.

            Therefore, successful completion of this
            operation does not indicate that the external
            process produced no warnings or diagnostic
            messages.

            It only indicates that the asynchronous
            stream-copying operation completed successfully.
            */
            await errors;

            /*
            PROCESS EXIT CODE VALIDATION

            An operating system process can provide an
            integer exit code when its execution terminates.

            By conventional command-line programming
            practices, an exit code of zero generally
            indicates successful execution.

            A nonzero exit code commonly indicates that
            an error or another unsuccessful execution
            condition has occurred.

            However, the precise meaning associated
            with a particular exit code depends upon
            the external program.

            The ExitCode property associated with the
            Process object provides access to the exit
            code returned by the terminated process.

            The current implementation assumes the
            conventional interpretation in which zero
            represents successful execution and every
            nonzero exit code represents an unsuccessful
            execution result.

            For example:

            ExitCode = 0 represents successful execution.

            ExitCode = 1 is treated as unsuccessful execution.

            ExitCode = 2 is also treated as unsuccessful execution.

            If the exit code differs from zero, an
            InvalidDataException is thrown.

            The exception indicates that the external
            chemistry tool did not complete its operation
            successfully according to the implemented
            exit-code convention.

            However, the exception message does not
            include the actual exit code or the diagnostic
            information produced through Standard Error.

            Consequently, the precise reason associated
            with the unsuccessful execution cannot be
            determined from this exception message alone.

            Similarly, an exit code of zero does not
            independently establish that the chemical
            information produced by the external tool
            is scientifically or structurally correct.

            Additional validation of the resulting
            chemical information must be performed by
            the appropriate calling component.
            */
            if (process.ExitCode != 0)
            {
                throw new InvalidDataException("The chemistry tool could not process the input.");
            }

            /*
            Converts the accumulated textual information
            contained inside the StringBuilder into
            a string.

            The ToString() method constructs the textual
            representation associated with the current
            contents of the StringBuilder.

            For example, if the external chemical structure
            recognition program produced the following
            textual information through Standard Output:

            CCO

            The resulting string contains that textual
            information.

            The current implementation does not independently
            determine whether the returned string contains
            SMILES notation, JSON information, chemical
            identifiers, or another textual representation.

            It also does not remove whitespace, newline
            characters, or diagnostic information that
            the external program may have written through
            Standard Output.

            Furthermore, if the external process completes
            successfully without producing any Standard
            Output, an empty string can be returned.

            The interpretation and validation of the
            resulting textual information are responsibilities
            of the component invoking ChemistryCommand.

            Since RunAsync is an asynchronous method
            returning Task<string>, the returned string
            becomes the successful result associated
            with the Task.

            Before the method completes, the associated
            finally block is executed.
            */
            return output.ToString();
        }

        /*
        PROCESS CLEANUP

        The following finally block performs cleanup
        associated with the external process.

        An external process may remain active when
        execution leaves the try block unexpectedly.

        For example:

        (i) The calling component may request cancellation.
        (ii) The internally established cancellation deadline may expire.
        (iii) The accumulated Standard Output may exceed its permitted length.
        (iv) An exception may occur during asynchronous stream reading.
        (v) An exception may occur while waiting for the external process to terminate.

        Under these circumstances, the asynchronous
        operations associated with the Compound Handbook
        may stop even though the external operating
        system process remains active.

        Allowing such a process to continue executing
        could result in unnecessary consumption of
        computational resources.

        The finally block therefore checks whether the
        external process remains active and attempts
        to terminate it when necessary.

        The cleanup operation also executes when the
        try block completes successfully.

        However, when the preceding process-waiting
        operation has completed successfully, the
        external process will ordinarily have already
        terminated.
        */
        finally
        {
            /*
            Determines whether the external process has
            already terminated.

            The HasExited property associated with the
            Process object returns a Boolean value.

            A value of true indicates that the associated
            process has terminated.

            A value of false indicates that the associated
            process remains active.

            The logical NOT operator reverses the value
            returned by HasExited.

            Consequently, the body of the following
            if statement is executed only when the
            external process has not yet terminated.

            This avoids unnecessarily attempting to
            terminate a process that has already
            completed its execution.
            */
            if (!process.HasExited)
            {
                /*
                Attempts to forcibly terminate the
                external process.

                The Kill() method associated with the
                Process class requests termination of
                the associated operating system process.

                The following named argument:

                entireProcessTree: true

                requests termination of the external
                process and its descendant processes.

                This is important because an external
                computational chemistry tool may start
                additional processes to perform particular
                computational operations.

                Terminating only the original process
                could otherwise leave some of those
                descendant processes executing.

                The Kill() operation requests forced
                process termination rather than asking
                the external program to complete its
                operations through an ordinary graceful
                shutdown procedure.

                Consequently, the external process may
                not have an opportunity to complete
                its own cleanup operations.

                Process-tree termination is also subject
                to operating system behavior and the
                permissions available to the Compound
                Handbook.

                Therefore, the operation does not
                independently guarantee that every
                descendant process will be successfully
                terminated.
                */
                try { process.Kill(entireProcessTree: true); }

                /*
                Handles an InvalidOperationException
                thrown by the process termination
                operation.

                Although the HasExited property was
                examined before invoking Kill(), the
                external process executes independently
                of the Compound Handbook.

                Therefore, the process may terminate
                between the HasExited check and the
                subsequent invocation of Kill().

                This represents a possible race
                condition between the process state
                inspection and the termination request.

                Attempting to terminate a process that
                has already terminated can result in
                an InvalidOperationException.

                The empty catch block suppresses that
                exception and allows the cleanup
                operation to continue.

                However, InvalidOperationException can
                also represent other invalid process
                states.

                The current implementation does not
                distinguish between the different
                circumstances that may produce this
                exception.

                Other exception types associated with
                process termination are not caught by
                this catch block.
                */
                catch (InvalidOperationException) { }

                /*
                Asynchronously waits for the external
                process to terminate after the process
                termination operation has been attempted.

                Requesting process termination does not
                necessarily mean that the process has
                already completed its termination when
                the Kill() method returns.

                Therefore, WaitForExitAsync() is invoked
                again to wait for the associated process
                to terminate.

                Unlike the preceding process-waiting
                operation, this operation receives:

                CancellationToken.None

                CancellationToken.None represents a
                cancellation token that cannot be
                canceled.

                This prevents an already canceled
                deadline.Token from immediately
                canceling the cleanup waiting operation.

                For example, if the internally established
                30-second deadline has expired, the
                deadline.Token will already be canceled.

                Supplying that same token to the cleanup
                waiting operation could prevent the
                Compound Handbook from waiting for
                the process to terminate.

                Using CancellationToken.None allows the
                cleanup operation to continue waiting
                independently of the original cancellation
                request.

                However, the current implementation does
                not establish a separate timeout for
                this cleanup waiting operation.

                Consequently, if the external process
                remains active, the cleanup operation
                may continue waiting beyond the original
                30-second cancellation deadline.

                Furthermore, WaitForExitAsync() waits
                for the process associated with the
                Process object.

                It does not independently establish
                that every descendant process associated
                with the original process tree has
                completed its termination.
                */
                await process.WaitForExitAsync(CancellationToken.None);
            }
        }
    }
}