/*
ExternalServiceFailure represents a failure that occurs while Compound Handbook
is communicating with an external service.

The Infrastructure layer may communicate with external systems for operations
such as retrieving experimental chemical-property information, recognizing
chemical structures from images, or interacting with external chemistry-related services.

When one of those external operations fails, Compound Handbook needs a structured way to 
describe the failure. Using only a string such  as "The API failed." would provide 
very little structured information.

ExternalServiceFailure instead records three important pieces of information. Those pieces are 
Kind, ServiceName, and Message.
'Kind' identifies the category of external failure.
'ServiceName' identifies the external service where the failure occurred.
'Message' provides additional human-readable information describing the failure.

The Kind property uses ExternalFailureKind, which was created immediately
before this class. ExternalFailureKind distinguishes failures like 'Timeout',
'Unavailable', and 'RateLimited', etc.

ExternalServiceFailure gives Compound Handbook a structured representation of an Infrastructure
failure without tying the model to a particular vendor, API, HTTP library, or
external-service implementation. This class belongs in the Infrastructure Resilience package 
because it describes failures that occur at external system boundaries.
*/

/*
ExternalServiceFailure is implemented as a small immutable C# class. The class contains three 
read-only properties, therefore the values are established when the object is constructed and
cannot later be reassigned through public property setters.

The constructor will recieve all three required values and assigns them to their corresponding 
properties. This produces an object whose state remains stable after construction.

ExternalServiceFailure deliberately does NOT retry an external request, contact an external service,
determine timeout durations, perform authentication, implement rate limiting, log the failure,
or decide how the application should respond. Because its responsibility is only to REPRESENT an 
external-service failure. This separation keeps the class small and focused while allowing other
Infrastructure components to create ExternalServiceFailure objects whenever they encounter external-system problems.
*/

namespace CompoundHandbook.Infrastructure.Resilience 
{
    // ExternalServiceFailure represents a structured description of a failure encountered while interacting with an external service.
    public sealed class ExternalServiceFailure
    {
        /*
        Kind identifies the category of the external-service failure. The value must be one of the categories defined by
        ExternalFailureKind. Using the enum allows code to distinguish failure categories without relying on arbitrary string values.
        */
        public ExternalFailureKind Kind { get; }

        /*
        ServiceName identifies the external service associated with the failure. This is useful because Compound Handbook may 
        eventually communicate with several different external systems. For example, one service might provide experimental 
        properties while another performs structure recognition. Recording the service name makes it possible to determine which
        external dependency experienced the problem.
        */
        public string ServiceName { get; }

        /*
        Message contains a human-readable description of the failure. Kind provides the structured failure category while 
        Message provides additional details about the particular occurrence. The message supplements the structured failure 
        category rather than replacing it.
        */
        public string Message { get; }

        // The constructor creates a complete ExternalServiceFailure.
        public ExternalServiceFailure(ExternalFailureKind kind, string serviceName, string message) 
        {
            // Store the structured category of the external failure.
            Kind = kind;

            // Store the name of the external service where the failure occurred.
            ServiceName = serviceName;

            // Store the descriptive information associated with the failure.
            Message = message;
        }
    }
}